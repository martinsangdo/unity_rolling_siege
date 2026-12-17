using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadBattle
    {
        float prayer;
        Actor preview;

        public void Select(int id)
        {
            if((!MenuOpen && Run.State!=Phase.Camp) || id<0 || id>=12) return;
            Run.ChangeLoadout(id);
            if(Run.State==Phase.Camp) ResetPreview();
            Save();
            hud.Refresh();
        }

        void ResetPreview()
        {
            if(preview!=null) Hide(preview);
            preview=null;
            Run.Reload=0;
        }

        public void TestFire()
        {
            if(Run.State!=Phase.Camp || Run.Reload>0 || preview!=null) return;
            var muzzle=art.LaunchPoint;
            preview=Spawn(Enemy.Bolt,muzzle.x,muzzle.y,6,0);
            Run.Reload=Run.Garage.Interval;
            speaker.PlayOneShot(shot,.32f);
        }

        void Preview(float dt)
        {
            Run.Reload=Mathf.Max(0,Run.Reload-dt);
            if(Input.GetKeyDown(KeyCode.F)) TestFire();
            if(preview==null) return;
            preview.pos+=preview.velocity*dt;
            preview.art.transform.position=preview.pos;
            PaintBolt(preview);
            if(preview.pos.x< -1.17f) return;
            Burst(preview.pos,Run.Garage.BlastDamage>0?1.8f:1);
            Hide(preview);
            preview=null;
        }

        void PaintBolt(Actor a)
        {
            var ammo=a.ammo;
            a.art.color=a.charged?Color.cyan:art.BoltTint(ammo);
            if(ammo==Ammo.Standard) return;
            if(!a.payload)
            {
                a.payload=art.Draw("Bolt payload",art.bomb,0,0,.52f,.52f,56);
            }
            a.payload.enabled=true;
            a.payload.transform.position=a.pos+a.velocity.normalized*.34f;
            art.Payload(a.payload,ammo,clock);
        }

        bool Status(Actor a,ref float dt)
        {
            if(a.burn>0 && (a.nextBurn-=dt)<=0)
            {
                a.nextBurn=.48f;
                a.burn--;
                Damage(a,1);
                if(!a.live || !Run.Moving) return false;
            }
            if(a.burn>0) a.art.color=new Color(1,.47f,.16f);
            if(a.frost>0)
            {
                a.art.color=new Color(.31f,.89f,1);
                a.frost-=dt;
                dt*=.45f;
            }
            return true;
        }

        void BoltImpact(Actor bolt,Actor target)
        {

            if(stages.Guarded && (target.type==Enemy.Champion || target.type==Enemy.Gate))
            {
                Hide(bolt);
                return;
            }
            if(target.type==Enemy.Champion && shield)
            {
                Hide(bolt);
                OnBlock(target);
                return;
            }
            bool pierce=bolt.piercing && bolt.previous==null && target.coverSize.x==0;
            if(pierce) bolt.previous=target;
            else Hide(bolt);
            if(bolt.ammo==Ammo.Fire && target.burn==0){ target.burn=3;target.nextBurn=.48f; }
            if(bolt.ammo==Ammo.Ice) target.frost=2.5f;
            Damage(target,Run.Power+(bolt.ammo==Ammo.Standard?1:0)+(bolt.charged?3+Run.WeaponTier:0));
            int blastDamage=bolt.splash;
            if(blastDamage>0 && (target.type!=Enemy.Champion || target.live))
                Explosion(bolt.pos,bolt.ammo==Ammo.Explosive?2.25f:1.55f,blastDamage);
        }
    }
}
