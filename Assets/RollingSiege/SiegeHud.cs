using UnityEngine;
using UnityEngine.UI;

namespace RollingSiege
{
    public sealed partial class SiegeHud : MonoBehaviour
    {
        static readonly Color Ink=new Color32(24,39,55,249), Gold=new Color32(255,211,103,255),
            Blue=new Color32(40,104,157,255), Mint=new Color32(89,217,178,255);
        static readonly string[] names={"Iron guard","Bow crew","Steel plating","Blast bolts","Saw wheels","Field forge","Gold magnet","Volley"};
        static readonly string[] details={
            "Automatically smash barriers and take up to 8 less damage from them.",
            "Auto-fires at nearby threats outside boss fights.",
            "Gain 35 hull and block up to 3 damage per hit.",
            "Bolts explode and damage nearby enemies.",
            "Block up to 4 damage from fighters on contact.",
            "A smith restores 2 hull every 5 seconds.",
            "Pull nearby gold into your cart.",
            "Fire five bolts instead of three."};
        static readonly string[] routes={"","GREENWOOD","GOLD MINES","CITADEL"};
        static readonly string[] rewards={"","Repair 15 • forest archers","Gold trails • rockfalls","Double bounty • knights"};
        readonly Text[] signs=new Text[2];
        readonly Image[] paths=new Image[2];
        RoadBattle game;
        RoadArt art;
        Font font;
        Transform root,camp,work,end,top;
        Text bank,stats,message,health,progress,title,report,garage;
        Button bonus;
        Text chain,combat,workHint;
        Image healthBar,rangeBar,reloadBar;
        readonly Image[] phaseMarks=new Image[BossPhases.Final];
        readonly Text[] labels=new Text[3],descriptions=new Text[3];
        readonly Image[] icons=new Image[3];
        readonly Button[] buy=new Button[2];
        Button sound;
        float nextUpdate;
        SiegeRun Run=>game.Run;

        [SerializeField] Texture2D studioLogo;

        System.Collections.IEnumerator Start()
        {
            if(!studioLogo || Application.isBatchMode) yield break;

            var canvas=new GameObject("Studio splash",typeof(RectTransform)).AddComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=1000;
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            var background=Panel(canvas.transform,0,0,0,0,Color.white);
            background.rectTransform.anchorMin=Vector2.zero;
            background.rectTransform.anchorMax=Vector2.one;
            background.raycastTarget=true;

            var logo=Widget<RawImage>(background.transform,"XP GROUP",0,0,0,0);
            logo.texture=studioLogo;
            logo.raycastTarget=false;
            float size=Mathf.Min(Screen.width,Screen.height)*.4f;
            logo.rectTransform.sizeDelta=Vector2.one*size;

            yield return new WaitForEndOfFrame();
            yield return new WaitForSecondsRealtime(1f);
            Destroy(canvas.gameObject);
        }

        T Widget<T>(Transform parent,string name,float x,float y,float w,float h) where T:Component
        {
            var t=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            t.SetParent(parent,false);
            t.sizeDelta=new Vector2(w,h);
            t.anchoredPosition=new Vector2(x,y);
            return t.gameObject.AddComponent<T>();
        }

        Image Panel(Transform parent,float x,float y,float w,float h,Color c)
        {
            var image=Widget<Image>(parent,"Panel",x,y,w,h);
            image.color=c;
            image.raycastTarget=false;
            return image;
        }

        Text Label(Transform parent,string value,float x,float y,float w,float h,int size,Color color)
        {
            var t=Widget<Text>(parent,value,x,y,w,h);
            t.text=value;
            t.font=font;
            t.fontSize=size;
            t.fontStyle=FontStyle.Bold;
            t.color=color;
            t.raycastTarget=false;
            t.alignment=TextAnchor.MiddleCenter;
            return t;
        }

