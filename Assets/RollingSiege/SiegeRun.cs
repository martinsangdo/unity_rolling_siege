using System;

namespace RollingSiege
{
    public enum Phase { Camp, Road, Workshop, Fortress, Victory, Wrecked }
    public enum Route { Approach, Grove, Mines, Citadel }
    public enum Gear { Guard, Archer, Plates, Powder, Blades, Forge, Magnet, Volley }
    public enum Enemy { Torch, Bomber, Keg, Fence, Tower, Gold, Repair, Bolt, Bomb, Gate, Pine, Boulder, Rampart, Ranger, Miner, Knight, Sentry, Arrow, Champion,
        BriarBoar, AcornSlinger, DrillMole, GeodeCrab, IceRay, TuskYak, SunScarab, DuneScorpion,
        BogToad, SporeJelly, EmberHound, KilnWalker, JadeMantis, PrismMoth, BoneArbalist,
        LanternWisp, StormRook, GaleSkiff, LionLancer, CrownBattery, Cannon }

    public enum Machine { Royal, Iron, Forest, Goblin }
    public enum Commander { Knight, Archer, Monk, Goblin }
    public enum Ammo { Standard, Fire, Ice, Explosive }

    [Serializable]
    public class Garage
    {
        public int gold, armour, attack, wins;
        // Old garage saves have no checkpoint and start in the first chapter.
        public int clearedChapters;
        public Gear[] chapterParts, workshop;
        public int Stage=>chapterParts?.Length??0;
        public bool AtWorkshop=>workshop?.Length==3;
        public bool Complete=>clearedChapters>=Campaign.Levels.Length/SiegeRun.Legs;
        public int NextLevel=>Math.Min(Campaign.Levels.Length-1,clearedChapters*SiegeRun.Legs+Stage);

        public Machine machine;
        public Commander commander;
        public Ammo ammo;
        public int Selection(int row)=>row==0?(int)machine:row==1?(int)commander:(int)ammo;
        public void Select(int id)
        {
            if(id<0 || id>=12) return;
            if(id<4) machine=(Machine)id;
            else if(id<8) commander=(Commander)(id-4);
            else ammo=(Ammo)(id-8);
        }
        public int Hull=>85+armour*8+(machine==Machine.Iron?30:0);
        public float Interval=>SiegeRun.ShotInterval*(machine==Machine.Forest?.8f:1)*(commander==Commander.Archer?.85f:1);
        public int BlastDamage=>(machine==Machine.Goblin?1:0)+(commander==Commander.Goblin?1:0)+(ammo==Ammo.Explosive?2:0);
        public int Cost(bool hull) => 35 + 15*(hull ? armour : attack);
        public bool Buy(bool hull)
        {
            int cost=Cost(hull);
            if(gold<cost) return false;
            gold-=cost;
            if(hull) armour++; else attack++;
            return true;
        }
    }

    public sealed class SiegeRun
    {
        public const int Legs=5;
        public const float ShotInterval=.83f;
        public const float Cruise=3.8f;
        public const int ForkEnd=36, ForkStart=ForkEnd-RoadEvents.Warning;
        int forksPassed;
        public int ForkCount=>RoadEvents.ForkCount(LegLength);
        public int NextFork=>RoadEvents.ForkAt(forksPassed);
        public bool HasFork=>forksPassed<ForkCount;
        int Choice=>Upgrades+(AtFork?forksPassed:Math.Max(0,forksPassed-1));
        public Route Path {get; private set;}
        public Route North => (Route)(1+Choice%3);
        public Route South => (Route)(1+(Choice+1)%3);
        public int Level => Math.Min(Campaign.Levels.Length-1,firstLevel+Math.Min(Upgrades,Legs-1));
        int firstLevel;
        public int Chapter=>firstLevel/Legs+1;
        public bool IsReplay {get; private set;}
        int banked;
        public int VictoryBonus {get; private set;}
        public bool BonusClaimed {get; private set;}

        public bool ClaimVictoryBonus()
        {
            if(VictoryBonus<=0 || BonusClaimed) return false;
            BonusClaimed=true;
            Garage.gold+=VictoryBonus;
            return true;
        }

        public int Unbanked=>Loot-banked;
        internal void BankLoot()
        {
            Garage.gold+=Unbanked;
            banked=Loot;
        }
        public int LegStart {get; private set;}
        public int LegLength=>Campaign.Length(Level);
        public int BossDistance=>LegLength-14;
        public float LegDistance=>Distance-LegStart;
        public bool AtFork => State==Phase.Road && HasFork && LegDistance>=NextFork-RoadEvents.Warning;
        public int Turns {get; private set;}
        public readonly Garage Garage;
        public readonly bool[] gear=new bool[8];
        public readonly Gear[] choices=new Gear[3];
        public Phase State {get; private set;}
        public int Hp, MaxHp, Loot, Kills, Upgrades;
        public float Distance, Speed, Reload, Grace;
        public bool Moving => State==Phase.Road || State==Phase.Fortress;
        public bool Finished => State==Phase.Wrecked || State==Phase.Victory;
        public bool Has(Gear item)=>gear[(int)item];
        // Workshop progress already survives checkpoints. Scores belong to this attempt.
        internal int WeaponTier=>Upgrades+1;
        internal int Score {get;private set;}
        internal int Chain {get;private set;}
        internal int BestChain {get;private set;}
        internal int Multiplier=>Math.Min(5,1+Chain/3);
        internal float ChainTime {get;private set;}
        internal const int Bounty=8;
        internal void Award(int points,bool elite=false)
        {
            if(!Moving) return;
            Chain++;
            BestChain=Math.Max(Chain,BestChain);
            ChainTime=3.5f;
            Score+=points*Multiplier;
            if(elite) Loot+=Bounty;
        }
        void BreakChain(){ Chain=0; ChainTime=0; }

