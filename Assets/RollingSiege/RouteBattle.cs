using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadBattle
    {
        Actor champion;
        internal readonly BossPhases stages=new();
        bool special;
        int signatureRound;
        public int BossStage=>stages.Index;
        public bool PhaseGuard=>stages.Guarded;
        internal string FortressHint=>stages.Index switch
        {
            1=>"Move sideways out of the column",
            2=>"Dodge the crossing cannonballs",
            3=>"Leave the lane • watch the return shots",
            _=>warning.enabled?"BARRAGE  •  DODGE THE RED STRIP":"Aim at the towers and fire"
        };
        float cycle;
        bool shield;
        public int Victories {get; private set;}
        public bool MiniActive => champion!=null;
        float Difficulty => Run.Level/49f;
        int Threat => Mathf.RoundToInt(5*Difficulty);
        public int MiniMax => 22+Mathf.RoundToInt(40*Difficulty);
#if UNITY_EDITOR
        public int BossRound => round;
        public bool ColumnWarning => column.enabled;
        public void TestFortress()=>Replay(-1,Route.Approach);
        public void TestEncounter(int index)
        {
            Camp();
            OpenMenu();
            Replay(index,(Route)(index%3+1));
            Run.Distance=Run.LegStart+Run.BossDistance;
        }
        public SpriteRenderer ChampionRenderer => champion?.art;
#endif
        public int MiniHP => champion?.hp??0;
        public float MiniY => champion?.pos.y??0;
        public float MiniAge => champion?.age??0;
        public string MiniName => Campaign.Levels[Run.Level].boss;
        string abilityHint;
        float chilled,blockCooldown;
        int round,blocked;
        Vector2 mark;
        bool vulnerable,retreating;
        float Windup => 1.15f-.28f*Difficulty;
        float StrikeDuration => Windup+.6f;
        public string MiniHint => chilled>0?"FROZEN • STEERING SLOWED":
            vulnerable?"EXPOSED • FIRE NOW":abilityHint;

        void Challenge()
        {
            ClearField();
            art.LoadBoss(Run.Level);
            lastChallenge=Run.Upgrades;
            cycle=blockCooldown=0;
            stages.Reset();
            special=false;
            round=blocked=signatureRound=0;
            shield=vulnerable=retreating=false;
            mark=Position;
            champion=Spawn(Enemy.Champion,5,0);
            MountCannons();
            speaker.PlayOneShot(blast,.42f);
        }

        void ChangeStage()
        {
            mark=Position;
            warning.enabled=column.enabled=false;
            shield=vulnerable=retreating=false;
            cycle=blockCooldown=0;
            blocked=0;
            if(MiniActive)
            {
                special=true;
                abilityHint=SpecialHint;
            }
            else attack=1.1f;
            speaker.PlayOneShot(stages.Enraged?blast:chime,.42f);
        }

        void ChampionMove(Actor a,float dt)
        {
            float previous=cycle;
            cycle+=dt*stages.Pace;
            blockCooldown-=dt;
            // Keep the full scripted timeline for late strikes, even at enrage speed.
            float period=special?Windup+1.95f:4.35f-.92f*Difficulty;
            if(cycle>=period)
            {
                cycle-=period;
                previous=0;
                round++;
                if(!special) signatureRound++;
                special=stages.Index>0 && !special;
                blocked=0;
                mark=Position;
            }
            shield=vulnerable=retreating=false;
            warning.enabled=column.enabled=false;
            a.art.flipX=true;
            a.pos.x=5;
            a.pos.y=1.65f*Mathf.Sin(a.age*(.85f+Difficulty*.55f));
            if(special) Special(a,previous-Windup,cycle-Windup);
            else Pattern(a,previous-Windup,cycle-Windup);
            a.art.sprite=art.boss.Frame(a.age,cycle,retreating,StrikeDuration,round,Windup);
            if(stages.Enraged) a.art.color=Color.Lerp(new Color(1,.4f,.26f),Color.white,Mathf.PingPong(a.age*3,1));
            if(shield || stages.Guarded) a.art.color=new Color(.43f,.78f,1);
            if(vulnerable) a.art.color=new Color(1,.8f,.27f);
            art.contact.enabled=true;
            art.contact.transform.position=a.pos+Vector2.down*1.16f;
        }

        void RouteMove(Actor a,float dt,Vector2 gap)
        {
            if(a.squad){ SquadMove(a,dt); return; }
            var r=a.art;
            switch(a.type)
            {
                case Enemy.Ranger:
                case Enemy.Sentry:
                    var frames=a.type==Enemy.Ranger?art.rangers:art.sentries;
                    r.sprite=frames[Mathf.Clamp(6-(int)(a.timer*6),0,7)];
                    if(a.timer<=0 && gap.x<0 && gap.x>-15)
                    {
                        var v=a.type==Enemy.Ranger?gap.normalized*8:Vector2.left*10;
                        Spawn(Enemy.Arrow,a.pos.x,a.pos.y,v.x,v.y);
                        a.timer=2.5f;
                    }
                    break;
                case Enemy.Arrow:
                    r.color=new Color(1,.38f,.17f);
                    r.transform.right=a.velocity;
                    break;
                case Enemy.Miner:
                    r.sprite=art.miners[(int)(a.age*10)%6];
                    a.pos.x-=dt*1.7f;
                    a.pos.y+=dt*2.1f*Mathf.Cos(a.age*4);
                    break;
                case Enemy.Knight:
                    r.sprite=art.guards[(int)(a.age*12)%6];
                    if(a.timer<=0) a.pos.x-=dt*3.6f;
                    break;
                case Enemy.Boulder:
                    r.transform.Rotate(0,0,dt*210);
                    if(Mathf.Abs(a.pos.y)>2.75f && a.pos.y*a.velocity.y>0) a.velocity.y*=-1;
                    break;
                case Enemy.Champion:ChampionMove(a,dt);break;
            }
        }
    }
}