        Button Button(Transform parent,string text,float x,float y,float w,float h,Color c,UnityEngine.Events.UnityAction action)
        {
            var bg=Panel(parent,x,y,w,h,c);
            bg.gameObject.name=text;
            bg.raycastTarget=true;
            var btn=bg.gameObject.AddComponent<Button>();
            btn.targetGraphic=bg;
            btn.navigation=new Navigation{mode=Navigation.Mode.None};
            btn.onClick.AddListener(action);
            Label(bg.transform,text,0,0,w-10,h,23,c==Gold?Ink:Color.white).name="Caption";
            return btn;
        }

        Image Meter(Transform parent,float x,float y,float w,Color c)
        {
            var bar=Panel(parent,x,y,w,10,new Color32(59,73,89,255));
            var fill=Panel(bar.transform,0,0,w,10,c);
            fill.rectTransform.pivot=new Vector2(0,.5f);
            fill.rectTransform.anchoredPosition=new Vector2(-w/2,0);
            return fill;
        }

        public void Setup(RoadBattle controller,RoadArt assets)
        {
            game=controller;
            art=assets;
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvas=new GameObject("Siege HUD",typeof(RectTransform)).AddComponent<Canvas>();
            canvas.renderMode=RenderMode.WorldSpace;
            canvas.worldCamera=game.eye;
            canvas.sortingOrder=100;
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            root=canvas.transform;
            ((RectTransform)root).sizeDelta=new Vector2(1600,900);
            root.localScale=Vector3.one*.0125f;
            root.position=Vector3.back;
            top=Panel(root,0,412,1600,76,Ink).transform;
            health=Label(top,"Hull",-570,9,370,42,27,Color.white);
            healthBar=Meter(top,-570,-20,335,Mint);
            progress=Label(top,"Distance",0,9,600,42,25,Gold);
            progress.resizeTextForBestFit=true;
            progress.resizeTextMinSize=18;
            progress.resizeTextMaxSize=25;
            rangeBar=Meter(top,0,-20,520,Gold);
            for(int i=0;i<phaseMarks.Length;i++)
                phaseMarks[i]=Panel(rangeBar.transform.parent,0,0,3,14,Ink);
            Panel(top,396,0,42,45,Color.white).sprite=art.coin;
            reloadBar=Meter(top,-342,-20,72,Mint);
            Panel(reloadBar.transform.parent,0,28,60,26,Color.white).sprite=art.missile;
            bank=Label(top,"Balance",511,0,176,75,27,Gold);
            bank.alignment=TextAnchor.MiddleLeft;
            bank.resizeTextForBestFit=true;
            bank.resizeTextMaxSize=27;
            sound=Button(top,"MENU",680,0,152,66,Blue,game.OpenMenu);
            for(int i=0;i<2;i++)
            {
                paths[i]=Panel(root,346,i==0?177:-177,548,110,Blue);
                signs[i]=Label(paths[i].transform,"Route",0,0,535,105,25,Color.white);
            }
            chain=Label(root,"Score",-632,336,245,68,23,Gold);
            combat=Label(root,"Combat",632,336,245,68,23,Mint);
            foreach(var label in new[]{chain,combat})
            {
                var edge=label.gameObject.AddComponent<Outline>();
                edge.effectColor=Ink;
                edge.effectDistance=new Vector2(2,-2);
            }
            message=Label(root,"Warning",0,342,990,52,26,Color.white);
            var outline=message.gameObject.AddComponent<Outline>();
            outline.effectColor=Ink;
            outline.effectDistance=new Vector2(2,-2);
            message.resizeTextForBestFit=true;
            message.resizeTextMinSize=17;
            message.resizeTextMaxSize=26;
            BuildGarage();
            work=Panel(root,0,0,1310,555,Ink).transform;
            stats=Label(work,"Workshop",0,200,1240,70,35,Gold);
            workHint=Label(work,"Workshop upgrades",0,135,1230,50,23,Color.white);
            for(int i=0;i<3;i++)
            {
                int choice=i;
                var b=Button(work,"Fit "+i,(i-1)*416,-70,392,325,Blue,()=>game.Pick(choice));
                labels[i]=b.GetComponentInChildren<Text>();
                labels[i].rectTransform.sizeDelta=new Vector2(380,50);
                labels[i].rectTransform.anchoredPosition=new Vector2(0,5);
                labels[i].fontSize=29;
                labels[i].color=Gold;
                icons[i]=Panel(b.transform,0,88,122,122,Color.white);
                icons[i].preserveAspect=true;
                descriptions[i]=Label(b.transform,"Description",0,-77,348,117,22,Color.white);
            }
            end=Panel(root,0,0,870,550,Ink).transform;
            title=Label(end,"Result",0,203,830,98,54,Gold);
            report=Label(end,"Rewards",0,80,830,135,28,Color.white);
            bonus=Button(end,"WATCH AD",0,-52,510,68,Blue,game.WatchVictoryAd);
            Button(end,"GARAGE",-280,-171,245,77,Blue,game.Camp);
            Button(end,"LEVEL SELECT",0,-171,260,77,Blue,()=>BrowseLevels(Run.Level/SiegeRun.Legs));
            advance=Button(end,"CONTINUE",280,-171,265,77,Gold,game.ContinueCampaign);
            BuildMenu();
        }

