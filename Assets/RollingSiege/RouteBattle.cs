using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadBattle
    {
        Actor champion;
        float cycle;
        bool shield;
        public int Victories {get; private set;}
        public bool MiniActive => champion!=null;
        float Difficulty => Run.Level/49f;
        int Threat => Mathf.RoundToInt(5*Difficulty);
        public int MiniMax => 18+Mathf.RoundToInt(36*Difficulty);
#if UNITY_EDITOR
        public int BossRound => round;
        public bool ColumnWarning => column.enabled;
        public void TestEncounter(int index)
        {
            Camp();
            OpenMenu();
            Replay(index,(Route)(index%3+1));
            Run.Distance=Run.Upgrades*SiegeRun.Leg+146;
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
        float Windup => 1.32f-.45f*Difficulty;
        float StrikeDuration => Windup+.6f;
        public string MiniHint => chilled>0?"FROZEN • STEERING SLOWED":
            vulnerable?"EXPOSED • FIRE NOW":abilityHint;

        void Challenge()
        {
            ClearField();
            art.LoadBoss(Run.Level);
            lastChallenge=Run.Upgrades;
            cycle=blockCooldown=0;
            round=blocked=0;
            shield=vulnerable=retreating=false;
            mark=Position;
            champion=Spawn(Enemy.Champion,5,0);
            speaker.PlayOneShot(blast,.42f);
        }

        void ChampionMove(Actor a,float dt)
        {
            float previous=cycle;
            cycle+=dt;
            blockCooldown-=dt;
            float period=4.35f-.92f*Difficulty;
            if(cycle>=period)
            {
                cycle-=period;
                previous=0;
                round++;
                blocked=0;
                mark=Position;
            }
            shield=vulnerable=retreating=false;
            warning.enabled=column.enabled=false;
            a.art.flipX=true;
            a.pos.x=5;
            a.pos.y=1.65f*Mathf.Sin(a.age*(.85f+Difficulty*.55f));
            Pattern(a,previous-Windup,cycle-Windup);
            a.art.sprite=art.boss.Frame(a.age,cycle,retreating,StrikeDuration,round,Windup);
            if(shield) a.art.color=new Color(.43f,.78f,1);
            if(vulnerable) a.art.color=new Color(1,.8f,.27f);
            art.contact.enabled=true;
            art.contact.transform.position=a.pos+Vector2.down*1.16f;
        }

        void RouteMove(Actor a,float dt,Vector2 gap)
        {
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
