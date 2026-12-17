#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace RollingSiege
{
    // Batch-only play-mode checks against the actual pooled actors and scene atlas.
    public sealed partial class RoadBattle
    {
        const string WorldTest="RollingSiege.WorldCombatSmoke";

        public static void TestWorlds()
        {
            if(!Application.isBatchMode) throw new InvalidOperationException("Batch test only");
            EditorSceneManager.OpenScene("Assets/Scenes/RollingSiege.unity");
            SessionState.SetBool(WorldTest,true);
            EditorApplication.EnterPlaymode();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void RunWorldChecks()
        {
            if(!Application.isBatchMode || !SessionState.GetBool(WorldTest,false)) return;
            SessionState.SetBool(WorldTest,false);
            try
            {
                FindAnyObjectByType<RoadBattle>().CheckWorlds();
                Debug.Log("WORLD CHECKS PASSED: 20 attacks, cover and reuse, 150 level/route combinations");
                FindAnyObjectByType<RoadBattle>().CheckCombatExtras();
                EditorApplication.Exit(0);
            }
            catch(Exception ex){ Debug.LogException(ex); EditorApplication.Exit(1); }
        }

        void CheckWorlds()
        {
            void Check(bool ok,string note)
            {
                if(!ok) throw new InvalidOperationException(note);
            }
            Camp();
            Run.Replay(0,Route.Approach);
            for(int row=0;row<WorldEnemies.Count;row++)
            {
                var type=(Enemy)((int)Enemy.BriarBoar+row);
                ClearField();
                var a=Spawn(type,7,0);
                Check(a.attackStep==0 && !a.committed && a.art.sprite==art.LocalFrame(type,0),"reuse "+type);
                var wall=Spawn(Enemy.Rampart,1,0);
                for(int i=0;i<80;i++) TickActor(a,.02f,0);
                Check(!a.committed && a.attackStep==0,"cover "+type);
                Hide(wall);
                TickActor(a,.02f,0);
                Check(a.committed && a.tell.enabled && a.art.sprite==art.LocalFrame(type,4),"warning "+type);
                for(int i=0;i<35;i++) TickActor(a,.02f,0);
                Check(a.attackStep==0,"early release "+type);
                for(int i=0;i<40;i++) TickActor(a,.02f,0);
                Check(!a.tell.enabled && a.attackStep!=0,"release "+type);
                if(WorldEnemies.Rush(type)) Check(a.pos.x<6,"rush "+type);
                else Check(actors.Exists(b=>b.live && b.type==Enemy.Arrow && b.velocity.x<0),"shot "+type);
                int expectedShots=type switch
                {
                    Enemy.JadeMantis or Enemy.LionLancer=>1,
                    Enemy.AcornSlinger or Enemy.IceRay or Enemy.GaleSkiff=>2,
                    Enemy.PrismMoth or Enemy.CrownBattery=>3,
                    _=>WorldEnemies.Rush(type)?0:1
                };
                int ShotsAlive()=>actors.FindAll(b=>b.live && b.type==Enemy.Arrow).Count;
                Check(ShotsAlive()==expectedShots,"volley "+type);
                // Advance the actual projectile actors to exercise delayed transformations.
                for(int i=0;i<50;i++)
                    foreach(var b in actors)
                        if(b.live && b.type==Enemy.Arrow) TickActor(b,.02f,0);
                if(type==Enemy.GeodeCrab) Check(ShotsAlive()==3,"crystal split");
                if(type==Enemy.BogToad || type==Enemy.StormRook) Check(ShotsAlive()==2,"fork "+type);
                Hide(a);
                Check(!a.art.enabled && !a.tell.enabled,"cleanup "+type);
            }
            for(int level=0;level<50;level++)
            for(int path=1;path<=3;path++)
            {
                Camp();
                Run.Replay(level,(Route)path);
                Check(Run.Level==level && Run.Path==(Route)path,"replay setup");
                pattern=0;
                Wave();
                int mask=0;
                foreach(var actor in actors)
                {
                    if(!actor.live || !WorldEnemies.IsLocal(actor.type)) continue;
                    int row=WorldEnemies.Row(actor.type);
                    Check(row/2==level/5,"wrong world "+level);
                    mask|=1<<(row%2);
                }
                int expected=level%5>=3?3:level%5==1?2:1;
                Check(mask==expected,$"level {level} route {path} mask {mask}");
            }
        }

        void CheckCombatExtras()
        {
            void Check(bool ok,string note)
            {
                if(!ok) throw new InvalidOperationException(note);
            }
            int Count(Enemy type)=>actors.FindAll(a=>a.live && a.type==type).Count;
            Camp();
            Run.Replay(0,Route.Approach);
            var tap=new Vector2(300,240);
            Pointer(0,tap,true,false,false);
            Pointer(0,tap,false,true,false);
            Check(Shots==1 && Count(Enemy.Bolt)==3 && !actors.Exists(a=>a.live && a.charged),"normal tap");
            ClearField();
            Run.Reload=0;
            Pointer(0,tap,true,false,false);
            Pointer(0,tap+Vector2.up*100,false,false,false);
            Pointer(1,tap,true,false,false);
            chargeStart-=1;
            Check(Charge==1,"charge while steering");
            Pointer(1,tap,false,true,false);
            Pointer(0,tap+Vector2.up*100,false,true,false);
            var charged=actors.Find(a=>a.live && a.charged);
            Check(Shots==2 && charged!=null && charged.piercing,"charged center bolt");
            var target=Spawn(Enemy.Knight,3,1);
            target.hp=50;
            BoltImpact(charged,target);
            Check(charged.live && target.hp==50-Run.Power-(charged.ammo==Ammo.Standard?1:0)-4,"charge damage");
            ClearField();
            Run.Reload=0;
            Pointer(0,tap,true,false,false);
            holdTime-=1;
            OpenMenu();
            Resume();
            Pointer(0,tap,false,true,false);
            Check(Charge==0 && Shots==2,"pause cancels charge");
            Pointer(0,tap,true,false,false);
            holdTime-=1;
            Pointer(0,tap,false,true,false);
            Check(Shots==3 && actors.Exists(a=>a.charged && a.live),"one finger charge");
            ClearField();
            var near=Spawn(Enemy.Arrow,Position.x-1.5f,Position.y+1.2f);
            CheckDodge(near,Position+Vector2.up*1.2f,Position-near.pos);
            CheckDodge(near,Position+Vector2.up*1.2f,Position-near.pos);
            Check(Run.Score==50 && Run.Chain==1,"one dodge per shot");

            for(int level=0;level<50;level++)
            {
                Camp();
                Run.Replay(level,Route.Grove);
                Run.Distance=Run.LegStart+SiegeRun.ForkEnd+60;
                pattern=6;
                Wave();
                Check(elite!=null && crown.enabled && elite.hp>WorldEnemies.Health(elite.type),"elite level "+level);
                int loot=Run.Loot;
                Damage(elite,999);
                Check(elite==null && !crown.enabled && Run.Loot==loot+1+SiegeRun.Bounty && Run.Score==500,"elite reward");
                Check(!EliteWindow(),"one bounty per level");
                Challenge();
                Check(Guns==2 && MiniActive,"mount guns");
                int hp=MiniHP;
                Damage(cannons[0],999);
                FireCannons();
                Check(Guns==1 && Count(Enemy.Arrow)==1 && MiniHP==hp,"disable one weapon");
                Damage(cannons[1],999);
                FireCannons();
                Check(Guns==0 && Count(Enemy.Arrow)==1,"disable both weapons");
                for(int i=1;i<=3;i++)
                {
                    Damage(champion,999);
                    Check(stages.Guarded && stages.Index==i,"phase guard");
                    Special(champion,-.01f,.01f);
                    if(i>1) Special(champion,1.24f,1.26f);
                    Check(!stages.Guarded,"disarmed boss releases shield");
                }
                Damage(champion,999);
                Check(!MiniActive && Guns==0 && Victories==1,"disarmed boss kill");
            }
            Debug.Log("COMBAT EXTRAS PASSED: tap, charge, pause, dodge, 50 elite rewards and 50 disarmed bosses");
        }
    }
}
#endif
