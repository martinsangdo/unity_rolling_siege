using UnityEngine;
using UnityEngine.UI;

namespace RollingSiege
{
    public sealed partial class SiegeHud
    {
        RectTransform picker;
        Transform overlay,runMenu,preferences,confirm;
        Button audioButton,shakeButton,returnButton;
        readonly Button[] sensitivity=new Button[3];
        Text question,decision;
        bool restarting;

        void BuildMenu()
        {
            var dim=Panel(root,0,0,3200,2000,new Color(0,.04f,.1f,.78f));
            dim.raycastTarget=true;
            overlay=dim.transform;
            runMenu=Panel(overlay,0,0,1360,630,Ink).transform;
            Panel(runMenu,0,312,1360,6,Gold);
            Label(runMenu,"PAUSED",-425,221,450,72,48,Gold);
            Button(runMenu,"RESUME",-425,111,398,82,Gold,game.Resume);
            Button(runMenu,"SETTINGS",-425,12,398,76,Blue,()=>ShowSettings(true));
            Button(runMenu,"RESTART",-425,-83,398,76,Blue,()=>Confirm(true));
            Button(runMenu,"RETURN TO GARAGE",-425,-178,398,76,Blue,()=>Confirm(false));
            Panel(runMenu,-179,0,2,506,Blue);
            Label(runMenu,"CHANGE EQUIPMENT",220,242,790,60,32,Gold);
            Label(runMenu,"Tap a card to equip it. Your upgrades stay with you.",220,-248,800,52,22,Mint);

            preferences=Panel(overlay,0,0,850,610,Ink).transform;
            Panel(preferences,0,302,850,6,Gold);
            Label(preferences,"SETTINGS",0,235,780,60,42,Gold);
            audioButton=Button(preferences,"Sound",0,140,710,74,Blue,game.SoundToggle);
            shakeButton=Button(preferences,"Screen shake",0,50,710,74,Blue,game.ToggleShake);
            Label(preferences,"DRAG SENSITIVITY",0,-37,730,45,23,Mint);
            string[] names={"Gentle","Normal","Fast"};
            for(int i=0;i<3;i++)
            {
                int choice=i;
                sensitivity[i]=Button(preferences,names[i],(i-1)*242,-100,225,70,Blue,()=>game.SetDrag(choice));
            }
            returnButton=Button(preferences,"BACK",0,-213,710,78,Gold,()=>{
                if(Run.State==Phase.Camp) game.Resume(); else ShowSettings(false);
            });

            confirm=Panel(overlay,0,0,890,345,Ink).transform;
            question=Label(confirm,"Confirm",0,91,840,74,37,Gold);
            decision=Label(confirm,"End run",0,6,850,72,23,Color.white);
            Button(confirm,"CANCEL",-201,-97,364,76,Blue,()=>ShowSettings(false));
            Button(confirm,"END RUN",201,-97,364,76,Gold,()=>game.LeaveRun(restarting));
            overlay.gameObject.SetActive(false);
        }

        void Confirm(bool restart)
        {
            restarting=restart;
            question.text=restart?"Restart from the beginning?":"Return to the garage?";
            decision.text=$"Bank {Run.Loot} gold and end this run? Run upgrades will be lost.";
            runMenu.gameObject.SetActive(false);
            confirm.gameObject.SetActive(true);
        }

        void ShowSettings(bool show)
        {
            runMenu.gameObject.SetActive(!show);
            preferences.gameObject.SetActive(show);
            confirm.gameObject.SetActive(false);
        }

        void RefreshMenu(bool home)
        {
            sound.gameObject.SetActive(!Run.Finished);
            sound.GetComponentInChildren<Text>(true).text=home?"Settings":"MENU";
            bool movePicker=game.MenuOpen && !home;
            var parent=movePicker?runMenu:camp;
            if(picker.parent!=parent)
            {
                picker.SetParent(parent,false);
                picker.anchoredPosition=movePicker?new Vector2(-145,-102):Vector2.zero;
            }
            if(game.MenuOpen && !overlay.gameObject.activeSelf) ShowSettings(home);
            overlay.gameObject.SetActive(game.MenuOpen);
            if(!game.MenuOpen) return;
            audioButton.GetComponentInChildren<Text>(true).text=game.Muted?"Sound off":"Sound on";
            shakeButton.GetComponentInChildren<Text>(true).text=game.ShakeEnabled?"Screen shake on":"Screen shake off";
            for(int i=0;i<3;i++)
            {
                sensitivity[i].image.color=i==game.DragMode?Gold:Blue;
                sensitivity[i].GetComponentInChildren<Text>(true).color=i==game.DragMode?Ink:Color.white;
            }
        }
    }
}
