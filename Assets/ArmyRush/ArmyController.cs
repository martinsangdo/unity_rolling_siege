using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ArmyRush;
using Slot = AdManager.Placement;
using Motion = RushFighter.Motion;

public sealed class ArmyController : MonoBehaviour
{
    [System.Serializable]
    public sealed class Encounter
    {
        public Target kind;
        public GameObject marker;
        public Text label;
        public int hp;
        [System.NonSerialized] public RushFighter guard;
    }

    public Camera view;
    public Fortress fortress;
    public RushFighter fighter;
    public Texture2D[] sheets;
    public Encounter[] encounters;
    public SpriteRenderer[] arrows;
    public DropEffect hit, number;
    public AdManager ads;
    public Slider health;
    public Text status, healthText, hint;
    public GameObject backdrop, offer, victory, defeat;
    public Button[] deck, roads;
    public Image selection;
    public Button extra, decline, twice, next, upgrade;
    public Campaign Run { get; private set; }
    public Troop Selected { get; private set; }
    public int Alive { get; private set; }
    public int Recruited { get; private set; }
    public int Shots { get; private set; }
    sealed class Squad
    {
        public readonly RushFighter[] members = new RushFighter[5];
        public readonly SpriteRenderer[] arrows = new SpriteRenderer[3];
        public Troop leader;
        public int lane, alive, slot;
        public bool deployed;
        public Vector2 center;

        public void Animate(Motion motion)
        {
            foreach(var soldier in members)
                if(soldier.Alive) soldier.Play(motion);
        }

        public void HideArrows()
        {
            foreach(var arrow in arrows) arrow.enabled=false;
        }
    }

    Squad[] squads;
    readonly Sprite[][][] clips = new Sprite[4][][];
    SimpleObjectPool<DropEffect> hits, numbers;
    Progress save;
    string key;
    bool Idle => ads.Pending == Slot.None;
    bool Ready => Idle && Run.State == Turn.Active && Run.Remaining>0;
    static float Road(int lane) => (lane-1)*2.7f;
    static Vector2 Offset(int i) => new Vector2(i==0 ? 0 : (i%2==1 ? -.48f : .48f), i==0 ? 0 : i<3 ? .56f : 1.15f);

