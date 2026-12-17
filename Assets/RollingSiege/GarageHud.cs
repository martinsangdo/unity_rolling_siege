using UnityEngine;
using UnityEngine.UI;

namespace RollingSiege
{
    public sealed partial class SiegeHud
    {
        readonly Button[] options=new Button[12];
        readonly Text[] traits=new Text[3];
        Button demo,launch,advance;
        Text chapterStatus;
        static readonly string[] optionNames={
            "Royal","Iron","Forest","Goblin","Knight","Archer","Monk","Goblin","Standard","Fire","Ice","Explosive"};
        static readonly string[] bonuses={
            "Bolts pass through one target","30 extra hull","20% shorter reload","Blast on every hit",
            "Blocks up to 2 damage per hit","15% shorter reload","Restores 2 hull every 6 seconds","+1 blast damage and explosive hits",
            "+1 direct damage","Burns for 3 damage over time","Slows moving troops for 2.5 seconds","Wide blast on impact"};
        void BuildGarage()
        {
            camp=Panel(root,0,0,1600,900,Color.clear).transform;
            Panel(camp,365,0,806,642,Ink);
            Panel(camp,365,318,806,6,Gold);
            Panel(camp,-420,250,560,132,Ink);
            Panel(camp,-420,314,560,5,Gold);
            Label(camp,"Rolling Siege: Ballista Rush",-420,266,550,70,38,Gold);

            chapterStatus=Label(camp,"CUSTOMIZATION GARAGE",-420,211,520,48,21,Color.white);
            demo=Button(camp,"TEST FIRE",-420,-196,280,60,Blue,game.TestFire);
            Panel(camp,-420,-287,684,93,Ink);
            Label(camp,"Drag to dodge   •   Tap to fire   •   Hold to charge\nRelease at full charge for a piercing bolt",-420,-287,672,88,22,Color.white);
            picker=Panel(camp,0,0,1600,900,Color.clear).rectTransform;
            string[] titles={"MACHINE","COMMANDER","AMMO"};
            for(int row=0;row<3;row++)
            {
                float y=292-row*136;
                Label(picker,titles[row],87,y,211,35,21,Gold).alignment=TextAnchor.MiddleLeft;
                traits[row]=Label(picker,"Trait",464,y,566,36,20,Mint);
                traits[row].alignment=TextAnchor.MiddleRight;
                for(int i=0;i<4;i++)
                {
                    int id=row*4+i;
                    var button=options[id]=Button(picker,optionNames[id],87+i*185,y-67,174,96,Blue,()=>game.Select(id));
                    button.name="Loadout "+id;
                    var caption=button.GetComponentInChildren<Text>();
                    caption.fontSize=22;
                    caption.rectTransform.sizeDelta=new Vector2(172,30);
                    caption.rectTransform.anchoredPosition=new Vector2(0,-31);
                    DrawOption(button.transform,id);
                }
            }
            garage=Label(camp,"Garage",365,-121,770,38,21,Gold);
            buy[0]=Button(camp,"BuyHull",181,-171,358,54,Blue,()=>game.Buy(true));
            buy[1]=Button(camp,"BuyAttack",550,-171,358,54,Blue,()=>game.Buy(false));
            Button(camp,"LEVELS",164,-256,330,76,Blue,()=>BrowseLevels(Run.Garage.NextLevel/SiegeRun.Legs));
            launch=Button(camp,"START RUN",540,-256,382,76,Gold,game.StartRun);
        }

        void DrawOption(Transform parent,int id)
        {
            // Keep the artwork non-interactive so the entire tile is a single button.
            void Picture(Sprite sprite,Vector2 center,Vector2 size,Color tint,float angle=0)
            {
                var image=Panel(parent,center.x,center.y+13,size.x,size.y,tint);
                image.sprite=sprite;
                image.rectTransform.localRotation=Quaternion.Euler(0,0,angle);
            }

            if(id<4)
            {
                art.MachineLayers(id,(sprite,center,size,tint,angle)=>
                    Picture(sprite,center*23,size*23,tint,angle));
                return;
            }
            if(id<8)
            {
                float size=id==4?124:id==6?166:148;
                Picture(art.Portrait((Commander)(id-4)),new Vector2(id==6?-7:0,id==4?-4:1),
                    Vector2.one*size,Color.white);
                if(id==6)
                {
                    Picture(art.beam,new Vector2(22,0),new Vector2(6,54),Color.white);
                    Picture(art.blank,new Vector2(22,16),new Vector2(21,6),Gold);
                    Picture(art.coin,new Vector2(22,16),Vector2.one*10,Color.white);
                }
                return;
            }
            var ammo=(Ammo)(id-8);
            Picture(art.missile,new Vector2(-3,-3),new Vector2(100,36),art.BoltTint(ammo),21);
            if(ammo==Ammo.Standard) return;
            var head=art.PayloadSprite(ammo,0);
            Picture(head,new Vector2(34,7),Vector2.one*(ammo==Ammo.Ice?44:58),Color.white);
        }

        void RefreshGarage(Garage g)
        {
            for(int i=0;i<12;i++)
            {
                bool chosen=g.Selection(i/4)==i%4;
                options[i].image.color=chosen?Gold:Blue;
                options[i].GetComponentInChildren<Text>(true).color=chosen?Ink:Color.white;
                if(chosen) traits[i/4].text=bonuses[i];
            }
        }
    }
}
