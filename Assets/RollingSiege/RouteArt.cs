using System.Collections.Generic;
using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadArt
    {
        internal Sprite pineBlock, rock, rampart;
        internal Sprite[] rangers, miners, guards, sentries, warden, demolition, marshal;
        readonly Transform[] scenery=new Transform[4];
        readonly List<SpriteRenderer> torches=new();
        static Texture2D Sheet(string name)=>Resources.Load<Texture2D>("Routes/"+name);

        void BuildRoutes()
        {
            rangers=Row(Sheet("Archer_Purple"),192,192,8,4);
            sentries=Row(Sheet("Archer_Red"),192,192,8,4);
            miners=Row(Sheet("Pawn_Yellow"),192,192,6,1);
            guards=Row(Sheet("Warrior_Red"),192,192,6,1);
            warden=Row(Sheet("Warrior_Purple"),192,192,6,1);
            demolition=Row(Sheet("TNT_Yellow"),192,192,7,2);
            marshal=Row(Sheet("Warrior_Red"),192,192,6,2);
            pineBlock=Cut(trees,0,0,192,192);
            rock=Cut(Sheet("Boulder"),12,15,44,34);
            var cliff=Sheet("Tilemap_Elevation");
            rampart=Cut(cliff,64,184,64,64);
            var paving=Cut(cliff,64,64,64,64);
            var grass=Cut(terrain,64,64,64,64);
            var stream=Cut(water,0,0,64,64);
            var fern=Cut(Sheet("Fern"),22,23,22,23);
            var mushroom=Cut(Sheet("Mushroom"),14,12,38,37);
            var mine=Cut(Sheet("GoldMine_Active"),0,0,192,128);
            var skull=Cut(Sheet("Skull"),7,3,52,101);
            var towerRed=Cut(Sheet("Tower_Red"),0,0,128,256);
            var palace=Cut(Sheet("Castle_Red"),0,0,320,256);

            for(int i=1;i<=3;i++)
            {
                var root=scenery[i]=new GameObject(((Route)i).ToString()).transform;
                root.SetParent(transform,false);
                root.gameObject.SetActive(false);
            }
            // Repeat props every 24 units. Continuous strips span both copies.
            var grove=scenery[(int)Route.Grove];
            var mines=scenery[(int)Route.Mines];
            var city=scenery[(int)Route.Citadel];
            void Band(Transform root,Sprite tile,float y,float h,int order,Color tint)
            {
                if(tile==blank){ Draw("Trim",blank,12,y,52,h,order,root).color=tint; return; }
                var r=Draw("Ground",tile,12,y,1,1,order,root);
                r.drawMode=SpriteDrawMode.Tiled;
                r.transform.localScale=Vector3.one*1.875f;
                r.size=new Vector2(28,h/1.875f);
                r.color=tint;
            }
            Band(grove,grass,0,14,-39,new Color(.84f,1,.82f));
            Band(mines,paving,0,14,-39,new Color(.66f,.43f,.32f));
            Band(city,paving,0,14,-39,new Color(.91f,.93f,1));
            Band(city,blank,0,2.5f,-38,new Color(.64f,.12f,.18f));
            for(int side=-1;side<=1;side+=2)
            {
                Band(grove,stream,side*5.2f,3,-38,Color.white);
                Band(grove,grass,side*.59f,.28f,-38,new Color(.75f,.89f,.62f));
                Band(mines,rampart,side*4.6f,2,-38,new Color(.63f,.45f,.39f));
                Band(mines,blank,side*.68f,.16f,-35,new Color(.24f,.19f,.18f));
                Band(mines,blank,side*.68f+.04f,.08f,-34,new Color(.76f,.73f,.69f));
                Band(city,blank,side*1.12f,.08f,-37,new Color(1,.78f,.29f));
                Band(city,rampart,side*4.43f,1.42f,-36,Color.white);
                for(int j=0;j<24;j++)
                {
                    float x=-12+2*j+(side>0?1:0);
                    float y=side*(4.12f+.23f*Mathf.Sin(j%12*8));
                    Draw("Canopy",pineBlock,x,y,3.4f,3.4f,-32+j%2,grove);
                    Draw("Undergrowth",j%3==0?mushroom:fern,x+.83f,side*3.42f,.58f,.55f,-29,grove);
                    Draw("Ore",rock,x,y,1.5f,1.21f,-33,mines);
                    if(j%4==0) Draw("Pit entrance",mine,x,y,4,2.67f,-31,mines);
                    if(j%4==1) Draw("Danger",skull,x,y,.89f,1.73f,-30,mines);
                    if(j%3==0) Draw("Watchtower",towerRed,x,y,1.92f,3.84f,-30,city);
                    if(j%6==1) Draw("Stronghold",palace,x+1,y+.38f*side,5,4,-31,city);
                    if(j%3==2) torches.Add(Draw("Beacon",flame[0],x,side*3.77f,1.65f,1.65f,-27,city));
                }
            }
            for(int j=0;j<48;j++)
            {
                float x=j-12;
                Draw("Sleeper",deck,x,0,1.98f,.38f,-36,mines).transform.localRotation=Quaternion.Euler(0,0,90);
                if(j%3==0)
                {
                    var inlay=Draw("Inlay",blank,x,0,.38f,.38f,-36,city);
                    inlay.color=new Color(.84f,.42f,.23f);
                    inlay.transform.localRotation=Quaternion.Euler(0,0,45);
                }
            }
        }

        void ScrollRoute(Route path,float distance,float time)
        {
            for(int i=1;i<scenery.Length;i++)
            {
                var root=scenery[i];
                bool active=i==(int)path;
                if(root.gameObject.activeSelf!=active) root.gameObject.SetActive(active);
                if(active) root.localPosition=Vector3.left*Mathf.Repeat(distance,24);
            }
            if(path==Route.Citadel)
                foreach(var r in torches) r.sprite=flame[(int)(time*10)%flame.Length];
        }
    }
}
