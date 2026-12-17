using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadBattle
    {
        SpriteRenderer ambushBand,ambushArrow;
        float ambushTime,ambushLane;

        Actor Deploy(Enemy type,float x,float lane,float delay,bool ambusher=false)
        {
            var a=Spawn(type,x,lane);
            if(a==null) return null;
            // Only road squads receive orders. Boss summons keep their scripted attacks.
            a.squad=type==Enemy.Ranger || type==Enemy.Sentry || type==Enemy.Knight || type==Enemy.Miner;
            a.ambusher=ambusher;
            if(a.squad || WorldEnemies.IsLocal(type)) a.timer=delay;
            return a;
        }

        void BeginAmbush()
        {
            ambushLane=Position.y<0?-SquadPlan.Lane:SquadPlan.Lane;
            ambushTime=Mathf.Lerp(1.8f,1.35f,Difficulty);
            ambushBand.transform.localPosition=new Vector2(6.9f,ambushLane);
            ambushBand.enabled=ambushArrow.enabled=true;
            speaker.PlayOneShot(chime,.25f);
        }

        void CancelAmbush()
        {
            ambushTime=0;
            ambushBand.enabled=ambushArrow.enabled=false;
        }

        void UpdateAmbush(float dt)
        {
            if(ambushTime<=0) return;
            if(Run.State!=Phase.Road || Run.AtFork || MiniActive || terrain.Active || terrain.Visible)
            {
                CancelAmbush();
                return;
            }
            float pulse=Mathf.Repeat(clock*2,1);
            ambushBand.color=new Color(1,.29f,.04f,.5f-.25f*pulse);
            ambushArrow.transform.localPosition=new Vector2(8.6f-pulse*3.4f,ambushLane);
            ambushTime-=dt;
            if(ambushTime>0) return;

            CancelAmbush();
            // Both attackers enter the advertised lane, leaving the opposite side free.
            float nextX=7;
            void Attack(Enemy type,float delay)
            {
                // Cover varies with the scrolling road. Search the marked side, never the escape lane.
                for(float x=nextX;x<=13;x+=.5f)
                for(int inset=0;inset<=2;inset++)
                {
                    float y=ambushLane-Mathf.Sign(ambushLane)*inset*.3f;
                    var point=new Vector2(x,y);
                    if(!ClearShot(point,point+Vector2.left*.5f)) continue;
                    Deploy(type,x,y,delay,true);
                    nextX=x+2.2f;
                    return;
                }
            }
            switch(Run.Path)
            {
                case Route.Grove:
                    Attack(Enemy.Ranger,.95f);
                    Attack(Enemy.Ranger,1.65f);
                    Attack(Enemy.Ranger,2.25f);
                    break;
                case Route.Mines:
                    Attack(Enemy.Keg,0);
                    Attack(Enemy.Miner,1);
                    Attack(Enemy.Miner,1.7f);
                    break;
                case Route.Citadel:
                    Attack(Enemy.Knight,.85f);
                    Attack(Enemy.Sentry,1.35f);
                    Attack(Enemy.Knight,2);
                    break;
            }
        }

        void Telegraph(Actor a,Vector2 end,bool charge)
        {
            if(!a.tell) a.tell=art.Draw("Enemy aim",art.blank,0,0,1,1,-16);
            var delta=end-a.pos;
            a.tell.enabled=true;
            a.tell.transform.position=(end+a.pos)*.5f;
            a.tell.transform.right=delta;
            RoadArt.Fit(a.tell,art.blank,delta.magnitude,charge?.4f:.06f);
            a.tell.color=charge?new Color(1,.32f,.08f,.48f):new Color(1,.78f,.19f,.88f);
        }

        bool ClearShot(Vector2 from,Vector2 to)=>
            !Covered(from,to) && FirstCover(from,to,out _)==null;

        void Sidestep(Actor a,float y,float speed,float dt)
        {
            var next=new Vector2(a.pos.x,Mathf.MoveTowards(a.pos.y,y,speed*dt));
            if(!Covered(a.pos,next) && FirstCover(a.pos,next,out _)==null) a.pos=next;
        }

        void SquadMove(Actor a,float dt)
        {
            bool ranged=a.type==Enemy.Ranger || a.type==Enemy.Sentry;
            bool knight=a.type==Enemy.Knight;
            float predicted=SquadPlan.Predict(Position.y,art.motor.linearVelocity.y,Run.Level);
            float target=SquadPlan.Track(a.lane,predicted);
            float range=a.pos.x-Position.x;
            float windup=.68f-.18f*Difficulty;
            if(a.tell) a.tell.enabled=false;

            if(ranged)
            {
                var frames=a.type==Enemy.Ranger?art.rangers:art.sentries;
                a.art.sprite=frames[a.committed?Mathf.Clamp(6-(int)(a.timer*8),0,7):0];
                if(range<2.4f || range>14 || Run.AtFork)
                {
                    a.committed=false;
                    a.timer=Mathf.Max(a.timer,windup);
                    return;
                }
                if(!a.committed)
                {
                    if(a.timer>windup) return;
                    var aim=new Vector2(Position.x,a.type==Enemy.Ranger && !a.ambusher?predicted:target);
                    if(!ClearShot(a.pos,aim))
                    {
                        // Peek around cover without crossing into the formation's open lane.
                        float offset=aim.y>a.lane?.58f:-.58f;
                        var peek=new Vector2(a.pos.x,a.lane+offset);
                        if(!ClearShot(peek,aim)) peek.y=a.lane-offset;
                        Sidestep(a,peek.y,2.2f,dt);
                        return;
                    }
                    a.aim=aim;
                    a.timer=windup;
                    a.committed=true;
                }
                // Once the line appears, moving the cart can no longer redirect the shot.
                if(!ClearShot(a.pos,a.aim))
                {
                    a.committed=false;
                    a.timer=windup+.2f;
                }
                else if(a.timer>0) Telegraph(a,a.aim,false);
                else
                {
                    var v=(a.aim-a.pos).normalized*(a.type==Enemy.Ranger?8:10);
                    Spawn(Enemy.Arrow,a.pos.x,a.pos.y,v.x,v.y);
                    a.committed=false;
                    a.timer=2.6f-.35f*Difficulty;
                }
                return;
            }

            var walk=knight?art.guards:art.miners;
            a.art.sprite=walk[(int)(a.age*11)%walk.Length];
            if(!a.committed)
            {
                Sidestep(a,target,knight?1.6f:2.2f,dt);
                if(a.timer<=windup || range<5)
                {
                    a.committed=true;
                    a.timer=windup;
                }
            }
            if(!knight) a.pos.x-=dt*1.7f;
            else if(a.timer<=0) a.pos.x-=dt*3.6f;
            else if(a.committed && range>0)
                Telegraph(a,new Vector2(Position.x,a.pos.y),true);
        }
    }
}
