using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
static class SiegeSmoke
{
    const string Flag="SiegeSmoke";
    static int count;
    static bool captured;
    static double limit;
    static RenderTexture target;

    public static void Run()
    {
        PlayerPrefs.DeleteKey("BumperBastion.smoke");
        EditorSceneManager.OpenScene("Assets/Scenes/Siege.unity");
        SessionState.SetBool(Flag,true);
        EditorApplication.EnterPlaymode();
    }

    static SiegeSmoke()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Flag,false)) return;
            SessionState.SetBool(Flag,false);
            limit=EditorApplication.timeSinceStartup+75;
            EditorApplication.update+=Tick;
        };
    }

    static void Tick()
    {
        if (EditorApplication.timeSinceStartup>limit) { EditorApplication.Exit(2); return; }
        if (Time.frameCount<5) return;
        var g=Object.FindAnyObjectByType<GameManager>();
        var launcher=Object.FindAnyObjectByType<LauncherController>();
        if (!target)
        {
            target=new RenderTexture(450,800,24);
            launcher.view.targetTexture=target;
            return;
        }
        if (!captured)
        {
            if(Time.frameCount<15) return;
            RenderTexture.active=target;
            var t=new Texture2D(450,800,TextureFormat.RGB24,false);
            t.ReadPixels(new Rect(0,0,450,800),0,0);
            RenderTexture.active=null;
            System.IO.File.WriteAllBytes("Library/SiegePreview.png",t.EncodeToPNG());
            captured=true;
            Time.timeScale=4;
        }
        if (g.Run.State==Phase.Falling) return;
        Debug.Log($"SMOKE {count} {g.Run.State} HP={g.Run.HP} loot={g.Run.Loot}");
        if (g.Run.State==Phase.Offer) {g.extra.onClick.Invoke();return;}
        if (!g.Ready)
        {
            if (g.Run.CanDouble) g.twice.onClick.Invoke();
            Debug.Log("SMOKE COMPLETE");
            EditorApplication.Exit(count>=3 && g.Run.HP<g.Run.maxHP?0:1);
            return;
        }
        g.deck[count%3].onClick.Invoke();
        float angle=new float[]{35,-35,21,-21,0,10,0,0}[count++];
        var aim=typeof(LauncherController).GetMethod("Aim",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
        aim.Invoke(launcher,new object[]{new Vector2(Mathf.Tan(angle*Mathf.Deg2Rad)*100,-100),true});
    }
}
