using UnityEngine.EventSystems;
using UnityEngine;
using System.Collections.Generic;

namespace RollingSiege
{
    public sealed partial class RoadBattle : MonoBehaviour
    {
        sealed class Actor
        {
            public Enemy type;
            public Hazard hazard;
            public Vector2 origin;
            public float delay;
            public Actor previous;
            public Ammo ammo;
            public bool piercing,charged,grazed,eliteFired;
            public int splash;
            public SpriteRenderer payload;
            public float frost,nextBurn;
            public int burn;
            public SpriteRenderer art;
            public Vector2 pos, velocity, coverSize;
            public int hp,attackStep;
            public float age, flash, timer;
            public bool live, squad, committed, ambusher;
            public float lane;
            public Vector2 aim;
            public SpriteRenderer tell;
        }
        sealed class Effect
        {
            public SpriteRenderer art;
            public float age;
            public Rigidbody2D body;
        }

        const float CartX=-5.65f;
        const int PoolSize=144;
        readonly List<Actor> actors=new();
        readonly List<Effect> effects=new();
        readonly List<Effect> debris=new();
        public RoadArt art;
        public SiegeHud hud;
        public Camera eye;
        public SiegeRun Run {get; private set;}
        public int GateHP {get; private set;}
        public int Breaks {get; private set;}
        public int Shots {get; private set;}
        public int Foes {get; private set;}
        public bool Muted => speaker.mute;
        public Vector2 Position => art.motor.position;
        string saveKey;
        float clock,road,spawn,autoFire,attack,shake,heal,aimY,holdTime;
        bool gateStarted, dragged;
        Vector2 press,dragOrigin;
        float aimX=CartX;
        public int LargestWave {get; private set;}
        int finger=-2, pattern, blastIndex, scrapIndex, seed;
        Camera cam;
        AudioSource speaker;
        AudioClip crunch,shot,blast,chime;
        SpriteRenderer warning,column;
        readonly RoadHazards terrain=new();
        static readonly string[] dangerNames={
            "TANGLING ROOTS","ROCKFALL","THIN ICE","QUICKSAND","POISON POOL",
            "LAVA VENT","CURSED RUNE","GHOST","CROSSWIND","SPIKE TRAP"};
        static readonly string[] hitHints={
            "ROOTS  •  Steering slowed","ROCKFALL  •  Impact","ICE  •  Low traction",
            "QUICKSAND  •  Speed reduced","POISON  •  Hull damage","LAVA  •  Impact",
            "CURSE  •  Cannon jammed","GHOST  •  Reload delayed","WIND  •  Countersteer","SPIKES  •  Reload delayed"};
        internal string RoadHint
        {
            get
            {
                if(terrain.Visible)
                {
                    string dodge=terrain.Lane==0?"MOVE UP OR DOWN":terrain.Lane>0?"MOVE DOWN":"MOVE UP";
                    return dangerNames[(int)terrain.Kind]+"  •  "+dodge;
                }
                if(ambushTime>0)
                    return ambushLane>0?"AMBUSH ABOVE  •  MOVE DOWN":"AMBUSH BELOW  •  MOVE UP";
                return terrain.Active?hitHints[(int)terrain.Kind]:Run.LegDistance<7?"Drag to dodge   •   Tap to fire   •   Hold to charge":"";
            }
        }
        float dangerY;
        System.Random rng;
        public bool Warning => warning.enabled;
        public float DangerY => dangerY;

        void Awake()
        {
            Application.targetFrameRate=60;
            Screen.orientation=ScreenOrientation.LandscapeLeft;
            saveKey=Application.isBatchMode?"RollingSiege.test":"RollingSiege.v1";
            seed=Application.isBatchMode ? 812 : System.Environment.TickCount;
            cam=eye;
            art.Setup();
            SetupCombat();
            ambushBand=art.Draw("Ambush lane",art.blank,0,0,6,1.65f,-19);
            ambushArrow=art.Draw("Ambush direction",art.missile,0,0,1.45f,.68f,-18);
            ambushArrow.flipX=true;
            speaker=gameObject.AddComponent<AudioSource>();
            ReadSettings();
            crunch=Sound(.18f,120,.48f);
            shot=Sound(.14f,480,.1f);
            blast=Sound(.43f,80,.68f);
            chime=Sound(.21f,1090,.01f);
            for(int i=0;i<PoolSize;i++)
            {
                var a=new Actor { art=art.Draw("Encounter",art.coin,0,0,1,1,0) };
                a.art.enabled=false;
                actors.Add(a);
            }
            for(int i=0;i<32;i++)
            {
                var r=art.Draw("Impact",art.blast[0],0,0,2,2,68);
                r.enabled=false;
                effects.Add(new Effect{art=r});
                var d=art.Draw("Splinter",art.deck,0,0,.4f,.15f,61);
                d.enabled=false;
                var body=d.gameObject.AddComponent<Rigidbody2D>();
                body.gravityScale=.7f;
                body.simulated=false;
                debris.Add(new Effect{art=d,body=body});
            }
            warning=art.Draw("Incoming barrage",art.blank,0,0,20,1.5f,-22);
            column=art.Draw("Incoming column",art.blank,0,0,1.4f,9.3f,-22);
            column.color=new Color(1,.38f,.04f,.36f);
            hud.Setup(this,art);
            Camp();
            victoryAds.Initialize();
        }

