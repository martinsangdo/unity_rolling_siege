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
        public int MiniMax => 18+Run.Upgrades*3;
        public int MiniHP => champion?.hp??0;
        public float MiniY => champion?.pos.y??0;
        public float MiniAge => champion?.age??0;
        public string MiniName => Run.Path==Route.Grove?"BRIAR WARDEN":Run.Path==Route.Mines?"BLASTMASTER":"IRON MARSHAL";
        public string MiniHint => Run.Path==Route.Grove?(Warning?"DODGE THE CHARGE":"Shoot the Warden"):
            Run.Path==Route.Mines?"Shoot the rocks • dodge bombs":shield?"SHIELD UP • DODGE THE VOLLEY":"SHIELD DOWN • FIRE";
        Sprite[] ChampionFrames => Run.Path==Route.Grove?art.warden:Run.Path==Route.Mines?art.demolition:art.marshal;

        void Challenge()
        {
            ClearField();
            cycle=0;
            shield=Run.Path==Route.Citadel;
            champion=Spawn(Enemy.Champion,5,0);
            champion.timer=0;
            speaker.PlayOneShot(blast,.42f);
        }

        void ChampionMove(Actor a,float dt)
        {
            cycle+=dt;
            var frames=ChampionFrames;
            a.art.sprite=frames[(int)(a.age*9)%frames.Length];
            switch(Run.Path)
            {
                case Route.Grove:
                    if(cycle<1.35f)
                    {
                        a.art.flipX=true;
                        if(!Warning)
                        {
                            dangerY=Position.y;
                            warning.transform.position=new Vector2(0,dangerY);
                            warning.color=new Color(.95f,.08f,.04f,.39f);
                            warning.enabled=true;
                        }
                        a.pos.y=Mathf.MoveTowards(a.pos.y,dangerY,dt*6);
                    }
                    else
                    {
                        warning.enabled=false;
                        bool retreat=cycle>=2.45f;
                        a.art.flipX=!retreat;
                        a.pos.x=Mathf.MoveTowards(a.pos.x,retreat?5:-7.4f,dt*12);
                        if(retreat && a.pos.x>=5) cycle=0;
                    }
                    break;
                case Route.Mines:
                    a.pos.y=2.25f*Mathf.Sin(a.age*1.5f);
                    if(cycle<1.4f) break;
                    cycle=0;
                    Vector2 v=(Position-a.pos).normalized*7;
                    Spawn(Enemy.Bomb,a.pos.x,a.pos.y,v.x,v.y);
                    Spawn(Enemy.Boulder,a.pos.x,a.pos.y,-5,a.pos.y>0?-3:3);
                    break;
                case Route.Citadel:
                    a.pos.y=2.2f*Mathf.Sin(a.age);
                    if(shield) a.art.color=new Color(.42f,.78f,1);
                    if(cycle>=1.55f && shield)
                    {
                        shield=false;
                        for(int i=-1;i<=1;i++) Spawn(Enemy.Arrow,a.pos.x,a.pos.y,-9,i*2.1f);
                    }
                    if(cycle>=3.9f){ cycle=0;shield=true; }
                    break;
            }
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