        public void Refresh()
        {
            bool home=Run.State==Phase.Camp;
            camp.gameObject.SetActive(home);
            work.gameObject.SetActive(Run.State==Phase.Workshop);
            message.gameObject.SetActive(Run.Moving);
            chain.gameObject.SetActive(Run.Moving);
            combat.gameObject.SetActive(Run.Moving);
            workHint.text=$"Choose a part   •   Repair up to 22 hull   •   Ballista Mk {Run.WeaponTier+1}   •   {Run.Score:N0} pts";
            reloadBar.transform.parent.gameObject.SetActive(Run.Moving);
            end.gameObject.SetActive(Run.Finished);
            RefreshMenu(home);
            var g=Run.Garage;
            if(home || game.MenuOpen) RefreshGarage(g);
            if(home)
            {
                string checkpoint=g.AtWorkshop?"WORKSHOP":g.Stage==SiegeRun.Legs?"FORTRESS":$"LEVEL {g.NextLevel+1}";
                chapterStatus.text=g.Complete?"CAMPAIGN COMPLETE  •  50 / 50":$"CHAPTER {g.clearedChapters+1} / 10  •  {checkpoint}";
                launch.interactable=!g.Complete;
                launch.GetComponentInChildren<Text>(true).text=g.Complete?"CAMPAIGN COMPLETE":
                    g.NextLevel==0 && !g.AtWorkshop?"START RUN":"CONTINUE";
            }
            garage.text=$"GARAGE     /     Hull Lv {g.armour}      •      Attack Lv {g.attack}      •      Wins {g.wins}";
            for(int i=0;i<2;i++)
            {
                int cost=g.Cost(i==0);
                buy[i].interactable=cost<=g.gold;
                buy[i].GetComponentInChildren<Text>(true).text=(i==0?"Hull +8":"Attack +1")+$"    /    {cost} gold";
            }
            stats.text=$"WORKSHOP   •   LEVEL {Run.Level+1} / 50   •   "+(Run.IsReplay?"REPLAY":"SAVED");
            for(int i=0;i<3;i++)
            {
                int id=(int)Run.choices[i];
                labels[i].text=names[id];
                descriptions[i].text=details[id];
                icons[i].sprite=art.gear[id];
            }
            bonus.gameObject.SetActive(game.CanWatchVictoryAd || Run.BonusClaimed);
            bonus.interactable=!Run.BonusClaimed;
            bonus.GetComponentInChildren<Text>().text=Run.BonusClaimed?
                $"+{Run.VictoryBonus} BONUS GOLD SAVED":$"WATCH AD   +{Run.VictoryBonus} GOLD (50%)";
            bool victory=Run.State==Phase.Victory;
            title.text=!victory?"CART WRECKED":Run.IsReplay?"FORTRESS FALLEN":
                g.Complete?"CAMPAIGN COMPLETE":$"CHAPTER {Run.Chapter} COMPLETE";
            advance.interactable=!g.Complete;
            advance.GetComponentInChildren<Text>(true).text=g.Complete?"COMPLETE":
                Run.IsReplay?"CAMPAIGN":victory?"NEXT CHAPTER":"RETRY";
            report.text=$"{(int)Run.Distance} m     /     {Run.Kills} destroyed     /     +{Run.Loot} gold\nGarage balance     {g.gold} gold\n{Run.Score:N0} points     /     Best chain   {Run.BestChain}";
            nextUpdate=0;
            Tick();
        }