        AudioClip Sound(float duration,float pitch,float noise)
        {
            float[] samples=new float[(int)(22050*duration)];
            for(int i=0;i<samples.Length;i++)
            {
                float t=(float)i/samples.Length;
                samples[i]=(1-t)*(1-t)*(noise*Random.Range(-1f,1f)+(1-noise)*Mathf.Sin(i*pitch*.000285f*(1-.35f*t)));
            }
            var clip=AudioClip.Create("Siege",samples.Length,1,22050,false);
            clip.SetData(samples,0);
            return clip;
        }

        public void SoundToggle(){ speaker.mute=!speaker.mute; SaveSettings(); hud.Refresh(); }
        void Save()
        {
            PlayerPrefs.SetString(saveKey,JsonUtility.ToJson(Run.Garage));
            PlayerPrefs.Save();
        }
        public void Buy(bool hull)
        {
            if(Run.State!=Phase.Camp || !Run.Garage.Buy(hull)) return;
            Save();
            speaker.PlayOneShot(chime,.32f);
            hud.Refresh();
        }

        public void Camp()
        {
            ClearField();
            var garage=JsonUtility.FromJson<Garage>(PlayerPrefs.GetString(saveKey,"{}"))??new Garage();
            Run=new SiegeRun(garage,seed++);
            rng=new System.Random(seed);
            eliteLevel=-1;
            GateHP=Breaks=Shots=Foes=pattern=LargestWave=0;
            branch=1;
            manualUntil=0;
            art.motor.rotation=0;
            aimX=CartX;
            road=autoFire=shake=heal=aimY=0;
            spawn=7;
            gateStarted=shield=false;
            stages.Reset();
            champion=null;
            Victories=0;
            lastChallenge=-1;
            ResetInput();
            art.motor.position=new Vector2(CartX,0);
            art.motor.linearVelocity=Vector2.zero;
            prayer=6;
            preview=null;
            hud.Refresh();
        }

        void ClearField()
        {
            // Replay can start a new road without rendering a frame in camp.
            ResetAttachments();
            art.ClearGateRubble();
            CancelAmbush();
            terrain.Reset();
            art.HideHazard();
            art.contact.enabled=false;
            chilled=0;
            foreach(var a in actors) Hide(a);
            foreach(var e in effects) e.art.enabled=false;
            foreach(var d in debris){ d.art.enabled=false; d.body.simulated=false; }
            warning.enabled=column.enabled=false;
        }

        public void StartRun()
        {
            if(Run.State!=Phase.Camp) return;
            Run.Start();
            if(Run.Chapter>1) victoryAds.Preload();
            if(Run.State!=Phase.Camp) EnterStage();
        }

        void EnterStage()
        {
            ResetPreview();
            ClearField();
            road=Run.Distance;
            spawn=road+(Run.Upgrades==0 && Run.Path==Route.Approach?7:3);
            if(Run.State==Phase.Fortress) BeginFortress();
            art.cart.localScale=Vector3.one*(1+.035f*Run.Upgrades);
            ResetInput();
            hud.Refresh();
        }

        public void Pick(int index)
        {
            if(Run.State!=Phase.Workshop) return;
            Run.Choose(index);
            CancelAmbush();
            terrain.Reset();
            if(!Run.IsReplay) Save();
            road=Run.Distance;
            if(Run.Upgrades>=2) aimX=Mathf.Max(aimX,-7.15f);
            spawn=Run.Distance+3;
            pattern=0;
            speaker.PlayOneShot(chime,.4f);
            if(Run.State==Phase.Fortress) BeginFortress();
            hud.Refresh();
        }

        void BeginFortress()
        {
            ClearField();
            stages.Reset();
            GateHP=48;
            attack=2.5f;
            for(int i=-1;i<=1;i++) Spawn(Enemy.Gate,5.6f,i*2.5f);
            gateStarted=true;
        }

        const float GoldSize=.72f, PineSize=3.2f;