        public int Power => 2+Garage.attack;
        readonly Random random;
        readonly Gear[] available=new Gear[8];

        public SiegeRun(Garage garage,int seed)
        {
            Garage=garage;
            random=new Random(seed);
            MaxHp=Hp=garage.Hull;
        }

        public void Start()
        {
            if(State!=Phase.Camp || Garage.Complete) return;
            firstLevel=Garage.clearedChapters*Legs;
            if(Garage.chapterParts!=null)
                foreach(var part in Garage.chapterParts) gear[(int)part]=true;
            StartStage(Garage.Stage,Route.Approach);
            if(Garage.AtWorkshop)
            {
                Distance=LegStart+LegLength;
                Array.Copy(Garage.workshop,choices,choices.Length);
                State=Phase.Workshop;
            }
        }

        internal void Replay(int level,Route route)
        {
            if(State!=Phase.Camp) return;
            IsReplay=true;
            int stage=level<0?Legs:level%Legs;
            firstLevel=level<0?0:level-stage;
            StartStage(stage,route);
        }

        void StartStage(int stage,Route route)
        {
            MaxHp=Hp=Garage.Hull+(Has(Gear.Plates)?35:0);
            State=Phase.Road;
            Upgrades=stage;
            Path=route;
            forksPassed=route==Route.Approach?0:1;
            LegStart=0;
            for(int i=0;i<stage;i++) LegStart+=Campaign.Length(firstLevel+i);
            Distance=LegStart+(route==Route.Approach?0:ForkEnd);
            if(stage==Legs) State=Phase.Fortress;
        }

        public void Tick(float dt,float lateral=0,bool blocked=false)
            =>Tick(dt,lateral,blocked,float.PositiveInfinity);

        internal void Tick(float dt,float lateral,bool blocked,float travelLimit)
        {
            if(!Moving) return;
            if(ChainTime>0 && (ChainTime-=dt)<=0) BreakChain();
            Grace=Math.Max(0,Grace-dt);
            Reload=Math.Max(0,Reload-dt);
            Speed=Math.Min(Cruise,Speed+dt*6);
            if(State!=Phase.Road || blocked) return;
            Distance+=Math.Min(Speed*dt,travelLimit);
            while(HasFork && LegDistance>=NextFork)
            {
                Path=lateral>=0 ? North : South;
                forksPassed++;
                Turns++;
                if(Path==Route.Grove) Heal(15);
            }
            if(LegDistance<LegLength) return;
            Distance=LegStart+LegLength;
            BreakChain();
            State=Phase.Workshop;
            int n=0;
            for(int i=0;i<gear.Length;i++) if(!gear[i]) available[n++]=(Gear)i;
            for(int i=0;i<3;i++)
            {
                int j=random.Next(n);
                choices[i]=available[j];
                available[j]=available[--n];
            }
            if(!IsReplay)
            {
                BankLoot();
                Garage.workshop=(Gear[])choices.Clone();
            }
        }

        public void ChangeLoadout(int id)
        {
            float fraction=Reload/Garage.Interval;
            Garage.Select(id);
            Reload=fraction*Garage.Interval;
            int hull=Garage.Hull+(Has(Gear.Plates)?35:0);
            if(MaxHp!=hull)
            {
                Hp=Math.Max(1,(int)Math.Round((double)Hp*hull/MaxHp));
                MaxHp=hull;
            }
        }

        public void Choose(int index)
        {
            if(State!=Phase.Workshop || index<0 || index>2) return;
            Gear item=choices[index];
            gear[(int)item]=true;
            if(!IsReplay)
            {
                Array.Resize(ref Garage.chapterParts,Upgrades+1);
                Garage.chapterParts[Upgrades]=item;
                Garage.workshop=null;
            }
            LegStart+=LegLength;
            Upgrades++;
            forksPassed=0;
            Path=Route.Approach;
            if(item==Gear.Plates){ MaxHp+=35; Hp+=35; }
            Heal(22);
            Grace=1;
            State=Upgrades==Legs?Phase.Fortress:Phase.Road;
        }

        public void Heal(int amount) => Hp=Math.Min(MaxHp,Hp+amount);
        internal bool ContactHit(Enemy enemy,int damage)
        {
            bool barrier=enemy is Enemy.Tower or Enemy.Fence or Enemy.Pine or Enemy.Rampart;
            bool fighter=WorldEnemies.Fighter(enemy);
            int block=barrier && Has(Gear.Guard)?8:fighter && Has(Gear.Blades)?4:0;
            return Hurt(damage,block);
        }

        public bool Hurt(int damage)=>Hurt(damage,0);

        bool Hurt(int damage,int block)
        {
            if(!Moving || Grace>0 || damage<=0) return false;
            block+=(Has(Gear.Plates)?3:0)+(Garage.commander==Commander.Knight?2:0);
            // Stacking equipment cannot absorb more than half of any one hit.
            Hp=Math.Max(0,Hp-(damage-Math.Min(block,damage/2)));
            BreakChain();
            Grace=.72f;
            if(Hp==0) End(false);
            return true;
        }

        public void End(bool victory)
        {
            if(!Moving) return;
            State=victory?Phase.Victory:Phase.Wrecked;
            if(victory)
            {
                Loot+=60;
                Garage.wins++;
                if(!IsReplay && Upgrades==Legs)
                {
                    if(Chapter>1) VictoryBonus=Loot/2;
                    Garage.clearedChapters++;
                    Garage.chapterParts=null;
                    Garage.workshop=null;
                }
            }
            BankLoot();
        }
    }
}