    void Awake()
    {
        Application.targetFrameRate=60;
        Screen.orientation=ScreenOrientation.Portrait;
        key=Application.isBatchMode ? "ArmyRush.smoke" : "BumperBastion.v1";
        save=JsonUtility.FromJson<Progress>(PlayerPrefs.GetString(key,"{}")) ?? new Progress();
        Run=new Campaign(save.stage);
        save.stage=Run.Stage;
        clips[0]=RushFighter.Slice(sheets[0],4,6,6);
        clips[1]=RushFighter.Slice(sheets[1],6,8,6);
        clips[2]=RushFighter.Slice(sheets[2],2,6,6);
        clips[3]=RushFighter.Slice(sheets[3],4,6,7);
        hits=new SimpleObjectPool<DropEffect>(hit,12,transform);
        numbers=new SimpleObjectPool<DropEffect>(number,12,transform);
        // An extra-knight offer only occurs after the initial army is exhausted.
        squads=new Squad[Run.Remaining];
        for(int i=0;i<squads.Length;i++)
        {
            var group=squads[i]=new Squad { slot=i };
            for(int j=0;j<group.members.Length;j++)
                group.members[j]=Instantiate(fighter,transform);
            for(int j=0;j<arrows.Length;j++)
                group.arrows[j]=i==0 ? arrows[j] : Instantiate(arrows[j],transform);
        }
        foreach (var e in encounters)
        {
            if (e.kind!=Target.Patrol && e.kind!=Target.Reinforcements) continue;
            bool enemy=e.kind==Target.Patrol;
            e.guard=Instantiate(fighter,e.marker.transform);
            e.guard.Place(clips[enemy?3:0],Troop.Knight,enemy?e.hp:38,e.marker.transform.position,enemy);
        }
        for(int i=0;i<3;i++)
        {
            int index=i;
            deck[i].onClick.AddListener(()=>Select((Troop)index));
            roads[i].onClick.AddListener(()=>Deploy(index));
        }
        ads.Closed+=Closed;
        extra.onClick.AddListener(()=>{ if(Run.State==Turn.Offer) ads.Show(Slot.Extra); });
        decline.onClick.AddListener(()=>{ if(Idle && Run.State==Turn.Offer){ Run.Resolve(false); Present(); } });
        twice.onClick.AddListener(()=>{ if(Run.State==Turn.Won && !Run.Doubled) ads.Show(Slot.Double); });
        next.onClick.AddListener(()=>{ if(Idle && Run.Finished) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); });
        upgrade.onClick.AddListener(()=>{
            if(!Idle || !Run.Finished || save.gold<30) return;
            save.gold-=30;
            save.power++;
            Save();
            Refresh();
        });
        Refresh();
    }

    void LateUpdate()
    {
        view.orthographicSize=Mathf.Max(8,4.5f/view.aspect);
        // Spread nearby formations into two files without delaying their attacks.
        foreach(var group in squads)
        {
            if(group.alive==0) continue;
            int ahead=0, nearby=0;
            foreach(var other in squads)
            {
                if(other.alive==0 || other.lane!=group.lane) continue;
                if(Mathf.Abs(other.center.y-group.center.y)>1.25f) continue;
                // Keep ranged squads behind melee when their attack ranges differ.
                if(other.center.y < group.center.y ||
                    (other.center.y == group.center.y && other.slot < group.slot)) ahead++;
                nearby++;
            }
            Vector2 center=group.center;
            if(nearby>1)
            {
                center.x+=ahead%2==0 ? -.54f : .54f;
                center.y+=.98f*(ahead/2);
            }
            int index=0;
            foreach(var member in group.members)
            {
                if(!member.Alive) continue;
                Vector2 offset=Offset(index++);
                if(nearby>1) offset*=.7f;
                member.transform.position=Vector2.Lerp(member.transform.position,center+offset,Mathf.Min(1,Time.deltaTime*18));
            }
        }
    }

    void OnDestroy()
    {
        ads.Closed-=Closed;
        foreach(var sheet in clips)
            if(sheet!=null) foreach(var row in sheet) foreach(var sprite in row) Destroy(sprite);
    }

    void Select(Troop role)
    {
        if (!Ready || Run.Count(role)==0) return;
        Selected=role;
        Refresh();
    }

    void Deploy(int lane)
    {
        if (!Ready || !Run.Deploy(Selected)) return;
        var group=System.Array.Find(squads, candidate=>!candidate.deployed);
        group.deployed=true;
        group.leader=Selected;
        group.lane=lane;
        group.center=new Vector2(Road(lane),4.55f);
        for(int i=0;i<3;i++) Add(group,group.leader);
        if(Run.Count(Selected)==0)
            for(int i=0;i<deck.Length;i++)
                if(Run.Count((Troop)i)>0){ Selected=(Troop)i; break; }
        Refresh();
        StartCoroutine(Advance(group));
    }

    void Add(Squad group,Troop role)
    {
        int i=0;
        while(i<group.members.Length && group.members[i].Alive) i++;
        if(i==group.members.Length) return;
        group.members[i].Place(clips[(int)role],role,Campaign.Health(role),group.center+Offset(i),i%2==0);
        group.alive++;
        Alive++;
    }

    static void Clear(Encounter e)
    {
        e.marker.SetActive(false);
        e.label.transform.parent.gameObject.SetActive(false);
    }

    IEnumerator Advance(Squad group)
    {
        for(int i=0;i<=3;i++)
        {
            Encounter e=i==3 ? null : encounters[group.lane*3+i];
            if(e!=null && !e.marker.activeSelf) continue;
            Target kind=e==null ? Target.Fortress : e.kind;
            bool pickup=kind==Target.Gold || kind==Target.Reinforcements;
            Vector2 point=e==null ? new Vector2(group.center.x,-5.2f) : (Vector2)e.marker.transform.position;
            float stop=point.y+(pickup?0:group.leader==Troop.Archer?1.55f:.78f);
            group.Animate(Motion.March);
            while(group.center.y>stop)
            {
                group.center.y=Mathf.MoveTowards(group.center.y,stop,2.65f*Time.deltaTime);
                yield return null;
            }
            // A different formation may have reached this marker during our march.
            if(e!=null && !e.marker.activeSelf) continue;
            if(pickup)
            {
                Clear(e);
                if(kind==Target.Gold) Run.Collect(group.leader);
                else
                {
                    Add(group,Troop.Knight);
                    Add(group,Troop.Knight);
                    Recruited+=2;
                }
                Effect(point,kind==Target.Gold ? (group.leader==Troop.Worker?"+24":"+12") : "+2");
                Refresh();
                continue;
            }
            yield return Fight(group,e,kind,point);
            if(group.alive==0)
            {
                group.deployed=false;
                Run.Wipe();
                Present();
                yield break;
            }
        }
    }

    IEnumerator Fight(Squad group,Encounter e,Target kind,Vector2 point)
    {
        bool first=true;
        while(group.alive>0 && (e==null || e.hp>0))
        {
            group.Animate(Motion.Strike);
            yield return new WaitForSeconds(.25f);
            if(e!=null && e.hp==0) yield break;
            int damage=0;
            int shots=0;
            foreach(var soldier in group.members)
            {
                if(!soldier.Alive) continue;
                damage+=Campaign.Damage(soldier.Role,kind,save.power);
                if(soldier.Role!=Troop.Archer) continue;
                var arrow=group.arrows[shots++];
                arrow.transform.position=soldier.transform.position;
                arrow.transform.right=point-(Vector2)arrow.transform.position;
                arrow.enabled=true;
                Shots++;
            }
            for(float t=0;t<.15f;t+=Time.deltaTime)
            {
                for(int i=0;i<shots;i++)
                    group.arrows[i].transform.position=Vector2.MoveTowards(group.arrows[i].transform.position,point,24*Time.deltaTime);
                yield return null;
            }
            group.HideArrows();
            if(e!=null && e.hp==0) yield break;
            Effect(point,damage.ToString());
            if(e==null)
            {
                Run.StrikeGate(damage);
                if(Run.Finished)
                {
                    StopAllCoroutines();
                    foreach(var team in squads)
                    {
                        team.HideArrows();
                        team.Animate(Motion.Idle);
                    }
                    fortress.Breach();
                    Present();
                    yield break;
                }
            }
            else
            {
                e.hp=Mathf.Max(0,e.hp-damage);
                if(e.guard) e.guard.Hurt(damage);
                if(e.hp==0)
                {
                    Clear(e);
                    yield break;
                }
                e.label.text=(kind==Target.Patrol?"GUARD  ":"SPIKES  ")+e.hp;
            }
            Refresh();
            bool volley=kind==Target.Fortress;
            if(!(first && group.leader==Troop.Archer && !volley))
            {
                if(e!=null && e.guard) e.guard.Play(Motion.Strike);
                if(volley) hits.Free()?.Play(point);
                yield return new WaitForSeconds(.24f);
                if(e!=null && e.hp==0) yield break;
                foreach(var soldier in group.members)
                {
                    if(!soldier.Alive) continue;
                    hits.Free()?.Play(soldier.transform.position);
                    soldier.Hurt(volley?13:kind==Target.Patrol?23:12);
                    if(!soldier.Alive){ group.alive--; Alive--; }
                    if(!volley) break;
                }
                Refresh();
            }
            first=false;
            yield return new WaitForSeconds(.23f);
        }
    }

    void Effect(Vector2 point,string label)
    {
        hits.Free()?.Play(point);
        numbers.Free()?.Play(point+Vector2.up*.35f,label);
    }

    void Present()
    {
        if(Run.Finished)
        {
            save.gold+=Run.Loot;
            if(Run.State==Turn.Won) save.stage++;
            Save();
        }
        Refresh();
        if(Run.Finished) ads.Show(Slot.Result);
    }

    void Closed(Slot slot,bool earned)
    {
        if(slot==Slot.Extra && earned){ Run.Resolve(true); Selected=Troop.Knight; }
        if(slot==Slot.Double && earned){ save.gold+=Run.DoubleReward(); Save(); }
        Refresh();
    }

    void Save()
    {
        PlayerPrefs.SetString(key,JsonUtility.ToJson(save));
        PlayerPrefs.Save();
    }

    void Refresh()
    {
        health.maxValue=Run.MaxHP;
        health.value=Run.HP;
        healthText.text=$"FORTRESS   {Run.HP} / {Run.MaxHP}";
        status.text=$"ARMY RUSH     /     STAGE {Run.Stage}     /     GOLD {save.gold}     /     POWER {save.power}\n"+
            $"Reserve {Run.Remaining}    Active {Run.ActiveSquads}    Soldiers {Alive}    Loot {Run.Loot}";
        selection.transform.position=deck[(int)Selected].transform.position;
        for(int i=0;i<3;i++)
        {
            int count=Run.Count((Troop)i);
            deck[i].interactable=Ready && count>0;
            deck[i].GetComponentInChildren<Text>().text=$"{(Troop)i}  {count}";
            roads[i].gameObject.SetActive(Ready);
            bool occupied=false;
            foreach(var team in squads)
                if(team.alive>0 && team.lane==i) occupied=true;
            // Only hide the banner. The entire road remains a deployment target.
            roads[i].transform.GetChild(0).gameObject.SetActive(!occupied);
        }
        foreach(var e in encounters)
            if(e.kind==Target.Gold) e.label.text=Selected==Troop.Worker?"+24 GOLD":"+12 GOLD";
        hint.gameObject.SetActive(Ready);
        hint.text=Run.ActiveSquads>0 ? "Tap any road to send another squad." :
            Selected==Troop.Knight?"Knights hold the line. Tap a road to march.":
            Selected==Troop.Archer?"Archers fire first. Tap a road to march.":
            "Workers break spikes and double gold. Tap a road.";
        bool choice=Run.State==Turn.Offer;
        backdrop.SetActive(Run.Finished || choice);
        offer.SetActive(choice);
        extra.gameObject.SetActive(choice);
        decline.gameObject.SetActive(choice);
        victory.SetActive(Run.State==Turn.Won);
        defeat.SetActive(Run.State==Turn.Lost);
        next.gameObject.SetActive(Run.Finished);
        upgrade.gameObject.SetActive(Run.Finished);
        upgrade.interactable=save.gold>=30;
        twice.gameObject.SetActive(Run.State==Turn.Won && !Run.Doubled);
    }
}