        Actor Spawn(Enemy type,float x,float y,float vx=0,float vy=0)
        {
            foreach(var a in actors)
            {
                if(a.live) continue;
                a.live=true;
                a.squad=a.committed=a.ambusher=false;
                a.lane=y;
                a.previous=null; a.frost=a.burn=0;
                a.type=type;
                a.hazard=Hazard.None;
                a.charged=a.grazed=a.eliteFired=false;
                a.delay=0;
                a.attackStep=0;
                if(type==Enemy.Bolt)
                {
                    a.ammo=Run.Garage.ammo;
                    a.piercing=Run.Garage.machine==Machine.Royal;
                    a.splash=Run.Garage.BlastDamage+(Run.Has(Gear.Powder)?1:0);
                }
                a.pos=new Vector2(x,y);
                a.velocity=new Vector2(vx,vy);
                a.age=a.flash=0;
                a.timer=1.05f;
                a.hp=1;
                float w=1,h=1;
                Sprite s;
                switch(type)
                {
                    case Enemy.Cannon:s=art.cannon;w=1.32f;h=.99f;a.hp=4+Threat;break;
                    case Enemy.Champion:s=art.boss.Frame(0,0,false,StrikeDuration,round,Windup);w=h=s.bounds.size.x;a.hp=MiniMax;break;
                    case Enemy.Ranger:s=art.rangers[0];w=h=3;a.hp=2;break;
                    case Enemy.Sentry:s=art.sentries[0];w=h=3;a.hp=2;break;
                    case Enemy.Miner:s=art.miners[0];w=h=3;a.hp=2;break;
                    case Enemy.Knight:s=art.guards[0];w=h=3;a.hp=4;break;
                    case Enemy.Arrow:s=art.missile;w=1.3f;h=.49f;break;
                    case Enemy.Pine:s=art.pineBlock;w=h=PineSize;a.hp=3;break;
                    case Enemy.Boulder:s=art.rock;w=1.58f;h=1.35f;a.hp=3;break;
                    case Enemy.Rampart:s=art.rampart;w=1.75f;h=2.1f;a.hp=6;break;
                    case Enemy.Torch: s=art.light[0]; w=h=2.65f; a.hp=2;break;
                    case Enemy.Bomber: s=art.bomber[0]; w=h=2.55f; a.hp=3;break;
                    case Enemy.Keg: s=art.rolling[0]; w=h=1.75f;break;
                    case Enemy.Fence: s=art.deck;w=1.85f;h=.64f;a.hp=3;break;
                    case Enemy.Tower: s=art.fortress;w=3.65f;h=2.74f;a.hp=5;break;
                    case Enemy.Repair: s=art.worker[0];w=h=2.7f;break;
                    case Enemy.Bolt: s=art.missile;w=.94f;h=.35f;break;
                    case Enemy.Bomb: s=art.bomb;w=h=.89f;break;
                    case Enemy.Gate: s=art.fortress;w=4.7f;h=3.52f;a.hp=16;break;
                    case Enemy.Gold:s=art.coin;w=h=GoldSize;break;
                    case >=Enemy.BriarBoar and <=Enemy.CrownBattery:
                        s=art.LocalFrame(type,0);
                        a.hp=WorldEnemies.Health(type);
                        w=h=a.hp==5?1.9f:1.65f;
                        break;
                    default:throw new System.ArgumentOutOfRangeException(nameof(type));
                }
                a.coverSize=type switch
                {
                    Enemy.Boulder or Enemy.Rampart or Enemy.Tower or Enemy.Gate=>new Vector2(w,h),
                    Enemy.Pine=>new Vector2(1.6f,2),
                    Enemy.Fence=>new Vector2(h,w),
                    _=>Vector2.zero
                };
                var r=a.art;
                RoadArt.Fit(r,s,w,h);
                r.flipX=type==Enemy.Torch || type==Enemy.Bomber || type==Enemy.Champion || type==Enemy.Ranger || type==Enemy.Sentry || type==Enemy.Miner || type==Enemy.Knight;
                r.color=Color.white;
                r.transform.position=a.pos;
                r.transform.rotation=Quaternion.Euler(0,0,type==Enemy.Fence?90:0);
                r.enabled=true;
                r.sortingOrder=15-(int)(y*3);
                return a;
            }
            return null;
        }
        void Hide(Actor a)
        {
            ForgetAttachment(a);
            a.live=false;
            a.art.enabled=false;
            if(a.payload) a.payload.enabled=false;
            if(a.tell) a.tell.enabled=false;
        }

        void Wave()
        {
            int wave=pattern++;
            if(SquadPlan.CanAmbush(Run,wave) && !terrain.Visible && !terrain.Active)
            {
                BeginAmbush();
                return;
            }
            var plan=new SquadPlan(Run.Path,Run.Level,wave,Position.y,rng.Next(3));
            int rows=plan.rows,barrierRow=(int)plan.shape%plan.rows;
            float gap=plan.opening;
            int count=0;
            bool leadPlaced=false,supportPlaced=false;
            bool promote=EliteWindow();
            for(int row=0;row<rows;row++)
            {
                float x=plan.X(row,false);
                float y=plan.lead;
                float opposite=plan.support;
                Enemy front=Enemy.Torch, rear=Enemy.Torch;
                switch(Run.Path)
                {
                    case Route.Grove:
                        front=Enemy.Ranger;
                        rear=row==barrierRow?Enemy.Pine:row==0?Enemy.Torch:Enemy.Ranger;
                        break;
                    case Route.Mines:
                        front=row%2==0?Enemy.Miner:Enemy.Bomber;
                        rear=row==barrierRow?Enemy.Boulder:Enemy.Miner;
                        break;
                    case Route.Citadel:
                        front=row==barrierRow?Enemy.Rampart:Enemy.Knight;
                        rear=row%2==0?Enemy.Sentry:Enemy.Knight;
                        break;
                    default:
                        rear=row==0?Enemy.Torch:plan.shape==Formation.Ranks ? Enemy.Keg : Enemy.Fence;
                        if(Run.Level>0 && row==0) front=Enemy.Ranger;
                        if(Run.Level>=3 && row==1) rear=Enemy.Knight;
                        break;
                }
                // Leave the entire dodge lane free of stationary defenses.
                float rearX=plan.X(row,true);
                if(front==Enemy.Rampart && RoadEvents.EscapeLane(Run.LegDistance+x,Run.LegLength))
                    front=Enemy.Knight;
                if(rear==Enemy.Pine && RoadEvents.EscapeLane(Run.LegDistance+rearX,Run.LegLength))
                    rear=Enemy.Ranger;
                if(!leadPlaced && WorldEnemies.Fighter(front))
                {
                    front=WorldEnemies.Pick(Run.Level,wave,false,front);
                    leadPlaced=true;
                }
                if(!supportPlaced && WorldEnemies.Fighter(rear))
                {
                    rear=WorldEnemies.Pick(Run.Level,wave,true,rear);
                    supportPlaced=true;
                }
                var leader=Deploy(front,x,y,plan.Delay(row,false));
                if(promote && leader!=null && WorldEnemies.IsLocal(front))
                {
                    Promote(leader);
                    promote=false;
                }
                if(rear==Enemy.Boulder) Spawn(rear,x,opposite,-1.4f,opposite>0?-2:2);
                else
                {
                    float delay=plan.Delay(row,true);
                    if(WorldEnemies.IsLocal(rear)) delay+=1.1f;
                    Deploy(rear,rearX,opposite,delay);
                }
                count+=2;
            }
            LargestWave=Mathf.Max(LargestWave,count);
            if(Run.Path==Route.Grove && plan.shape==Formation.Ranks) Spawn(Enemy.Repair,13,gap);
            else if(Run.Path==Route.Mines || plan.shape==Formation.Echelon)
                for(int i=0;i<3;i++) Spawn(Enemy.Gold,11.5f+i*1.2f,gap);
        }

