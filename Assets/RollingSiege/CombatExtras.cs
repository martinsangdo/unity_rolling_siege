using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadBattle
    {
        const float ChargeSeconds=.8f;
        int chargeFinger=-2;
        float chargeStart;
        internal float Charge
        {
            get
            {
                if(MenuOpen || !Run.Moving) return 0;
                if(chargeFinger==-2 && (finger==-2 || dragged)) return 0;
                float start=chargeFinger!=-2?chargeStart:holdTime;
                return Mathf.Clamp01((Time.unscaledTime-start)/ChargeSeconds);
            }
        }

        Actor elite;
        int eliteLevel;
        SpriteRenderer crown;
        readonly SpriteRenderer[] braces=new SpriteRenderer[2];
        readonly Actor[] cannons=new Actor[2];
        float noticeTime;
        string notice;
        internal int Guns=>(cannons[0]!=null?1:0)+(cannons[1]!=null?1:0);
        internal string CombatNotice=>noticeTime>0?notice:
            elite!=null && elite.pos.x<10?$"ELITE  {elite.hp} HP":
            MiniActive?$"GUNS  {Guns}/2":"";

        void Notify(string text)
        {
            notice=text;
            noticeTime=1.25f;
        }

        void SetupCombat()
        {
            crown=art.Draw("Elite crown",art.crown,0,0,.9f,.6f,57);
            crown.enabled=false;
            for(int i=0;i<2;i++)
            {
                braces[i]=art.Draw("Gun mount",art.brace,0,0,2,.27f,3);
                braces[i].enabled=false;
            }
        }

        void ResetAttachments()
        {
            noticeTime=0;
            elite=null;
            crown.enabled=false;
            cannons[0]=cannons[1]=null;
            braces[0].enabled=braces[1].enabled=false;
        }

        void ForgetAttachment(Actor a)
        {
            if(a==elite){ elite=null; crown.enabled=false; }
            for(int i=0;i<2;i++)
                if(a==cannons[i]){ cannons[i]=null; braces[i].enabled=false; }
        }

        bool EliteWindow()=>Run.Path!=Route.Approach && eliteLevel!=Run.Level &&
            Run.LegDistance>=SiegeRun.ForkEnd+54 && Run.LegDistance<Run.BossDistance-46 &&
            !Run.AtFork && !terrain.Visible && !terrain.Active;

        void Promote(Actor a)
        {
            eliteLevel=Run.Level;
            elite=a;
            a.hp=a.hp*2+2;
            a.art.transform.localScale*=1.24f;
            crown.enabled=true;
            crown.transform.position=a.pos+Vector2.up;
        }

        void TickElite(Actor a)
        {
            crown.transform.position=a.pos+Vector2.up*(1.05f+.07f*Mathf.Sin(clock*6));
            crown.color=a.committed && a.timer>0?Color.red:Color.white;
            // The first strike also sends a slow bolt along the marked lane.
            if(a.committed && a.timer<=0 && !a.eliteFired && !Run.AtFork)
            {
                a.eliteFired=true;
                if(a.pos.x-Position.x>2 && ClearShot(a.pos,a.aim))
                    Cast(Enemy.Arrow,a.pos,(a.aim-a.pos).normalized*4.5f);
            }
        }

        void MountCannons()
        {
            for(int i=0;i<2;i++)
            {
                var gun=Spawn(Enemy.Cannon,0,0);
                cannons[i]=gun;
                gun.lane=i==0?-1:1;
                PositionCannon(gun);
            }
        }

        void PositionCannon(Actor a)
        {
            a.pos=new Vector2(champion.pos.x-1.35f,Mathf.Clamp(champion.pos.y,-1.62f,1.62f)+a.lane*1.32f);
            a.art.transform.position=a.pos;
            a.art.sortingOrder=28;
            var brace=braces[a.lane<0?0:1];
            var axis=champion.pos-a.pos;
            brace.enabled=true;
            brace.transform.position=(a.pos+champion.pos)*.5f;
            brace.transform.right=axis;
            RoadArt.Fit(brace,art.brace,axis.magnitude,.28f);
            if(a.hp<=2 && a.flash<=0) a.art.color=new Color(1,.55f,.42f);
        }

        void FireCannons()
        {
            foreach(var gun in cannons)
            {
                if(gun==null) continue;
                PositionCannon(gun);
                var v=(mark-gun.pos).normalized*ShotSpeed;
                Cast(Enemy.Arrow,gun.pos,v+Vector2.up*gun.lane*(stages.Enraged?2:1.25f));
            }
        }

        void CheckDodge(Actor a,Vector2 before,Vector2 gap)
        {
            if(a.grazed || Run.Grace>0) return;
            // Score once as the projectile leaves the cart's collision rectangle.
            bool horizontal=before.x>=Position.x-1.32f && gap.x>1.32f &&
                Mathf.Abs(gap.y)>.89f && Mathf.Abs(gap.y)<1.5f;
            bool vertical=Mathf.Abs(before.y-Position.y)<=.89f && Mathf.Abs(gap.y)>.89f &&
                Mathf.Abs(gap.x)>1.32f && Mathf.Abs(gap.x)<1.92f;
            if(!horizontal && !vertical) return;
            a.grazed=true;
            Run.Award(50);
            Notify("DODGE");
        }
    }
}
