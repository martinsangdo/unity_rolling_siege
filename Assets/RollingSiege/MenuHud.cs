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
        bool restarting,resetting;
        Transform levels;
        int page;
        Text pageLabel;
        readonly Button[] destinations=new Button[5];

        void BrowseLevels(int index)
        {
            if(Run.Finished) game.Camp();
            if(!game.MenuOpen) game.OpenMenu();
            preferences.gameObject.SetActive(false);
            Page(index);
            levels.gameObject.SetActive(true);
        }

        void Page(int index)
        {
            int pages=Campaign.Levels.Length/destinations.Length;
            page=(index+pages)%pages;
            pageLabel.text=$"LEVELS  {page*5+1:00} – {page*5+5:00}    /    50";
            for(int i=0;i<5;i++)
            {
                int level=page*5+i;
                var entry=Campaign.Levels[level];
                destinations[i].GetComponentInChildren<Text>(true).text=
                    $"{level+1:00}    {entry.title.ToUpperInvariant()}      •      {entry.boss}";
            }
        }
        Button accept;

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

            preferences=Panel(overlay,0,0,850,730,Ink).transform;
            Panel(preferences,0,362,850,6,Gold);
            Label(preferences,"SETTINGS",0,302,780,60,42,Gold);
            audioButton=Button(preferences,"Sound",0,212,710,74,Blue,game.SoundToggle);
            shakeButton=Button(preferences,"Screen shake",0,122,710,74,Blue,game.ToggleShake);
            Label(preferences,"DRAG SENSITIVITY",0,38,730,45,23,Mint);
            string[] names={"Gentle","Normal","Fast"};
            for(int i=0;i<3;i++)
            {
                int choice=i;
                sensitivity[i]=Button(preferences,names[i],(i-1)*242,-26,225,70,Blue,()=>game.SetDrag(choice));
            }
            Button(preferences,"REPLAY LEVEL",-183,-135,344,76,Blue,()=>BrowseLevels((Run.State==Phase.Camp?Run.Garage.NextLevel:Run.Level)/SiegeRun.Legs));
            Button(preferences,"RESET GAME",183,-135,344,76,new Color32(166,53,59,255),()=>{
                resetting=true;
                question.text="Reset game progress?";
                decision.text="Erase campaign progress, gold, upgrades, wins and equipment?";
                accept.GetComponentInChildren<Text>(true).text="RESET GAME";
                preferences.gameObject.SetActive(false);
                confirm.gameObject.SetActive(true);
            });
            levels=Panel(overlay,0,0,1210,790,Ink).transform;
            pageLabel=Label(levels,"Level range",0,322,724,68,36,Gold);
            Button(levels,"PREVIOUS",-465,322,206,68,Blue,()=>Page(page-1));
            Button(levels,"NEXT",465,322,206,68,Blue,()=>Page(page+1));
            Label(levels,"Replay with garage equipment. Your campaign checkpoint stays saved.",0,248,1100,44,23,Color.white);
            for(int i=0;i<5;i++)
            {
                int slot=i;
                destinations[i]=Button(levels,"Level "+i,0,187-i*74,1100,64,Blue,
                    ()=>game.Replay(page*5+slot,Route.Approach));
            }
            Button(levels,"FORTRESS",138,-187,260,64,Blue,()=>game.Replay(-1,Route.Approach));
            for(int i=1;i<=3;i++)
            {
                Route route=(Route)i;
                int shortcut=i==1?1:i==2?6:49;
                Button(levels,routes[i],(i==3?414:i==1?-414:-138),-187,260,64,Blue,()=>game.Replay(shortcut,route));
            }
            Button(levels,"BACK TO SETTINGS",0,-309,570,72,Gold,()=>ShowSettings(true));
            returnButton=Button(preferences,"BACK",0,-261,710,78,Gold,()=>{
                if(Run.State==Phase.Camp) game.Resume(); else ShowSettings(false);
            });

            confirm=Panel(overlay,0,0,890,345,Ink).transform;
            question=Label(confirm,"Confirm",0,91,840,74,37,Gold);
            decision=Label(confirm,"End run",0,6,850,72,23,Color.white);
            Button(confirm,"CANCEL",-201,-97,364,76,Blue,()=>ShowSettings(resetting));
            accept=Button(confirm,"END RUN",201,-97,364,76,Gold,()=>{
                if(resetting) game.ResetProgress(); else game.LeaveRun(restarting);
            });
            overlay.gameObject.SetActive(false);
        }

        void Confirm(bool restart)
        {
            resetting=false;
            accept.GetComponentInChildren<Text>(true).text="END RUN";
            restarting=restart;
            question.text=restart?"Load campaign checkpoint?":"Return to the garage?";
            decision.text=$"Bank {Run.Unbanked} gold? Your last campaign checkpoint stays saved.";
            runMenu.gameObject.SetActive(false);
            confirm.gameObject.SetActive(true);
        }

        void ShowSettings(bool show)
        {
            levels.gameObject.SetActive(false);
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