        int lastChallenge;
        float manualUntil;
        int branch=1;
        public void Aim(float y)
        {
            aimY=Mathf.Clamp(y,-2.85f,2.85f);
            manualUntil=Time.time+1.3f;
        }

        readonly RoadObstacles defenses=new();
        bool StationaryDefense(Actor a)=>!MiniActive && a.coverSize.x>0 && a.velocity==Vector2.zero;

        // Wave defenses use screen positions, unlike the fixed map. Reuse the list between frames.
        void GatherDefenses()
        {
            defenses.Clear();
            foreach(var a in actors)
                if(a.live && StationaryDefense(a))
                    defenses.Add(a.pos.x,a.pos.y,a.coverSize.x,a.coverSize.y);
        }

        float Travel(Vector2 position,float delta,bool vertical)
        {
            float allowed=art.Cover(Run).Travel(MapOffset+position.x,position.y,delta,vertical,Run.Upgrades);
            return defenses.Travel(position.x,position.y,allowed,vertical,Run.Upgrades);
        }

        float MapOffset=>Run.LegDistance-(Run.Path==Route.Approach?0:SiegeRun.ForkEnd);

        bool Covered(Vector2 from,Vector2 to,float scroll=0)
        {
            float offset=MapOffset;
            return art.Cover(Run).Blocks(from.x+offset-scroll,from.y,to.x+offset,to.y);
        }

        void FollowRoute()
        {
            var body=art.motor;
            if(Run.Path==Route.Approach || MiniActive || Run.AtFork)
            {
                body.rotation=0;
                return;
            }
            int i=(int)Run.Path-1;
            float x=Run.LegDistance-SiegeRun.ForkEnd+body.position.x;
            if(i==2 && Mathf.Abs(aimY)>.35f && Time.time<manualUntil) branch=aimY>0?1:-1;
            int sign=i==2?branch:1;
            if(Time.time>=manualUntil && finger==-2 && ambushTime<=0 && !terrain.Visible && !terrain.Active)
                aimY=Mathf.MoveTowards(aimY,sign*RoadArt.Bend(i,x+.45f,Run.Level),Time.fixedDeltaTime*6);
            body.rotation=sign*RoadArt.Angle(i,x,Run.Level)*.78f;
        }
        public void Shoot()=>Fire(false);

        void Fire(bool charged)
        {
            if(MenuOpen || !Run.Moving || Run.Reload>0) return;
            Run.Reload=Run.Garage.Interval;
            Shots++;
            speaker.PlayOneShot(shot,.32f);
            Vector2 muzzle=art.LaunchPoint;
            if(Covered(Position,muzzle)) return;
            int spread=Run.Has(Gear.Volley)?2:1;
            float speed=15+Run.Upgrades;
            for(int i=-spread;i<=spread;i++)
            {
                bool special=charged && i==0;
                var bolt=Spawn(Enemy.Bolt,muzzle.x,muzzle.y,special?speed+4:speed,i*1.65f);
                if(!special || bolt==null) continue;
                bolt.charged=bolt.piercing=true;
                RoadArt.Fit(bolt.art,art.missile,1.65f,.66f);
                speaker.PlayOneShot(chime,.4f);
            }
        }

        void ResetInput()
        {
            chargeFinger=finger=-2;
            dragged=false;
        }