        public void Tick()
        {
            if(Time.unscaledTime<nextUpdate) return;
            nextUpdate=Time.unscaledTime+.08f;
            bool home=Run.State==Phase.Camp;
            if(home) demo.interactable=Run.Reload<=0;
            int max=home?Run.Garage.Hull:Run.MaxHp;
            health.text=$"HULL    {(home?max:Run.Hp)} / {max}";
            healthBar.rectTransform.localScale=new Vector3(home?1:(float)Run.Hp/max,1,1);
            float charge=game.Charge;
            bool winding=charge>.15f && Run.Reload<=0;
            reloadBar.color=winding?charge>=1?Color.cyan:Gold:Mint;
            reloadBar.rectTransform.localScale=new Vector3(winding?charge:1-Mathf.Clamp01(Run.Reload/Run.Garage.Interval),1,1);
            if(Run.Moving)
            {
                chain.text=$"{Run.Score:N0} PTS"+(Run.Chain>0?$"\n{Run.Chain} CHAIN   x{Run.Multiplier}":"");
                chain.color=Run.ChainTime>0 && Run.ChainTime<1?new Color(1,.55f,.2f):Gold;
                string weapon=winding?(charge>=1?"RELEASE!":$"CHARGE {charge:P0}"):$"BALLISTA  Mk {Run.WeaponTier}";
                combat.text=weapon+"\n"+game.CombatNotice;
                combat.color=winding?Color.cyan:Color.white;
            }
            bank.text=(home||Run.Finished?Run.Garage.gold:Run.Loot).ToString();
            bool boss=Run.State==Phase.Fortress;
            for(int i=0;i<2;i++)
            {
                paths[i].gameObject.SetActive(Run.AtFork);
                if(!Run.AtFork) continue;
                int route=(int)(i==0?Run.North:Run.South);
                bool selected=(game.Position.y>=0)==(i==0);
                paths[i].color=selected?Gold:Blue;
                signs[i].color=selected?Ink:Color.white;
                signs[i].text=routes[route]+"\n"+rewards[route];
            }
            string stage=Campaign.Levels[Run.Level].title.ToUpperInvariant();
            string chapter=Run.IsReplay?"REPLAY":$"CH {Run.Chapter}";
            bool fight=game.MiniActive || boss;
            int bossMax=game.MiniActive?game.MiniMax:48;
            for(int i=0;i<phaseMarks.Length;i++)
            {
                phaseMarks[i].enabled=fight;
                if(fight) phaseMarks[i].rectTransform.anchoredPosition=
                    new Vector2(520*(BossPhases.Threshold(bossMax,i+1)/(float)bossMax-.5f),0);
            }
            rangeBar.color=fight && game.PhaseGuard?Color.cyan:
                fight && game.stages.Enraged?new Color(1,.26f,.15f):Gold;
            progress.text=home?$"{Run.Garage.machine}   /   {Run.Garage.commander}   /   {Run.Garage.ammo}":game.MiniActive?$"L{Run.Level+1}  {game.MiniName}  {game.stages.Label}  {game.MiniHP} / {game.MiniMax}":boss?$"FORTRESS  {game.stages.Label}  {game.GateHP} / 48":$"{chapter}   L{Run.Level+1}  {stage}    {(int)Run.LegDistance} / {Run.LegLength} m";
            rangeBar.rectTransform.localScale=new Vector3(game.MiniActive?(float)game.MiniHP/game.MiniMax:boss?game.GateHP/48f:Run.LegDistance/Run.LegLength,1,1);
            message.text=game.MiniActive?game.MiniHint:Run.AtFork?$"STEER UP OR DOWN   •   {Mathf.CeilToInt(Run.NextFork-Run.LegDistance)} m":boss?game.FortressHint:game.RoadHint;
            if(fight && game.PhaseGuard) message.text="SHIELD • "+message.text;
        }
    }
}
