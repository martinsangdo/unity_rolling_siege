using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadBattle
    {
        enum Hazard
        {
            None,Seeker,Return,Split,Wave,Ice,Drain,Snare,Accelerate,Orbit,Mine,Hook,Jam,Seed,Shard,Fork
        }

        float ShotSpeed => (6.4f+2.7f*Difficulty)*(stages.Enraged?1.15f:1);

        Actor Cast(Enemy kind,Vector2 source,Vector2 velocity,Hazard effect=Hazard.None,float delay=0)
        {
            var a=Spawn(kind,source.x,source.y,velocity.x,velocity.y);
            if(a==null) return null;
            a.hazard=effect;
            a.delay=delay;
            a.origin=source;
            return a;
        }

        void Spray(Vector2 from,int count,float spread,Enemy kind=Enemy.Arrow,Hazard effect=Hazard.None)
        {
            for(int k=0;k<count;k++)
                Cast(kind,from,new Vector2(-ShotSpeed,(k-(count-1)*.5f)*spread),effect);
        }

        void HazardHit(Actor a)
        {
            switch(a.hazard)
            {
                case Hazard.Ice: chilled=1.45f; break;
                case Hazard.Drain: champion.hp=Mathf.Min(MiniMax,champion.hp+2); break;
                case Hazard.Hook: art.motor.AddForce(Vector2.right*16,ForceMode2D.Impulse); break;
                case Hazard.Jam: Run.Reload=Mathf.Max(.85f,Run.Reload); break;
            }
        }

        // Projectile state lives on pooled actors. Every transformation consumes its parent.
        bool MoveHazard(Actor a,float dt)
        {
            float age=a.age;
            if(age>5.5f){ Hide(a);return false; }
            switch(a.hazard)
            {
                case Hazard.Ice: a.art.color=Color.cyan; break;
                case Hazard.Drain: a.art.color=new Color(1,.16f,.5f); break;
                case Hazard.Jam: a.art.color=new Color(.92f,.45f,1); break;
                case Hazard.Hook: a.art.color=Color.yellow; break;
                case Hazard.Seeker:
                    a.art.color=new Color(1,.54f,.15f);
                    if(age<.96f)
                        a.velocity=Vector2.MoveTowards(a.velocity,(Position-a.pos).normalized*ShotSpeed,dt*6);
                    break;
                case Hazard.Return:
                    if(age>1.27f) a.velocity=(a.origin-a.pos).normalized*ShotSpeed;
                    if(age>1.35f && Vector2.Distance(a.pos,a.origin)<.45f){ Hide(a);return false; }
                    break;
                case Hazard.Wave:
                    a.pos.y=a.origin.y+Mathf.Sin(age*5.2f+a.delay)*1.18f;
                    break;
                case Hazard.Accelerate:
                    a.velocity=Vector2.MoveTowards(a.velocity,Vector2.left*12,dt*7);
                    break;
                case Hazard.Orbit:
                    if(age<1.35f)
                    {
                        float angle=age*4+a.delay;
                        a.pos=champion.pos+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*1.55f;
                    }
                    else
                    {
                        a.velocity=(Position-a.pos).normalized*ShotSpeed;
                        a.hazard=Hazard.None;
                    }
                    break;
                case Hazard.Fork:
                    a.art.color=Color.cyan;
                    if(age<a.delay) break;
                    var fork=a.pos;
                    Hide(a);
                    for(int side=-1;side<=1;side+=2)
                        Cast(Enemy.Arrow,fork,new Vector2(-8,side*2.8f));
                    return false;
                case Hazard.Split:
                case Hazard.Mine:
                case Hazard.Seed:
                case Hazard.Shard:
                    a.art.color=Color.Lerp(Color.white,Color.red,Mathf.PingPong(age*5,1));
                    if(age<a.delay) break;
                    var point=a.pos;
                    var mode=a.hazard;
                    Hide(a);
                    Burst(point,1.2f);
                    if(mode==Hazard.Seed) Spawn(Enemy.Torch,point.x,point.y);
                    else if(mode==Hazard.Mine)
                    {
                        for(int i=-1;i<=1;i+=2)
                            Cast(Enemy.Arrow,point,new Vector2(0,6*i));
                    }
                    else Spray(point,3,2.7f,Enemy.Arrow,mode==Hazard.Shard?Hazard.Ice:Hazard.None);
                    return false;
                case Hazard.Snare:
                    if(age>.85f){ a.velocity=(Position-a.pos).normalized*ShotSpeed;a.hazard=Hazard.Hook; }
                    break;
            }
            return true;
        }

        void OnBlock(Actor boss)
        {
            blocked++;
            if(blockCooldown>0) return;
            blockCooldown=.35f;
            switch(Campaign.Levels[Run.Level].atlas)
            {
                case "Spelleater": Cast(Enemy.Arrow,boss.pos,Vector2.left*ShotSpeed); break;
                case "Paragon": Spray(boss.pos,2,2.2f); break;
                case "Soulstealer": Cast(Enemy.Bomb,boss.pos,Vector2.left*ShotSpeed,Hazard.Drain); break;
            }
        }
    }
}