        public void Pointer(int id,Vector2 p,bool down,bool up,bool cancel)
        {
            if(MenuOpen || !Run.Moving) return;
            if(id==chargeFinger)
            {
                if(cancel || up)
                {
                    if(!cancel) Fire(Time.unscaledTime-chargeStart>=ChargeSeconds);
                    chargeFinger=-2;
                }
                return;
            }
            if(down && !EventSystem.current.IsPointerOverGameObject(id))
            {
                if(finger!=-2)
                {
                    if(id!=finger && chargeFinger==-2)
                    {
                        chargeFinger=id;
                        chargeStart=Time.unscaledTime;
                    }
                    return;
                }
                finger=id;
                press=p;
                dragOrigin=Position;
                dragged=false;
                holdTime=Time.unscaledTime;
            }
            if(finger!=id) return;
            if(cancel){ finger=-2;return; }
            float slop=Mathf.Max(8,cam.pixelHeight*.014f);
            if((p-press).sqrMagnitude>slop*slop) dragged=true;
            if(dragged)
            {
                float scale=2*cam.orthographicSize*Sensitivity/Mathf.Max(1,cam.pixelHeight);
                Vector2 target=dragOrigin+(p-press)*scale;
                // Keep the wheels clear of the HUD and leave room to shoot at the gate.
                aimX=Mathf.Clamp(target.x,Run.Upgrades>=2?-7.15f:-7.8f,2.15f);
                Aim(target.y);
            }
            if(!up) return;
            if(!dragged && chargeFinger==-2) Fire(Time.unscaledTime-holdTime>=ChargeSeconds);
            finger=-2;
        }

        float CameraSize=>Mathf.Max(5.625f,10/cam.aspect);

        void LateUpdate()
        {
            if(MenuOpen || Time.frameCount==resumeFrame) return;
            cam.orthographicSize=CameraSize;
            cam.transform.position=new Vector3(0,ShakeEnabled?Mathf.Sin(clock*32)*shake*.36f:0,-10);
            if(!Run.Moving) return;
            if(Input.touchCount>0)
            {
                for(int i=0;i<Input.touchCount;i++)
                {
                    Touch t=Input.GetTouch(i);
                    Pointer(t.fingerId,t.position,t.phase==TouchPhase.Began,t.phase==TouchPhase.Ended,t.phase==TouchPhase.Canceled);
                }
            }
            else if(finger>=0 || chargeFinger>=0) ResetInput();
            else Pointer(-1,Input.mousePosition,Input.GetMouseButtonDown(0),Input.GetMouseButtonUp(0),false);
            if(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)) Aim(aimY+Time.deltaTime*7);
            if(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)) Aim(aimY-Time.deltaTime*7);
            int horizontal=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)
                -(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
            if(horizontal!=0)
                aimX=Mathf.Clamp(aimX+horizontal*Time.deltaTime*7,Run.Upgrades>=2?-7.15f:-7.8f,2.15f);
            if(Input.GetKey(KeyCode.F)) Shoot();
        }

        void FixedUpdate()
        {
            var m=art.motor;
            if(!Run.Moving){ m.linearVelocity=Vector2.zero; return; }
            FollowRoute();
            var wanted=Vector2.ClampMagnitude((new Vector2(aimX,aimY)-m.position)*11,9);
            if(chilled>0) wanted=Vector2.ClampMagnitude(wanted,4.5f);
            wanted.y=wanted.y*terrain.Steering+terrain.Drift;
            float dt=Time.fixedDeltaTime;
            var velocity=Vector2.Lerp(m.linearVelocity,wanted,21*dt*terrain.Grip);
            GatherDefenses();
            float dx=Travel(m.position,velocity.x*dt,false);
            float dy=Travel(m.position+Vector2.right*dx,velocity.y*dt,true);
            m.linearVelocity=new Vector2(dx/dt,dy/dt);
        }

        void Update()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if(Input.GetKeyDown(KeyCode.Escape))
            {
                Application.Quit();
                return;
            }
