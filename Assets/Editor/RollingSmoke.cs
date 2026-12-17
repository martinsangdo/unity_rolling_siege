using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using RollingSiege;

[InitializeOnLoad]
static class RollingSmoke
{
    const string Flag="RollingSmoke";
    static int sent, frame, loadout;
    static bool workshop, boss, driving;
    static float attackTime;
    static int waiting, routeMask, captures, bosses;
    static float pressTime,pausedDistance;
    static int menuStage;
    static bool steeringTest, forkSeen, released, reloaded;

    static double limit;
    static RenderTexture target;

    public static void Run()
    {
        if(!Application.isBatchMode) throw new System.InvalidOperationException("Batch test only");
        PlayerPrefs.DeleteKey("RollingSiege.test");
        EditorSceneManager.OpenScene("Assets/Scenes/RollingSiege.unity");
        SessionState.SetBool(Flag,true);
        EditorApplication.EnterPlaymode();
    }

    static RollingSmoke()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Flag,false)) return;
            SessionState.SetBool(Flag,false);
            limit=EditorApplication.timeSinceStartup+240;
            EditorApplication.update+=Tick;
        };
    }

    static void Capture(string name)
    {
        if(!target) return;
        RenderTexture.active=target;
        var t=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
        t.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
        RenderTexture.active=null;
        System.IO.File.WriteAllBytes("Library/"+name+".png",t.EncodeToPNG());
        Object.Destroy(t);
    }

    static void Click(Button button)
    {
        if(!button.isActiveAndEnabled || !button.interactable) throw new System.Exception("Disabled "+button.name);
        var pointer=new PointerEventData(EventSystem.current);
        pointer.button=PointerEventData.InputButton.Left;
        var canvas=button.GetComponentInParent<Canvas>();
        pointer.position=RectTransformUtility.WorldToScreenPoint(canvas.worldCamera,button.transform.position);
        var hits=new System.Collections.Generic.List<RaycastResult>();
        canvas.GetComponent<GraphicRaycaster>().Raycast(pointer,hits);
        if(hits.Count==0 || hits[0].gameObject!=button.gameObject)
            throw new System.Exception("Blocked pointer on "+button.name+" by "+(hits.Count>0?hits[0].gameObject.name:"nothing"));
        ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
    }

    public static void ReplayTests()
    {
        SessionState.SetBool("RollingReplayTests",true);
        Run();
    }

    [MenuItem("Tools/Rolling Siege/Test Elder Oak in Play Mode")]
    static void TestElderOak()
    {
        if(!EditorApplication.isPlaying) return;
        var battle=Object.FindAnyObjectByType<RoadBattle>();
        if(battle!=null) battle.TestEncounter(0);
    }

    public static void BossTests()
    {
        SessionState.SetBool("RollingBossTests",true);
        Run();
    }

    static System.Collections.IEnumerator TestBosses(RoadBattle b)
    {
        SessionState.SetBool("RollingBossTests",false);
        Time.captureDeltaTime=.08f;
        int hp=0;
        var hints=new System.Collections.Generic.HashSet<string>();
        for(int index=0;index<50;index++)
        {
            b.TestEncounter(index);
            yield return null;
            yield return null;
            if(!b.MiniActive || b.Run.Level!=index || b.MiniMax<hp || !hints.Add(b.MiniHint))
                throw new System.Exception("Boss setup failed "+index+" "+b.MiniHint);
            hp=b.MiniMax;
            int phases=0, columns=0;
            bool captured=false, columnSeen=false;
            float start=Time.time;
            while(b.MiniActive && b.Run.Moving && Time.time-start<55)
            {
                phases|=1<<b.BossStage;
                if(b.ColumnWarning && b.PhaseGuard) columns|=1<<b.BossStage;
                if(b.ColumnWarning && b.BossStage==0 && !columnSeen)
                {
                    columnSeen=true;
                    Capture("Column"+index);
                }
                if(!captured && b.MiniAge>1.64f){ Capture("Attack"+index);captured=true; }
                if(b.BossRound>=1)
                {
                    b.Aim(b.MiniY);
                    b.Shoot();
                }
                else b.Aim(Mathf.Sin(b.MiniAge*2)*2);
                yield return null;
            }
            if((index==11 || index==22 || index==24 || index==27 || index==43 || index==44) && !columnSeen)
                throw new System.Exception("Missing column warning "+b.MiniName);
            Debug.Log($"BOSS TEST {index+1} {b.MiniName} hp={b.Run.Hp} seconds={Time.time-start:0.0} rounds={b.BossRound} remaining={b.MiniHP}");
            if(phases!=15 || columns!=12 || b.MiniActive || b.Victories!=1 || !b.Run.Moving || !captured)
                throw new System.Exception("Boss could not be defeated "+b.MiniName);
        }
        b.Camp();
        b.OpenMenu();
        b.TestFortress();
        int fortressPhases=0;
        float elapsed=0;
        while(b.Run.Moving && elapsed<55)
        {
            fortressPhases|=1<<b.BossStage;
            b.Aim(((int)(elapsed/2.8f)%3-1)*2.5f);
            b.Shoot();
            elapsed+=Time.deltaTime;
            yield return null;
        }
        if(fortressPhases!=15 || b.GateHP!=0 || b.Run.State!=RollingSiege.Phase.Victory)
            throw new System.Exception("Fortress phases failed "+fortressPhases+" hp="+b.GateHP);
        Debug.Log("ALL BOSS TESTS PASSED");
        EditorApplication.Exit(0);
    }
    static System.Collections.IEnumerator bossTests;
    static System.Collections.IEnumerator replay;
    static System.Collections.IEnumerator TestReplay(RoadBattle b)
    {
        void Press(string name)
        {
            Canvas.ForceUpdateCanvases();
            Click(GameObject.Find(name).GetComponent<Button>());
        }
        var bosses=new System.Collections.Generic.HashSet<string>();
        string[] shortcuts={"FORTRESS","GREENWOOD","GOLD MINES","CITADEL"};
        for(int index=0;index<50+shortcuts.Length;index++)
        {
            b.OpenMenu(); yield return null;
            if(b.Run.State!=RollingSiege.Phase.Camp) Press("SETTINGS");
            yield return null;
            Press("REPLAY LEVEL"); yield return null;
            if(index>0 && index<50 && index%5==0){ Press("NEXT"); yield return null; }
            if(index==0) Capture("ReplayPicker");
            Press(index<50?"Level "+index%5:shortcuts[index-50]);
            yield return null;
            var run=b.Run;
            if(!run.Moving || b.MenuOpen) throw new System.Exception("Replay failed "+index);
            if(index>=50)
            {
                if(index==50?b.GateHP!=48:run.Path!=(Route)(index-50))
                    throw new System.Exception("Shortcut failed "+index);
                if(index==50)
                    for(int lane=-1;lane<=1;lane++) b.art.Breach(lane*2.5f);
                if(index==50 || index==51)
                {
                    int piles=0;
                    foreach(var sprite in b.art.GetComponentsInChildren<SpriteRenderer>())
                        if(sprite.name=="Rubble" && sprite.enabled) piles++;
                    if(piles!=(index==50?3:0))
                        throw new System.Exception("Unexpected fortress rubble after "+shortcuts[index-50]);
                }
                continue;
            }
            if(run.Level!=index || run.Path!=Route.Approach) throw new System.Exception("Wrong level "+index);
            float start=run.LegStart;
            run.Distance=start+SiegeRun.ForkEnd;
            yield return null;
            run.Distance=start+65;
            yield return null;
            Capture("Map"+index);
            run.Distance=start+run.BossDistance;
            yield return null;
            yield return null;
            if(!b.MiniActive || !bosses.Add(b.MiniName)) throw new System.Exception("Boss failed "+index);
            var renderer=b.ChampionRenderer;
            if(!renderer || !renderer.enabled || !renderer.sprite || Mathf.Abs(renderer.transform.position.x)>9)
                throw new System.Exception("Missing boss sprite "+index);
            Sprite first=renderer.sprite;
            float startAge=b.MiniAge;
            while(b.MiniAge-startAge<.24f && b.MiniActive) yield return null;
            if(!renderer.enabled || !renderer.sprite || renderer.sprite==first)
                throw new System.Exception("No boss animation "+index);
            Capture("Encounter"+index);
            Debug.Log($"CAMPAIGN {index+1} {b.MiniName}");
        }
        b.OpenMenu(); yield return null;
        Press("SETTINGS"); yield return null;
        b.Select(1);
        bool muted=b.Muted;
        int drag=b.DragMode;
        Press("RESET GAME"); yield return null;
        Press("CANCEL"); yield return null;
        if(!b.MenuOpen || b.Run.Garage.machine!=Machine.Iron) throw new System.Exception("Reset cancellation failed");
        Press("RESET GAME"); yield return null;
        Press("END RUN"); yield return null;
        if(b.MenuOpen || b.Run.State!=RollingSiege.Phase.Camp || b.Run.Garage.machine!=Machine.Royal
           || PlayerPrefs.HasKey("RollingSiege.test") || b.Muted!=muted || b.DragMode!=drag)
            throw new System.Exception("Reset failed");
        SessionState.SetBool("RollingReplayTests",false);
        Debug.Log("REPLAY AND RESET PASSED");
        EditorApplication.Exit(0);
    }

    static void Tick()
    {
        try { Step(); }
        catch(System.Exception e){ Debug.LogException(e); EditorApplication.Exit(2); }
    }

    static void Step()
    {
        if(EditorApplication.timeSinceStartup>limit) throw new System.TimeoutException();
        if(Time.frameCount<5 || frame==Time.frameCount) return;
        frame=Time.frameCount;
        var b=Object.FindAnyObjectByType<RoadBattle>();
        var r=b.Run;
        if(!target && SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
        {
            target=new RenderTexture(960,540,24);
            b.eye.targetTexture=target;
            return;
        }
        if(frame<15) return;
        if(bossTests!=null || SessionState.GetBool("RollingBossTests",false))
        {
            bossTests??=TestBosses(b);
            bossTests.MoveNext();
            return;
        }
        if(waiting>0)
        {
            if(sent==0 && waiting==1 && loadout<=64 && (64-loadout)%21==0) Capture("Garage"+r.Garage.machine);
            waiting--;return;
        }
        if(SessionState.GetBool("RollingReplayTests",false))
        {
            replay??=TestReplay(b);
            replay.MoveNext();
            waiting=2;
            return;
        }
        if(sent>=3)
        {
            waiting=3;
            switch(sent++)
            {
                case 3: Click(GameObject.Find("RESTART").GetComponent<Button>()); break;
                case 4:
                    Click(GameObject.Find("END RUN").GetComponent<Button>());
                    if(!b.Run.Moving || b.MenuOpen || b.Run.Distance!=0) throw new System.Exception("Restart failed");
                    b.OpenMenu();
                    break;
                case 5: Click(GameObject.Find("RETURN TO GARAGE").GetComponent<Button>()); break;
                case 6:
                    Click(GameObject.Find("END RUN").GetComponent<Button>());
                    if(b.Run.State!=RollingSiege.Phase.Camp || b.MenuOpen) throw new System.Exception("Garage return failed");
                    Debug.Log("ROLLING PASSED");
                    EditorApplication.Exit(0);
                    break;
            }
            return;
        }
        if(r.State==RollingSiege.Phase.Camp)
        {
            if(sent==0)
            {
                if(loadout<64)
                {
                    int choice=loadout^63;
                    for(int row=0;row<3;row++)
                    {
                        int value=(choice>>(4-2*row))&3;
                        Click(GameObject.Find("Loadout "+(row*4+value)).GetComponent<Button>());
                        if(r.Garage.Selection(row)!=value) throw new System.Exception("Selection failed");
                    }
                    Click(GameObject.Find("TEST FIRE").GetComponent<Button>());
                    if(r.Reload<=0 || b.Shots!=0 || r.Loot!=0) throw new System.Exception("Preview failed");
                    loadout++;
                    waiting=2;
                    return;
                }
                if(loadout==64)
                {
                    Debug.Log("LOADOUTS 64 passed");
                    loadout++;
                    waiting=18;
                    return;
                }
                if(r.Reload>0 || !GameObject.Find("TEST FIRE").GetComponent<Button>().interactable) return;
                Capture("RollingCamp");
                b.Select((int)Machine.Forest);
                b.Select(4+(int)Commander.Monk);
                b.Select(8+(int)Ammo.Ice);
                Click(GameObject.Find("START RUN").GetComponent<Button>());
                sent++;
                pressTime=Time.unscaledTime;
                b.Pointer(-1,new Vector2(400,270),true,false,false);
                Time.timeScale=6;
                Time.maximumDeltaTime=.09f;
                return;
            }
            Click(GameObject.Find("BuyHull").GetComponent<Button>());
            b.Select(1); b.Select(7); b.Select(11);
            int saved=r.Garage.gold;
            b.Camp();
            if(b.Run.Garage.machine!=Machine.Iron || b.Run.Garage.commander!=Commander.Goblin || b.Run.Garage.ammo!=Ammo.Explosive || b.Run.Garage.armour!=1 || b.Run.Garage.gold!=saved || b.Run.Garage.wins!=1) throw new System.Exception("Save failed");
            b.StartRun();
            if(b.Run.Level!=5 || b.Run.Upgrades!=0 || b.Run.Garage.clearedChapters!=1)
                throw new System.Exception("Next chapter was not saved");
            b.OpenMenu();
            sent=3;
            waiting=3;
            return;
        }
        if(!steeringTest)
        {
            if(Time.unscaledTime-pressTime<.6f)
            {
                b.Pointer(-1,new Vector2(468,335),false,false,false);
                return;
            }
            b.Pointer(-1,new Vector2(468,335),false,true,false);
            if(b.Position.x< -5.3f || r.Speed>SiegeRun.Cruise || b.Shots!=0 || b.Position.y<.35f)
                throw new System.Exception("Steering changed throttle or did not move");
            Debug.Log($"STEERING release speed={r.Speed} y={b.Position.y}");
            steeringTest=true;
            Click(GameObject.Find("MENU").GetComponent<Button>());
            pausedDistance=r.Distance;
            waiting=4;
            return;
        }
        if(b.MenuOpen)
        {
            if(!Mathf.Approximately(pausedDistance,r.Distance) || Time.timeScale!=0) throw new System.Exception("Pause failed");
            if(menuStage++==0)
            {
                Capture("RollingMenu");
                Click(GameObject.Find("Loadout 1").GetComponent<Button>());
                Click(GameObject.Find("Loadout 5").GetComponent<Button>());
                Click(GameObject.Find("Loadout 9").GetComponent<Button>());
                if(r.MaxHp!=115 || r.Garage.ammo!=Ammo.Fire || r.Garage.commander!=Commander.Archer) throw new System.Exception("Change failed");
                Click(GameObject.Find("SETTINGS").GetComponent<Button>());
                waiting=4;
                return;
            }
            if(menuStage==2)
            {
                Capture("RollingSettings");
                Click(GameObject.Find("Fast").GetComponent<Button>());
                Click(GameObject.Find("Screen shake").GetComponent<Button>());
                if(b.DragMode!=2) throw new System.Exception("Settings failed");
                Click(GameObject.Find("Normal").GetComponent<Button>());
                Click(GameObject.Find("Screen shake").GetComponent<Button>());
                Click(GameObject.Find("BACK").GetComponent<Button>());
                waiting=3;
                return;
            }
            if(menuStage==3 || menuStage==4)
            {
                Click(GameObject.Find(menuStage==3?"RESTART":"CANCEL").GetComponent<Button>());
                waiting=3;
                return;
            }
            b.Select(2); b.Select(6); b.Select(10);
            Click(GameObject.Find("RESUME").GetComponent<Button>());
            if(b.MenuOpen || Time.timeScale==0) throw new System.Exception("Resume failed");
            Debug.Log("MENU passed");
        }
        float remaining=r.Reload/r.Garage.Interval;
        if(!released && remaining>.65f && remaining<.93f)
        {
            Capture("BallistaRelease");
            released=true;
        }
        if(!reloaded && released && remaining>0 && remaining<.2f)
        {
            Capture("BallistaReload");
            reloaded=true;
        }
        if(r.Speed>SiegeRun.Cruise+.001f) throw new System.Exception("Speed cap exceeded");
        if(r.Path!=Route.Approach) routeMask|=1<<(int)r.Path;
        if(r.Finished)
        {
            if(sent<2){ waiting=6; sent=2; return; }
            Capture("RollingEnd");
            Debug.Log($"ROLLING {r.State} d={r.Distance} hp={r.Hp} kills={r.Kills} breaks={b.Breaks} shots={b.Shots} gold={r.Loot}");
            Debug.Log($"BRANCHES turns={r.Turns} mask={routeMask} wave={b.LargestWave} champions={b.Victories}");
            if(!released || !reloaded) throw new System.Exception("Missing ballista animation capture");
            if(b.Victories!=5 || bosses!=14 || captures!=14 || r.Turns!=10 || routeMask!=14 || b.LargestWave<8) throw new System.Exception("Missing route or wave");
            if(r.State!=RollingSiege.Phase.Victory || b.Breaks<3 || b.Foes==0 || r.Upgrades!=5)
                throw new System.Exception("Drive failed");
            Click(GameObject.Find("GARAGE").GetComponent<Button>());
            waiting=4;
            return;
        }
        if(r.State==RollingSiege.Phase.Workshop)
        {
            if(!workshop){ waiting=4; workshop=true;return; }
            Capture("RollingWork");
            Debug.Log($"ROLLING d={r.Distance} hp={r.Hp} kills={r.Kills} gold={r.Loot}");
            int pick=0;
            int[] rank={3,6,7,4,5,8,1,2};
            for(int i=1;i<3;i++) if(rank[(int)r.choices[i]]>rank[(int)r.choices[pick]]) pick=i;
            Click(GameObject.Find("Fit "+pick).GetComponent<Button>());
            workshop=false;
            return;
        }
        if(r.State==RollingSiege.Phase.Fortress)
        {
            attackTime+=Time.deltaTime;
            if(!boss && b.Warning && b.Position.x<0){ Capture("RollingBoss"); boss=true; }
            b.Aim(((int)(attackTime/2.8f)%3-1)*2.5f);
        }
        else
        {
            if(!driving && r.Distance>1){ Capture("RollingRoad"); driving=true; }
            int bit=1<<(int)r.Path;
            if(r.LegDistance>64 && r.LegDistance<70 && (captures&bit)==0)
            {
                Capture("Rolling"+r.Path);
                captures|=bit;
            }
            if(b.MiniActive)
            {
                b.Aim(b.MiniY);
                if(b.MiniAge>.54f && (bosses&bit)==0)
                {
                    Capture("Boss"+r.Path);
                    bosses|=bit;
                }
            }
            else if(r.AtFork)
            {
                b.Aim(r.Upgrades==3?-2:2);
                if(!forkSeen && r.LegDistance>29){ Capture("RollingFork"); forkSeen=true; }
            }
            else b.Aim(Mathf.Sin(r.Distance*.145f)*2.3f);
            if(r.Distance>700 && r.Distance<701) Capture("RollingLate");
        }

        b.Shoot();
    }
}
