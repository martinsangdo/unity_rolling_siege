using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadBattle
    {
        void Telegraph(float y)
        {
            dangerY=y;
            warning.transform.position=new Vector2(0,y);
            warning.color=new Color(.98f,.14f,.07f,.34f);
            warning.enabled=true;
        }

        void WarnColumn(float x,float width=1.4f)
        {
            column.enabled=true;
            column.transform.position=new Vector2(x,0);
            RoadArt.Fit(column,art.blank,width,9.3f);
        }

        Hazard ChapterAttack=>(Run.Level/5) switch
        {
            0=>Hazard.Seed,1=>Hazard.Return,2=>Hazard.Shard,3=>Hazard.Hook,
            4=>Hazard.Drain,5=>Hazard.Accelerate,6=>Hazard.Seeker,7=>Hazard.Wave,
            8=>Hazard.Split,_=>Hazard.Jam
        };

        string SpecialHint=>ChapterAttack switch
        {
            Hazard.Seed=>"SEED POD • Shoot the reinforcements",
            Hazard.Return=>"BOOMERANG • Watch the return",
            Hazard.Shard=>"FROST • Dodge the splitting shards",
            Hazard.Hook=>"HOOK • Dodge the pull",
            Hazard.Drain=>"LIFE DRAIN • Avoid the healing shot",
            Hazard.Accelerate=>"ROCKET • Leave the lane early",
            Hazard.Seeker=>"SEEKER • Keep moving",
            Hazard.Wave=>"WAVE • Move well clear of the lane",
            Hazard.Split=>"FRAGMENT • Watch the spreading arrows",
            _=>"JAMMER • Dodge to keep firing"
        };

        float followX;
        void Special(Actor boss,float before,float t)
        {
            abilityHint=SpecialHint;
            boss.pos.y=mark.y;
            if(t<0){ Telegraph(mark.y);return; }
            if(before<0)
            {
                if(stages.Index==1) stages.Release();
                Cast(Enemy.Bomb,boss.pos,Vector2.left*ShotSpeed,ChapterAttack,.55f);
                if(stages.Enraged) Spray(boss.pos,2,4);
            }
            if(stages.Index<2 || t<.2f) return;

            // Lock the second strike after the player starts dodging the first.
            if(before<.2f) followX=Position.x;
            abilityHint="CROSSFIRE • Move sideways";
            if(t<1.25f) WarnColumn(followX);
            else
            {
                if(before<1.25f)
                {
                    stages.Release();
                    Cast(Enemy.Bomb,new Vector2(followX,4.35f),Vector2.down*ShotSpeed);
                    if(stages.Enraged)
                        Cast(Enemy.Bomb,new Vector2(followX,-4.35f),Vector2.up*ShotSpeed);
                }
                abilityHint="FIRE NOW";
            }
        }

        // The signed clock crosses zero at release. Crossing tests survive frame skips
        // and ice ammunition slows the whole sequence, including the warning.
        void Pattern(Actor boss,float before,float t)
        {
            bool At(float beat)=>before<beat && t>=beat;
            bool fire=At(0);
            int side=signatureRound%2==0?1:-1;
            float lane=mark.y;
            float speed=ShotSpeed;
            Vector2 left=Vector2.left*speed;
            Vector2 origin=boss.pos;
            Vector2 AimAt(Vector2 source)=>(Position-source).normalized*speed;
            void Lock(float y)
            {
                boss.pos.y=y;
                origin=boss.pos;
                if(t<0) Telegraph(y);
            }
            void Rush(float y,float start=0,float reach=12.7f)
            {
                Lock(y);
                float u=t-start;
                if(u<0 || u>=2) return;
                retreating=u>1;
                boss.art.flipX=!retreating;
                boss.pos.x=5-reach*Mathf.Min(u,2-u);
                origin=boss.pos;
            }
            void Row(float y,Enemy kind=Enemy.Arrow,Hazard effect=Hazard.None)
            {
                Cast(kind,new Vector2(5,y),left,effect);
            }
            void AimShot(Enemy kind=Enemy.Bomb,Hazard effect=Hazard.None)
            {
                Cast(kind,origin,AimAt(origin),effect);
            }
            void Fall(float x,int sign,Hazard effect=Hazard.None)
            {
                Cast(Enemy.Bomb,new Vector2(x,sign*4.35f),Vector2.down*(sign*speed),effect);
            }
            void Ring(int count)
            {
                for(int k=0;k<count;k++)
                    Cast(Enemy.Bomb,origin,Vector2.zero,Hazard.Orbit,k*2*Mathf.PI/count);
            }
            void Gate(int opening, Hazard effect=Hazard.None)
            {
                for(int j=-2;j<=2;j++)
                    if(j!=opening) Row(j*1.35f,Enemy.Arrow,effect);
            }
            void BlastLane(float y)
            {
                Burst(new Vector2(Position.x,y),2.6f);
                if(Mathf.Abs(Position.y-y)<.75f && Run.Hurt(8+Threat)) shake=.18f;
            }

            switch(Campaign.Levels[Run.Level].atlas)
            {
                case "ElderOak":
                    abilityHint="Leave the red lane";
                    Lock(lane);
                    if(fire) Row(lane,Enemy.Bomb);
                    break;
                case "Starhorn":
                    abilityHint="Sidestep the charge";
                    Rush(lane);
                    vulnerable=retreating;
                    break;
                case "Spelleater":
                    abilityHint=t<0?"Hold fire • reflects bolts":"Fire after the shield";
                    shield=t<0;
                    if(fire) AimShot(Enemy.Arrow);
                    break;
                case "Shidai":
                    abilityHint="Watch the crossing arrows";
                    if(fire)
                        for(int i=-1;i<=1;i+=2)
                        {
                            var source=new Vector2(5,i*2.6f);
                            Cast(Enemy.Arrow,source,(mark-source).normalized*speed);
                        }
                    break;
                case "Vaath":
                    abilityHint="Clear the hunters before the leap";
                    Rush(lane,.55f,9);
                    if(fire) Spawn(Enemy.Torch,1,-side*2);
                    break;
                case "Wolfpunch":
                    abilityHint="Avoid the hook and follow-up";
                    Lock(lane);
                    if(fire) Row(lane,Enemy.Bomb,Hazard.Hook);
                    if(At(.8f)) Spray(origin,2,1.5f);
                    break;
                case "Kron":
                    abilityHint="Break the ricocheting rocks";
                    if(fire || At(.62f)) Cast(Enemy.Boulder,origin,new Vector2(-speed*.8f,(fire?1:-1)*side*4.6f));
                    break;
                case "EMP":
                    abilityHint="Purple bombs jam the cannon";
                    if(fire) Spray(origin,3,1.9f,Enemy.Bomb,Hazard.Jam);
                    break;
                case "Sajj":
                    abilityHint="Dodge the returning blades";
                    if(fire) Spray(origin,2,2.1f,Enemy.Arrow,Hazard.Return);
                    break;
                case "Argeon":
                    abilityHint="Shoot the guard to drop the shield";
                    if(fire) Spawn(Enemy.Knight,3,lane);
                    shield=t>=0 && t<1.8f && Living(Enemy.Knight);
                    if(At(1.8f)) AimShot(Enemy.Arrow);
                    break;
                case "Crystal":
                    abilityHint="Shatter the ice before it splits";
                    if(fire) Cast(Enemy.Bomb,origin,left*.6f,Hazard.Shard,.85f);
                    break;
                case "Santaur":
                    abilityHint="Dodge falling ice from both sides";
                    if(t<0) WarnColumn(mark.x);
                    if(fire) Fall(mark.x,side,Hazard.Ice);
                    if(At(.18f)) mark.x=Position.x;
                    if(t>=.18f && t<.8f) WarnColumn(mark.x);
                    if(At(.8f)) Fall(mark.x,-side,Hazard.Ice);
                    break;
                case "BorealJuggernaut":
                    abilityHint="Pierce the ice wall before the rush";
                    Rush(lane,.52f);
                    if(fire) Cast(Enemy.Rampart,new Vector2(3,lane),left*.73f,Hazard.Ice);
                    break;
                case "Ilena":
                    abilityHint="Move through the gap in the frost";
                    if(fire) Gate(side,Hazard.Ice);
                    break;
                case "Kara":
                    abilityHint="Destroy the orbiting ice guard";
                    if(fire) Ring(3);
                    if(At(1.4f)) AimShot(Enemy.Arrow,Hazard.Ice);
                    break;
                case "SandPanther":
                    abilityHint="Watch the ambush from behind";
                    Lock(lane);
                    if(t<0) boss.art.color=new Color(1,.9f,.6f,.4f);
                    if(fire) Cast(Enemy.Bomb,new Vector2(-10,lane),Vector2.right*speed);
                    if(At(.6f)) Row(lane);
                    break;
                case "Harmony":
                    abilityHint="Slip between the sound waves";
                    if(fire)
                        for(int i=0;i<2;i++)
                            Cast(Enemy.Bomb,new Vector2(5,0),left,Hazard.Wave,i*Mathf.PI);
                    break;
                case "ManaMan":
                    abilityHint="Shoot the charged orb to weaken it";
                    if(fire)
                    {
                        var orb=Cast(Enemy.Bomb,origin,left*.5f,Hazard.Split,1.25f);
                        if(orb!=null) orb.hp=5;
                    }
                    if(t>1.26f && t<2.1f) vulnerable=!Living(Enemy.Arrow);
                    break;
                case "Zirix":
                    abilityHint="Clear the archers on the flanks";
                    if(fire) Spawn(Enemy.Ranger,3,side*2.45f);
                    if(At(.65f)) Spawn(Enemy.Sentry,2,-side*2.45f);
                    break;
                case "Paragon":
                    abilityHint=t<.35f?"Hold fire • twin counters":"Strike after the counter";
                    shield=t<.35f;
                    if(At(.36f)) Spray(origin,blocked==0?1:3,2.4f);
                    break;
                case "Antiswarm":
                    abilityHint="Destroy the pods before they hatch";
                    if(fire)
                        for(int i=-1;i<=1;i++) Cast(Enemy.Bomb,new Vector2(4,i*2),left*.43f,Hazard.Seed,1.15f);
                    break;
                case "Serpenti":
                    abilityHint="Cut across the winding tail";
                    if(fire || At(.29f) || At(.58f) || At(.87f))
                        Cast(Enemy.Bomb,new Vector2(5,lane*.5f),left,Hazard.Wave,t*5.2f);
                    break;
                case "Grym":
                    abilityHint="Move sideways • vertical mines";
                    if(t<.5f) WarnColumn(mark.x);
                    if(fire) Cast(Enemy.Bomb,new Vector2(mark.x,side*3.5f),Vector2.zero,Hazard.Mine,.54f);
                    if(At(.65f)) AimShot(Enemy.Boulder);
                    break;
                case "Maehv":
                    abilityHint="Stop the blood sacrifice";
                    if(fire) Spawn(Enemy.Torch,2,side*1.9f);
                    if(At(1.35f))
                    {
                        if(Living(Enemy.Torch)) boss.hp=Mathf.Min(MiniMax,boss.hp+3);
                        else Burst(origin,1.4f);
                        AimShot(Enemy.Bomb,Hazard.Drain);
                    }
                    break;
                case "Andromeda":
                    abilityHint="Dodge the tracking constellation";
                    if(fire) Spray(origin,3,4,Enemy.Bomb,Hazard.Seeker);
                    if(t>=.65f && t<1.35f) WarnColumn(mark.x);
                    if(At(1.35f)) Fall(mark.x,side);
                    break;
                case "Malyk":
                    abilityHint="Detonate the kegs near the boss";
                    if(fire) for(int i=-1;i<=1;i++) Spawn(Enemy.Keg,4,i*1.8f);
                    if(At(.85f)) Row(lane,Enemy.Bomb,Hazard.Accelerate);
                    break;
                case "Solfist":
                    abilityHint="Dodge the shockwave on impact";
                    Rush(lane,0,8);
                    if(At(1)) Spray(origin,3,3.2f,Enemy.Bomb);
                    break;
                case "Cindera":
                    abilityHint="Weave through the fire rain";
                    if(t<1.14f) WarnColumn(Mathf.Clamp(mark.x+side*(Mathf.Max(0,t+.45f)*3-1.7f),-8,2));
                    if(fire || At(.38f) || At(.76f) || At(1.14f))
                        Fall(Mathf.Clamp(mark.x+side*(t*3-1.7f),-8,2),1);
                    break;
                case "Ragnora":
                    abilityHint="Break the nest or face a pack";
                    if(fire)
                        for(int i=-1;i<=1;i++)
                            Cast(Enemy.Bomb,origin,new Vector2(-3,i*1.2f),Hazard.Seed,1.1f+i*.3f);
                    if(At(1.52f)) Spray(origin,3,2.6f);
                    break;
                case "Calibero":
                    abilityHint="Leave the beam • dodge the recoil";
                    Lock(lane);
                    if(fire) BlastLane(lane);
                    if(At(.52f)) Spray(origin,2,3.1f,Enemy.Boulder);
                    break;
                case "Skurge":
                    abilityHint="Let the slow shots pass before turning";
                    if(fire) for(int j=-1;j<=1;j++)
                        Cast(Enemy.Bomb,new Vector2(4,j*2),Vector2.left*(2+j*side),Hazard.Accelerate);
                    if(At(.7f)) AimShot(Enemy.Arrow,Hazard.Return);
                    break;
                case "Reva":
                    abilityHint="Dodge the alternating sniper line";
                    Lock(t<.42f?lane:-lane);
                    if(fire) Row(lane);
                    if(t>=.42f && t<1.22f) Telegraph(-lane);
                    if(At(1.22f)) BlastLane(-lane);
                    break;
                case "Taskmaster":
                    abilityHint="Break the barricade to hit the archer";
                    if(fire)
                    {
                        Spawn(Enemy.Rampart,1,side*1.6f);
                        Spawn(Enemy.Ranger,3,side*1.6f);
                        Spawn(Enemy.Knight,2,-side*2);
                    }
                    if(At(1)) AimShot(Enemy.Bomb,Hazard.Hook);
                    break;
                case "ShadowLord":
                    abilityHint="Watch the opposite lane after the blink";
                    Lock(t<0?lane:-lane);
                    if(fire)
                    {
                        Burst(new Vector2(5,lane),2);
                        Row(lane,Enemy.Bomb,Hazard.Return);
                        Spray(origin,3,2);
                    }
                    break;
                case "Orias":
                    abilityHint="Shoot the traps before they lock on";
                    if(fire)
                        for(int j=-1;j<=1;j++)
                            Cast(Enemy.Bomb,new Vector2(1+j*1.3f,j*2.6f),Vector2.zero,Hazard.Snare);
                    if(At(1.2f)) Row(lane,Enemy.Arrow,Hazard.Jam);
                    break;
                case "Wraith":
                    abilityHint=t<0?"Ghost phase • dodge the rear shot":"Fire while solid";
                    shield=t<0;
                    if(t<0) boss.pos.y=-lane;
                    if(fire) Cast(Enemy.Bomb,new Vector2(-10,-lane),Vector2.right*speed,Hazard.Wave);
                    if(At(.72f)) AimShot(Enemy.Bomb,Hazard.Seeker);
                    break;
                case "Unhallowed":
                    abilityHint="Clear the grave before reinforcements";
                    if(fire) Spawn(Enemy.Pine,1,lane);
                    if(At(1.1f) && Living(Enemy.Pine))
                        for(int j=-1;j<=1;j+=2) Spawn(Enemy.Knight,1,j*2);
                    if(At(1.3f)) AimShot(Enemy.Bomb,Hazard.Drain);
                    break;
                case "Vampire":
                    abilityHint="Destroy crimson shots to prevent healing";
                    if(fire || At(.48f) || At(.96f)) AimShot(Enemy.Bomb,Hazard.Drain);
                    if(At(1.42f)) Spray(origin,2,2,Enemy.Arrow,Hazard.Drain);
                    break;
                case "Legion":
                    abilityHint="Find the gap in the marching line";
                    if(fire)
                        for(int j=-2;j<=2;j++) if(j!=side) Spawn(Enemy.Knight,2,j*1.35f);
                    if(At(1.44f)) Row(side*1.35f,Enemy.Arrow,Hazard.Return);
                    break;
                case "Lilithe":
                    abilityHint="Break the swarm to expose Lilithe";
                    if(fire) for(int j=-1;j<=1;j++) Spawn(Enemy.Torch,2,j*2);
                    shield=t>=0 && t<1.6f && Living(Enemy.Torch);
                    if(At(1.65f)) Ring(2);
                    break;
                case "Gol":
                    abilityHint="Dodge the pull before the slam";
                    Lock(lane);
                    if(fire) Spray(origin,3,1.85f,Enemy.Arrow,Hazard.Hook);
                    if(t>=.4f && t<1.48f) Telegraph(lane);
                    if(At(1.48f)) BlastLane(lane);
                    break;
                case "Soulstealer":
                    abilityHint=t<0?"Hold fire • reflects life drain":"Destroy the split souls";
                    shield=t<0;
                    if(fire)
                        for(int j=-1;j<=1;j+=2)
                            Cast(Enemy.Bomb,new Vector2(5,j*1.55f),left*.62f,Hazard.Split,.76f);
                    break;
                case "D3cepticlePrime":
                    abilityHint="Follow the gap • it switches sides";
                    if(fire) Gate(side);
                    if(At(1.27f)) Gate(-side,Hazard.Jam);
                    break;
                case "Faie":
                    abilityHint="Move sideways before the ice beam";
                    if(t<0) WarnColumn(mark.x,4.6f);
                    if(fire) for(int j=-1;j<=1;j++) Fall(mark.x+j*1.6f,side,Hazard.Ice);
                    if(t>=.58f && t<1.53f) Telegraph(lane);
                    if(At(1.53f)) BlastLane(lane);
                    break;
                case "SkyfallTyrant":
                    abilityHint="Leave the marked lane and column";
                    Lock(lane);
                    if(t<0) WarnColumn(mark.x);
                    if(fire)
                    {
                        BlastLane(lane);
                        Fall(mark.x,1);
                        Fall(mark.x,-1);
                    }
                    if(At(.85f)) Ring(3);
                    break;
                case "Wujin":
                    abilityHint="Strike during the gap between lunges";
                    Rush(lane,0,signatureRound%2==0?12.7f:8);
                    if(At(.7f)) Spray(origin,2,3,Enemy.Arrow,Hazard.Return);
                    vulnerable=t>1.3f && t<2;
                    if(At(2.04f)) AimShot(Enemy.Boulder);
                    break;
                case "ShinkageZendo":
                    abilityHint="Dodge the echo of your last position";
                    Lock(lane);
                    if(fire) Row(lane,Enemy.Bomb,Hazard.Wave);
                    if(At(.6f)) Cast(Enemy.Arrow,new Vector2(-10,lane),Vector2.right*speed);
                    if(At(1.3f)) Cast(Enemy.Bomb,origin,(mark-origin).normalized*speed,Hazard.Split,.56f);
                    break;
                case "MonolithGuardian":
                    abilityHint="Break both pillars to expose the core";
                    if(fire)
                        for(int j=-1;j<=1;j+=2)
                        {
                            var pillar=Spawn(Enemy.Rampart,2,j*1.4f);
                            if(pillar!=null) pillar.hp=3;
                        }
                    shield=t>=0 && t<1.32f && Living(Enemy.Rampart);
                    vulnerable=t>0 && !Living(Enemy.Rampart);
                    if(At(1.86f)) Spray(origin,Living(Enemy.Rampart)?5:1,1.6f,Enemy.Boulder);
                    break;
                case "Invader":
                    abilityHint="Intercept the siege pods and drones";
                    if(fire)
                    {
                        Ring(2);
                        Spawn(Enemy.Bomber,2,side*2.35f);
                    }
                    if(At(.7f)) Cast(Enemy.Bomb,origin,left*.53f,Hazard.Seed,.88f);
                    if(At(1.55f)) AimShot(Enemy.Arrow,Hazard.Jam);
                    break;
                case "ChaosKnight":
                    bool enraged=boss.hp<=MiniMax/2;
                    if(signatureRound%2==0)
                    {
                        abilityHint="Hit shield 3 times • dodge fan";
                        shield=t<0 && blocked<3;
                        vulnerable=blocked>=3 && t<.6f;
                        if(fire) Spray(origin,enraged?5:3,1.9f,Enemy.Arrow,Hazard.Return);
                        if(At(.94f)) Ring(enraged?4:2);
                    }
                    else
                    {
                        abilityHint="Dodge the charge and delayed rift";
                        Rush(lane);
                        if(t>.62f && t<1.65f) Telegraph(lane);
                        if(At(1.65f)) BlastLane(lane);
                        if(enraged && At(1.98f)) Gate(side);
                    }
                    break;
                default: throw new System.InvalidOperationException("Missing boss pattern: "+MiniName);
            }
        }

        bool Living(Enemy kind)
        {
            foreach(var actor in actors) if(actor.live && actor.type==kind) return true;
            return false;
        }
    }
}
