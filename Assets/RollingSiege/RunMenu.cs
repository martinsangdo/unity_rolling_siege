using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadBattle
    {
        public bool MenuOpen {get;private set;}
        public bool ShakeEnabled {get;private set;}
        public int DragMode {get;private set;}
        float Sensitivity=>DragMode==0?.75f:DragMode==1?1:1.4f;
        int resumeFrame=-1;
        float previousScale;

        void ReadSettings()
        {
            speaker.mute=PlayerPrefs.GetInt(saveKey+".mute",0)!=0;
            ShakeEnabled=PlayerPrefs.GetInt(saveKey+".shake",1)!=0;
            DragMode=Mathf.Clamp(PlayerPrefs.GetInt(saveKey+".drag",1),0,2);
        }

        void SaveSettings()
        {
            PlayerPrefs.SetInt(saveKey+".mute",Muted?1:0);
            PlayerPrefs.SetInt(saveKey+".shake",ShakeEnabled?1:0);
            PlayerPrefs.SetInt(saveKey+".drag",DragMode);
            PlayerPrefs.Save();
        }

        public void ToggleShake(){ ShakeEnabled=!ShakeEnabled; SaveSettings(); hud.Refresh(); }
        public void SetDrag(int mode){ DragMode=mode; SaveSettings(); hud.Refresh(); }

        public void OpenMenu()
        {
            if(MenuOpen || Run.Finished) return;
            ResetInput();
            previousScale=Time.timeScale;
            Time.timeScale=0;
            MenuOpen=true;
            hud.Refresh();
        }

        public void Resume()
        {
            if(!MenuOpen) return;
            ResetInput();
            resumeFrame=Time.frameCount;
            MenuOpen=false;
            Time.timeScale=previousScale;
            hud.Refresh();
        }

        internal void ResetProgress()
        {
            if(!MenuOpen) return;
            Resume();
            PlayerPrefs.DeleteKey(saveKey);
            PlayerPrefs.Save();
            Camp();
        }

        internal void Replay(int level,Route route)
        {
            if(!MenuOpen || level< -1 || level>=Campaign.Levels.Length) return;
            if(Run.State==Phase.Camp) Resume(); else LeaveRun(false);
            int stage=level<0?SiegeRun.Legs:level%SiegeRun.Legs;
            Run.firstLevel=level<0?0:level-stage;
            Run.StartAt(stage,route);
            road=Run.Distance;
            spawn=road+3;
            ResetPreview();
            ClearField();
            if(Run.State==Phase.Fortress) BeginFortress();
            hud.Refresh();
        }

        public void LeaveRun(bool restart)
        {
            if(!MenuOpen || Run.State==Phase.Camp) return;
            Resume();
            Run.Garage.gold+=Run.Loot;
            Save();
            Camp();
            if(restart) StartRun();
        }
    }
}
