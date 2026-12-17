using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadBattle
    {
        // One attack per pass. The timer counts down to release, then measures
        // the attack in negative seconds. Freeze slows both animation and release.
        void LocalMove(Actor a,float dt)
        {
            bool rush=WorldEnemies.Rush(a.type);
            float range=a.pos.x-Position.x;
            bool releasing=a.committed && a.timer<=0 && a.timer>-.18f;
            a.art.sprite=art.LocalFrame(a.type,releasing?5:(int)(a.age*9)%4);
            if(a.tell) a.tell.enabled=false;
            if(Run.AtFork || range<0 || a.attackStep<0)
            {
                a.attackStep=-1;
                return;
            }
            if(!a.committed)
            {
                if(a.type is Enemy.IceRay or Enemy.PrismMoth or Enemy.StormRook or Enemy.GaleSkiff)
                    Sidestep(a,a.lane+.48f*Mathf.Sin(a.age*4),2,dt);
                // The cart may be far forward. Never fire point blank or from off screen.
                if(a.pos.x>9 || a.timer>.8f || range<5) return;
                bool laneShot=a.type is Enemy.LanternWisp or Enemy.GaleSkiff or Enemy.KilnWalker;
                float targetY=rush || laneShot?a.pos.y:Position.y;
                if(a.type==Enemy.BoneArbalist)
                    targetY=SquadPlan.Predict(targetY,art.motor.linearVelocity.y,Run.Level);
                a.aim=new Vector2(Position.x,targetY);
                if(!ClearShot(a.pos,a.aim)) return;
                a.committed=true;
                a.timer=.8f;
            }
            if(a.timer>0)
            {
                a.art.sprite=art.LocalFrame(a.type,4);
                Telegraph(a,a.aim,rush);
                return;
            }

            float t=-a.timer;
            if(rush)
            {
                RushMove(a,t,dt);
                return;
            }
            if(range<2 || !ClearShot(a.pos,a.aim)){ a.attackStep=-1;return; }
            if(a.attackStep==0)
            {
                a.attackStep=1;
                FireLocal(a);
                if(a.type!=Enemy.AcornSlinger && a.type!=Enemy.CrownBattery) a.attackStep=-1;
            }
            else if(a.type==Enemy.AcornSlinger && t>=.32f)
            {
                Cast(Enemy.Arrow,a.pos,(a.aim-a.pos).normalized*8);
                a.attackStep=-1;
            }
            else if(a.type==Enemy.CrownBattery && t>=.42f)
            {
                Cast(Enemy.Arrow,a.pos,(a.aim-a.pos).normalized*11);
                a.attackStep=-1;
            }
        }

        void RushMove(Actor a,float t,float dt)
        {
            // Short lunges, a heavy sustained push, and a two-beat charge.
            float speed=a.type switch
            {
                Enemy.BriarBoar=>t<1.1f?5:0,
                Enemy.DrillMole=>Mathf.Min(8,t*9),
                Enemy.TuskYak=>3.3f,
                Enemy.EmberHound=>t<.42f || t>.77f?7:0,
                Enemy.JadeMantis=>t<.5f?10:0,
                Enemy.LionLancer=>6,
                _=>throw new System.ArgumentOutOfRangeException(nameof(a.type))
            };
            if(a.attackStep==0)
            {
                a.attackStep=1;
                if(a.type==Enemy.LionLancer) Cast(Enemy.Arrow,a.pos,Vector2.left*11);
            }
            if(a.type==Enemy.JadeMantis && t>=.5f && a.attackStep==1)
            {
                if(a.pos.x-Position.x>2) Cast(Enemy.Arrow,a.pos,Vector2.left*8);
                a.attackStep=-1;
            }
            var next=a.pos+Vector2.left*(speed*dt);
            if(ClearShot(a.pos,next)) a.pos=next;
        }

        void FireLocal(Actor a)
        {
            var aim=(a.aim-a.pos).normalized;
            void Shot(float speed,float spread=0,Hazard effect=Hazard.None,float delay=0)
                =>Cast(Enemy.Arrow,a.pos,aim*speed+Vector2.up*spread,effect,delay);
            switch(a.type)
            {
                case Enemy.AcornSlinger: Shot(7);break;
                case Enemy.GeodeCrab: Shot(6,0,Hazard.Split,.65f);break;
                case Enemy.IceRay: Shot(8,-1);Shot(8,1);break;
                case Enemy.SunScarab: Shot(7,0,Hazard.Return);break;
                case Enemy.DuneScorpion: Shot(3,0,Hazard.Snare);break;
                case Enemy.BogToad: Shot(5,0,Hazard.Mine,.95f);break;
                case Enemy.SporeJelly: Shot(5,0,Hazard.Seeker);break;
                case Enemy.KilnWalker: Shot(3,0,Hazard.Accelerate);break;
                case Enemy.PrismMoth: Shot(6,-1.8f);Shot(7);Shot(6,1.8f);break;
                case Enemy.BoneArbalist: Shot(12);break;
                case Enemy.LanternWisp: Shot(6,0,Hazard.Wave);break;
                case Enemy.StormRook: Shot(7,0,Hazard.Fork,.48f);break;
                case Enemy.GaleSkiff: Shot(5,0,Hazard.Wave);Shot(5,0,Hazard.Wave,Mathf.PI);break;
                case Enemy.CrownBattery: Shot(7,-1.6f);Shot(7,1.6f);break;
            }
        }
    }
}
