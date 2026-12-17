using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using ArmyRush;

[InitializeOnLoad]
static class ArmyRushSmoke
{
    const string Flag="ArmyRushSmoke";
    static int sent, frame;
    static bool captured, battle, reloading, stacked;
    static double limit;
    static RenderTexture target;

    public static void Run()
    {
        if(!Application.isBatchMode) throw new System.InvalidOperationException("Batch test only");
        PlayerPrefs.DeleteKey("ArmyRush.smoke");
        EditorSceneManager.OpenScene("Assets/Scenes/ArmyRush.unity");
        SessionState.SetBool(Flag,true);
        EditorApplication.EnterPlaymode();
    }

    static ArmyRushSmoke()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Flag,false)) return;
            SessionState.SetBool(Flag,false);
            limit=EditorApplication.timeSinceStartup+75;
            EditorApplication.update+=Tick;
        };
    }

    static void Capture(string name)
    {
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
            throw new System.Exception("Blocked pointer on "+button.name);
        ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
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
        var a=Object.FindAnyObjectByType<ArmyController>();
        if(reloading)
        {
            if(a.Run.Stage!=2) return;
            if(!stacked)
            {
                if(a.Run.MaxHP!=320 || a.Run.Remaining!=6 || !a.status.text.Contains("POWER 1"))
                    throw new System.Exception("Reload failed");
                a.view.targetTexture=target;
                for(int i=0;i<6;i++) Send(a,i/2,2);
                if(a.Run.ActiveSquads!=6 || a.Alive!=18) throw new System.Exception("Stacked deployment failed");
                stacked=true;
                return;
            }
            if(a.Run.State==Turn.Active)
            {
                if(a.Recruited>0 && a.Run.HP==320) Capture("ArmyStack");
                return;
            }
            // One cache can be claimed by a worker or another leader on a tied arrival.
            if(a.Run.State!=Turn.Won || a.Recruited!=2 || (a.Run.Loot!=42 && a.Run.Loot!=54))
                throw new System.Exception("Shared encounter resolved incorrectly");
            Debug.Log($"RUSH stacked loot={a.Run.Loot} recruited={a.Recruited}");
            Debug.Log("ARMY RUSH PASSED");
            EditorApplication.Exit(0);
            return;
        }
        if(!target)
        {
            target=new RenderTexture(450,800,24);
            a.view.targetTexture=target;
            return;
        }
        if(!captured)
        {
            if(frame<18) return;
            Capture("ArmyRush");
            captured=true;
            Time.timeScale=5;
        }
        var r=a.Run;
        if(sent==0)
        {
            Send(a,2,0);
            Send(a,1,1);
            Send(a,0,2);
            if(r.ActiveSquads!=3 || a.Alive!=9) throw new System.Exception("Concurrent deployment failed");
            return;
        }
        if(sent==3 && a.Shots>0)
        {
            Capture("ArmyBattle");
            battle=true;
            Send(a,0,0);
            Send(a,1,1);
            Send(a,2,2);
            if(r.ActiveSquads!=6 || r.Remaining!=0 || a.roads[0].gameObject.activeSelf)
                throw new System.Exception("Deployment during combat failed");
            Debug.Log($"RUSH simultaneous={r.ActiveSquads} soldiers={a.Alive}");
            return;
        }
        if(r.State==Turn.Active) return;
        if(r.State!=Turn.Won) throw new System.Exception("Unexpected defeat");
        if(r.Finished)
        {
            if(a.fortress.towers[2].sprite.texture!=a.fortress.ruins) return;
            Capture("ArmyVictory");
            Debug.Log($"RUSH victory loot={r.Loot} recruited={a.Recruited} shots={a.Shots}");
            if(r.State!=Turn.Won || !battle || a.Recruited!=4 || r.Loot!=66) throw new System.Exception("Unexpected siege outcome");
            Click(a.twice);
            Click(a.upgrade);
            var save=JsonUtility.FromJson<Progress>(PlayerPrefs.GetString("ArmyRush.smoke"));
            if(save.gold!=102 || save.stage!=2 || save.power!=1) throw new System.Exception("Invalid reward "+JsonUtility.ToJson(save));
            reloading=true;
            Click(a.next);
            return;
        }
    }

    static void Send(ArmyController a,int role,int lane)
    {
        int before=a.Alive;
        Click(a.deck[role]);
        Click(a.roads[lane]);
        if(a.Alive!=before+3) throw new System.Exception("Deployment failed");
        sent++;
    }
}