#endif
            if(MenuOpen) return;
            float dt=Time.deltaTime;
            clock+=dt;
            chilled=Mathf.Max(0,chilled-dt);
            shake=Mathf.Max(0,shake-1.1f*dt);
            Effects(dt);
            noticeTime=Mathf.Max(0,noticeTime-dt);
            if(Run.State==Phase.Camp) Preview(dt);
            if(Run.Moving)
            {
                int turns=Run.Turns;
                GatherDefenses();
                float cruise=SiegeRun.Cruise*terrain.Throttle;
                float limit=Travel(Position,cruise*dt,false);
                Run.Tick(dt,Position.y,MiniActive,limit);
                // Keep the steering target under player control while the nose is blocked.
                if(!MiniActive && limit<Mathf.Min(cruise,Run.Speed)*dt) manualUntil=Time.time+1.3f;
                if(Run.Turns!=turns)
                {
                    CancelAmbush();
                    pattern=0;
                    branch=Position.y>=0?1:-1;
                    spawn=Run.Distance;
                    speaker.PlayOneShot(chime,.35f);
                }
                if(Run.State==Phase.Workshop)
                {
                    if(!Run.IsReplay) Save();
                    ResetInput();
                    hud.Refresh();
                    return;
                }
                float step=Run.Distance-road;
                road=Run.Distance;
                if(!gateStarted && !MiniActive && lastChallenge!=Run.Upgrades && Run.LegDistance>=Run.BossDistance) Challenge();
                // A wave starts up to 19 m ahead. Keep defenses out of the decision area.
                bool clearFork=Run.Path==Route.Approach || !Run.HasFork ||
                    Run.NextFork-Run.LegDistance>RoadEvents.Warning+22;
                if(!gateStarted && road>=spawn && !Run.AtFork && clearFork && Run.LegDistance<Run.LegLength-40)
                {
                    Wave();
                    spawn=road+SquadPlan.Spacing(Run.Path);
                }
                UpdateAmbush(dt);
                if(gateStarted) Boss(dt);
                if(Run.Garage.commander==Commander.Monk && (prayer-=dt)<=0){ Run.Heal(2); prayer=6; }
                if(Run.Has(Gear.Forge) && (heal-=dt)<=0){ Run.Heal(2); heal=5; }
                if(!MiniActive && !gateStarted && Run.Has(Gear.Archer) && (autoFire-=dt)<=0) Assist();
                foreach(var a in actors)
                {
                    if(!Run.Moving) break;
                    if(a.live && a.type!=Enemy.Gold) TickActor(a,dt,step);
                }
                // Resolve bags after the pines have scrolled to their current positions.
                foreach(var a in actors)
                {
                    if(!Run.Moving) break;
                    if(a.live && a.type==Enemy.Gold) TickActor(a,dt,step);
                }
                if(Run.Moving && !MiniActive && !gateStarted &&
                   terrain.Step(Run,dt,Position.x,Position.y))
                {
                    shake=.08f;
                    speaker.PlayOneShot(crunch,.22f);
                }
                if(Run.Finished)
                {
                    CancelAmbush();
                    ResetInput();
                    Save();
                    warning.enabled=column.enabled=false;
                    hud.Refresh();
                }
            }
            if(terrain.Visible && Run.State==Phase.Road && !MiniActive)
                art.ShowHazard(terrain,Run.LegDistance,clock);
            else art.HideHazard();
            art.Tick(Run,clock,road,2*CameraSize*cam.aspect);
            art.Evolve(Run,Charge);
            hud.Tick();
        }

        void Boss(float dt)
        {
            attack-=dt;
            if(attack<=1.1f)
            {
                if(!warning.enabled && !column.enabled) mark=Position;
                if(stages.Index==1) WarnColumn(mark.x);
                else Telegraph(mark.y);
            }
            if(attack>0) return;
            warning.enabled=column.enabled=false;
            stages.Release();
            attack=2.05f/stages.Pace;
            switch(stages.Index)
            {
                case 1:
                    for(int side=-1;side<=1;side+=2)
                        Cast(Enemy.Bomb,new Vector2(mark.x,side*4.4f),Vector2.down*(side*6));
                    break;
                case 2:
                    for(int side=-1;side<=1;side+=2)
                    {
                        var source=new Vector2(6,side*2.5f);
                        Cast(Enemy.Bomb,source,(mark-source).normalized*10);
                    }
                    break;
                default:
                    for(int i=-1;i<=1;i++)
                        Cast(Enemy.Bomb,new Vector2(6,mark.y+i*.48f),Vector2.left*(stages.Enraged?12:10),
                            stages.Enraged?Hazard.Return:Hazard.None);
                    break;
            }
        }

        static bool Target(Enemy type)=>type!=Enemy.Bolt && type!=Enemy.Gold && type!=Enemy.Repair;
        void Assist()
        {
            autoFire=.68f;
            Actor best=null;
            float nearest=16;
            foreach(var a in actors)
            {
                if(!a.live || !Target(a.type) || a.pos.x<=Position.x) continue;
                float d=Vector2.Distance(a.pos,Position);
                if(d<nearest && !Covered(Position,a.pos)){ nearest=d;best=a; }
            }
            if(best==null)return;
            var v=(best.pos-Position).normalized*17;
            Spawn(Enemy.Bolt,Position.x,Position.y,v.x,v.y);
        }

        // Destructible cover absorbs enemy arrows and takes damage even from piercing bolts.
        Actor FirstCover(Vector2 from,Vector2 to,out float fraction)
        {
            Actor hit=null;
            fraction=float.PositiveInfinity;
            foreach(var a in actors)
            {
                if(!a.live || a.coverSize.x==0) continue;
                Vector2 half=a.coverSize*.5f;
                float entry=RoadObstacles.Entry(from.x,from.y,to.x,to.y,
                    a.pos.x-half.x,a.pos.x+half.x,a.pos.y-half.y,a.pos.y+half.y);
                if(entry>=fraction) continue;
                fraction=entry;
                hit=a;
            }
            return hit;
        }

        bool GoldBlocked(Vector2 from,Vector2 to)
        {
            const float margin=GoldSize/2+.06f;
            float offset=MapOffset;
            if(art.Cover(Run).Blocks(from.x+offset,from.y,to.x+offset,to.y,margin)) return true;
            // Destructible pines have smaller combat hitboxes than their visible crowns.
            const float extent=PineSize/2+margin;
            foreach(var tree in actors)
            {
                if(!tree.live || tree.type!=Enemy.Pine) continue;
                Vector2 p=tree.pos;
                if(RoadObstacles.Entry(from.x,from.y,to.x,to.y,p.x-extent,p.x+extent,
                    p.y-extent,p.y+extent)<=1) return true;
            }
            return false;
        }

        bool PlaceGold(Actor bag)
        {
            if(!GoldBlocked(bag.pos,bag.pos)) return true;
            // Prefer the nearest clear spot toward the road center.
            float inward=bag.pos.y>0?-1:1;
            for(int i=1;i<=24;i++)
                for(int sign=1;sign>=-1;sign-=2)
                {
                    var spot=bag.pos+Vector2.up*(inward*sign*i*.25f);
                    if(Mathf.Abs(spot.y)>2.85f || GoldBlocked(spot,spot)) continue;
                    bag.pos=spot;
                    return true;
                }
            return false;
        }

        void TickActor(Actor a,float dt,float step)
        {
            a.art.color=Color.Lerp(Color.white,new Color(1,.55f,.4f),a.flash/.18f);
            if(!Status(a,ref dt)) return;
            a.age+=dt;
            a.timer-=dt;
            a.flash-=dt;
            var r=a.art;
            if(a.type==Enemy.Cannon)
            {
                PositionCannon(a);
                return;
            }
            if(a.type==Enemy.Gate)
            {
                if(stages.Guarded) r.color=new Color(.43f,.78f,1);
                else if(stages.Enraged) r.color=new Color(1,.56f,.4f);
            }

            Vector2 before=a.pos;
            // Champions enter in camera space after the road stops.
            if(a.type!=Enemy.Champion && a.type!=Enemy.Bolt && a.type!=Enemy.Bomb && a.type!=Enemy.Arrow) a.pos.x-=step;
            a.pos+=a.velocity*dt;
            Vector2 gap=Position-a.pos;
            if(WorldEnemies.IsLocal(a.type)) LocalMove(a,dt);
            else RouteMove(a,dt,gap);
            if(a==elite) TickElite(a);
            if(a.hazard!=Hazard.None && !MoveHazard(a,dt)) return;
            if(a.type==Enemy.Bolt || a.type==Enemy.Arrow)
            {
                var obstacle=FirstCover(before,a.pos,out float entry);
                if(obstacle!=null && a.type==Enemy.Bolt)
                {
                    a.pos=Vector2.Lerp(before,a.pos,entry);
                    float offset=MapOffset-step;
                    if(art.Cover(Run).Blocks(before.x+offset,before.y,a.pos.x+offset+step*entry,a.pos.y))
                        Hide(a);
                    else BoltImpact(a,obstacle);
                    return;
                }
                if(obstacle!=null || Covered(before,a.pos,step))
                {
                    Hide(a);
                    return;
                }
            }
            gap=Position-a.pos;
            switch(a.type)
            {
                case Enemy.Gold:
                    if(!PlaceGold(a)) { Hide(a); return; }
                    gap=Position-a.pos;
                    if(Run.Has(Gear.Magnet) && gap.magnitude<4.6f)
                    {
                        Vector2 next=Vector2.Lerp(a.pos,Position,dt*9);
                        if(!GoldBlocked(a.pos,next)) a.pos=next;
                    }
                    break;
                case Enemy.Torch:
                    a.pos.x-=1.45f*dt;
                    a.pos.y+=Mathf.Clamp(gap.y,-1,1)*dt*1.15f;
                    r.sprite=art.light[(int)(clock*11)%6];break;
                case Enemy.Bomber:
                    r.sprite=art.bomber[(int)(clock*8)%6];
                    if(a.timer<0 && gap.x<0 && gap.x>-14)
                    {
                        Vector2 v=gap.normalized*7.2f;
                        Spawn(Enemy.Bomb,a.pos.x,a.pos.y,v.x,v.y);
                        a.timer=2.2f;
                    }
                    break;
                case Enemy.Keg:
                    a.pos.x-=2.1f*dt;
                    r.sprite=art.rolling[(int)(clock*10)%6];break;
                case Enemy.Gate:
                case Enemy.Tower:r.sprite=art.tower[(int)(clock*7)%4];break;
                case Enemy.Repair:r.sprite=art.worker[(int)(clock*8)%6];break;
                case Enemy.Bomb:r.transform.Rotate(0,0,dt*490);break;
                case Enemy.Bolt:
                    PaintBolt(a);
                    r.transform.position=a.pos;
                    r.transform.right=a.velocity;
                    foreach(var target in actors)
                    {
                        if(target==a.previous || !target.live || target.coverSize.x>0 || !Target(target.type)) continue;
                        float radius=target.type==Enemy.Champion?1.2f:.63f;
                        if((target.pos-a.pos).sqrMagnitude>radius*radius) continue;
                        if(Covered(a.pos,target.pos) || FirstCover(a.pos,target.pos,out _)!=null) continue;
                        BoltImpact(a,target);
                        return;
                    }
                    break;
            }
            if(a.pos.x< -12 || a.pos.x>21 || Mathf.Abs(a.pos.y)>6){ Hide(a); return; }
            r.transform.position=a.pos;
            r.sortingOrder=a.type==Enemy.Bolt?55:15-(int)(a.pos.y*3);
            if(a.type==Enemy.Bolt || StationaryDefense(a)) return;
            if(a.type==Enemy.Arrow || a.type==Enemy.Bomb) CheckDodge(a,before,gap);
            bool wide=a.type==Enemy.Pine || a.type==Enemy.Rampart || a.type==Enemy.Champion || a.type==Enemy.Gate || a.type==Enemy.Fence || a.type==Enemy.Tower;
            if(Mathf.Abs(gap.x)>(wide?1.65f:1.32f) || Mathf.Abs(gap.y)>(wide?1.18f:.89f)) return;
            if(a.type==Enemy.Arrow && (Covered(a.pos,Position) || FirstCover(a.pos,Position,out _)!=null)) return;
            if(a.type==Enemy.Gold || a.type==Enemy.Repair)
            {
                if(a.type==Enemy.Gold) Run.Loot+=3;
                else Run.Heal(24);
                speaker.PlayOneShot(chime,.21f);
                Hide(a);
                return;
            }
            if(a.type==Enemy.Gate || a.type==Enemy.Champion)
            {
                if(a.type==Enemy.Champion && Run.Hurt(9+Threat)) shake=.16f;
                return;
            }
            int hit=a.type==Enemy.Arrow?5:a.type==Enemy.Tower?15:a.type==Enemy.Keg?12:9;
            if(MiniActive) hit+=Threat;
            if(Run.ContactHit(a.type,hit))
            {
                if(MiniActive) HazardHit(a);
                art.motor.AddForce(Vector2.left*7,ForceMode2D.Impulse);
                shake=.15f;
            }
            if(!Run.Moving) return;
            if(Run.Has(Gear.Guard) || !wide) Damage(a,12,false);
            else { Scraps(a.pos); Hide(a); }
        }

        void Damage(Actor a,int damage,bool scored=true)
        {
            if(!a.live || !Run.Moving) return;
            if(a.type==Enemy.Champion && shield) return;
            if(a.type==Enemy.Champion && vulnerable) damage++;
            if(a.type==Enemy.Champion || a.type==Enemy.Gate)
            {
                bool gate=a.type==Enemy.Gate;
                damage=stages.Hit(gate?GateHP:a.hp,gate?48:MiniMax,Mathf.Min(a.hp,damage));
                if(damage==0) return;
                if(gate) GateHP-=damage;
                if(stages.Guarded) ChangeStage();
            }
            a.hp-=damage;
            a.flash=.13f;
            if(a.hp>0){ Burst(a.pos,.9f);return; }
            if(scored && (WorldEnemies.Fighter(a.type) || a.type is Enemy.Champion or Enemy.Cannon or Enemy.Gate))
            {
                Run.Award(a==elite?500:a.type==Enemy.Champion?1000:a.type is Enemy.Cannon or Enemy.Gate?250:100,a==elite);
                if(a==elite) Notify($"+{SiegeRun.Bounty} GOLD");
                if(a.type==Enemy.Cannon) Notify("GUN DOWN");
            }
            Hide(a);
            if(a.type==Enemy.Cannon){ Scraps(a.pos); Burst(a.pos,1.6f); return; }
            if(a.type==Enemy.Arrow){ Burst(a.pos,.58f);return; }
            if(a.type==Enemy.Champion)
            {
                champion=null;
                Victories++;
                Run.Loot+=10;
                ClearField();
                Burst(a.pos,4);
            }
            Run.Kills++;
            if(a.type!=Enemy.Bomb && a.type!=Enemy.Arrow) Run.Loot+=Run.Path==Route.Citadel ? 2 : 1;
            if(WorldEnemies.Fighter(a.type) || a.type==Enemy.Champion) Foes++;
            if(a.type==Enemy.Rampart || a.type==Enemy.Pine || a.type==Enemy.Tower || a.type==Enemy.Gate || a.type==Enemy.Fence)
            {
                Breaks++;
                Scraps(a.pos);
            }
            if(a.type==Enemy.Keg) Explosion(a.pos,3.5f,6);
            else Burst(a.pos,a.type==Enemy.Gate?4:1.65f);
            if(a.type==Enemy.Gate)
            {
                art.Breach(a.pos.y);
                if(GateHP<=0) Run.End(true);
            }
        }

        void Explosion(Vector2 point,float range,int damage)
        {
            Burst(point,range);
            foreach(var a in actors)
                if(a.live && Target(a.type) && (a.pos-point).sqrMagnitude<range*range) Damage(a,damage);
        }
        void Burst(Vector2 point,float size)
        {
            var e=effects[blastIndex++%effects.Count];
            e.age=0;
            e.art.enabled=true;
            e.art.transform.position=point;
            RoadArt.Fit(e.art,art.blast[0],size,size);
            if(size>=3){ shake=.16f; speaker.PlayOneShot(blast,.53f); }
            else speaker.PlayOneShot(crunch,.16f);
        }
        void Scraps(Vector2 point)
        {
            for(int i=0;i<6;i++)
            {
                var d=debris[scrapIndex++%debris.Count];
                d.age=0;
                d.body.position=point;
                d.body.simulated=true;
                d.body.linearVelocity=Random.insideUnitCircle*5+Vector2.up*2;
                d.body.angularVelocity=Random.Range(-680,680);
                d.art.enabled=true;
            }
        }
        void Effects(float dt)
        {
            foreach(var e in effects)
            {
                if(!e.art.enabled) continue;
                int frame=(int)((e.age+=dt)*23);
                if(frame>=9)e.art.enabled=false;
                else e.art.sprite=art.blast[frame];
            }
            foreach(var d in debris)
            {
                if(!d.art.enabled) continue;
                d.age+=dt;
                d.art.color=new Color(1,1,1,Mathf.Clamp01(2-d.age*3));
                if(d.age>.68f){d.body.simulated=false;d.art.enabled=false;}
            }
        }
        void OnApplicationFocus(bool focus){ if(!focus && Run!=null) ResetInput(); }
        void OnDestroy(){victoryAds.Dispose();if(MenuOpen) Time.timeScale=previousScale;Destroy(crunch);Destroy(shot);Destroy(blast);Destroy(chime);}
    }
}
