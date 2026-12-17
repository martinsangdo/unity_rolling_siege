using System.Collections.Generic;
using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadArt
    {
        internal Sprite pineBlock, rock, rampart;
        internal Sprite[] rangers, miners, guards, sentries;
        Transform scenery;
        Sprite paving,grass,fern,mushroom,mine,skull,towerRed,palace;
        int map=-1;
        Route activePath;
        static readonly Color32[] roadTints={
            new(255,255,255,255),new(246,218,191,255),new(221,244,255,255),new(255,233,184,255),
            new(208,234,186,255),new(250,169,135,255),new(242,211,255,255),new(201,201,234,255),
            new(240,246,255,255),new(255,242,210,255)};
        static readonly Color32[] ground={
            new(221,255,208,255),new(168,112,86,255),new(216,236,255,255),new(255,202,131,255),
            new(131,192,160,255),new(126,76,82,255),new(172,137,212,255),new(104,112,149,255),
            new(180,210,253,255),new(230,238,255,255)};
        const int SectionLength=RoadEvents.Section;
        sealed class Section
        {
            internal int index;
            internal Transform root;
            internal Sprite strip;
            internal readonly RoadObstacles cover=new();
            internal readonly List<(SpriteRenderer renderer,Sprite species,Vector3 origin)> wildlife=new();
            internal readonly List<SpriteRenderer> waterBands=new();
            internal readonly List<SpriteRenderer> torches=new();
        }
        readonly List<Section> sections=new();
        int firstSection=-1,lastSection=-1;
        static Texture2D Sheet(string name)=>Resources.Load<Texture2D>("Routes/"+name);

        void BuildRoutes()
        {
            rangers=Row(Sheet("Archer_Purple"),192,192,8,4);
            sentries=Row(Sheet("Archer_Red"),192,192,8,4);
            miners=Row(Sheet("Pawn_Yellow"),192,192,6,1);
            guards=Row(Sheet("Warrior_Red"),192,192,6,1);
            BuildBosses();
            pineBlock=Cut(trees,0,0,192,192);
            rock=Cut(Sheet("Boulder"),12,15,44,34);
            var cliff=Sheet("Tilemap_Elevation");
            rampart=Cut(cliff,64,184,64,64);
            paving=Cut(cliff,64,64,64,64);
            grass=Cut(terrain,64,64,64,64);
            fern=Cut(Sheet("Fern"),22,23,22,23);
            mushroom=Cut(Sheet("Mushroom"),14,12,38,37);
            mine=Cut(Sheet("GoldMine_Active"),0,0,192,128);
            skull=Cut(Sheet("Skull"),7,3,52,101);
            towerRed=Cut(Sheet("Tower_Red"),0,0,128,256);
            palace=Cut(Sheet("Castle_Red"),0,0,320,256);

        }

        readonly RoadObstacles approachCover=new(),routeCover=new();

        internal RoadObstacles Cover(SiegeRun run)
        {
            if(run.Path==Route.Approach) return approachCover;
            if(map!=run.Level || activePath!=run.Path || !scenery)
            {
                ClearMap();
                map=run.Level;
                activePath=run.Path;
                scenery=new GameObject(Campaign.Levels[map].title).transform;
                scenery.SetParent(transform,false);
            }

            // Keep the camera and the entire projectile range inside generated terrain.
            float x=run.LegDistance-SiegeRun.ForkEnd;
            int first=Mathf.Max(0,Mathf.FloorToInt((x+SectionLength/2-26)/SectionLength));
            int last=Mathf.Max(first,Mathf.FloorToInt((x+SectionLength/2+26)/SectionLength));
            if(first==firstSection && last==lastSection) return routeCover;
            for(int i=sections.Count-1;i>=0;i--)
                if(sections[i].index<first || sections[i].index>last) RemoveSection(i);
            for(int i=first;i<=last;i++)
                if(i<firstSection || i>lastSection) sections.Add(BuildSection(map,activePath,i));
            firstSection=first;
            lastSection=last;
            routeCover.Clear();
            foreach(var section in sections) routeCover.Append(section.cover);
            return routeCover;
        }

        void RemoveSection(int index)
        {
            var section=sections[index];
            section.root.gameObject.SetActive(false);
            Destroy(section.root.gameObject);
            Destroy(section.strip.texture);
            Destroy(section.strip);
            sections.RemoveAt(index);
        }

        void ClearMap()
        {
            while(sections.Count>0) RemoveSection(sections.Count-1);
            firstSection=lastSection=-1;
            if(scenery)
            {
                scenery.gameObject.SetActive(false);
                Destroy(scenery.gameObject);
                scenery=null;
            }
            routeCover.Clear();
        }

        // Sample at the ribbon texture's pixel spacing, including the sloped road edges.
        static bool ClearBank(int style,int level,int side,float x,float width,float innerEdge)
        {
            float radius=style==0?1.495f:style==1?1.06f:1.25f;
            int reach=Mathf.CeilToInt(width*12)+1;
            for(int k=-reach;k<=reach;k++)
            {
                float u=x+k/24f;
                float center=Bend(style,u,level)*(style==2?1:side);
                float edge=center+radius/Mathf.Cos(Angle(style,u,level)*Mathf.Deg2Rad);
                if(edge+.05f>=innerEdge) return false;
            }
            return true;
        }

        Section BuildSection(int level,Route path,int index)
        {
            var root=new GameObject("Section "+index).transform;
            root.SetParent(scenery,false);
            var section=new Section{index=index,root=root};
            int centerX=index*SectionLength;
            int start=centerX-SectionLength/2;
            int region=level/5,style=(int)path-1;
            var rng=new System.Random(level*997+style+index*7919);
            void Band(Sprite tile,float y,float h,int order,Color tint)
            {
                var r=Draw("Ground",tile,centerX,y,1,1,order,root);
                r.drawMode=SpriteDrawMode.Tiled;
                float scale=1.875f;
                if(tile==current[0])
                {
                    section.waterBands.Add(r);
                    scale=h/tile.bounds.size.y;
                }
                r.transform.localScale=Vector3.one*scale;
                r.size=new Vector2(SectionLength/scale,h/scale);
                r.color=tint;
            }
            bool green=region==0 || region==4;
            const float bankCenter=4.95f,bankWidth=2.55f;
            bool river=green || region==6 || region==8;
            Color tint=Color.Lerp(ground[region],roadTints[region],.028f*(level%5));
            Band(green?grass:paving,0,14,-39,tint);
            bool HasWater(int sectionIndex,int side)=>river ||
                (region!=9 && (sectionIndex+level+(side>0?1:0))%3==0);
            for(int side=-1;side<=1;side+=2)
            {
                bool wet=HasWater(index,side);
                Color waterTint=region==5?new Color(1,.34f,.13f):roadTints[region];
                Band(wet?current[0]:rampart,side*bankCenter,bankWidth,-38,
                    wet?waterTint:tint);
                for(int j=index*SectionLength/2;j<(index+1)*SectionLength/2;j++)
                {
                    float x=-SectionLength/2+2*j+(side>0?1:0);
                    float y=side*(4.14f+.36f*(float)rng.NextDouble())+Bend(style,x,level)*.26f;
                    if(style==2) y=side*(4.21f+.21f*(float)rng.NextDouble());
                    int pick=rng.Next(10);
                    bool junction=RoadEvents.Junction(x,Campaign.Length(level));
                    bool hazardLane=RoadEvents.EscapeLane(x+SiegeRun.ForkEnd,Campaign.Length(level));
                    void Place(Sprite sprite,float w,float h,Color color,float offset=0)
                    {
                        float center=y+side*offset;
                        if(sprite==rock || sprite==keep || sprite==palace || sprite==towerRed ||
                           sprite==mine || sprite==house || sprite==rubble || sprite==pineBlock ||
                           sprite==oak || sprite==mineral)
                        {
                            // Leave room to enter from either fork and pass both sides of a median.
                            float lane=junction || hazardLane?4.08f:style==2?3.65f:0;
                            // A tree at a section seam can extend into the next inlet.
                            bool nearWater=wet ||
                                (index>0 && x-w/2<start && HasWater(index-1,side)) ||
                                (x+w/2>start+SectionLength && HasWater(index+1,side));
                            if((sprite==oak || sprite==pineBlock) && nearWater)
                            {
                                float shore=bankCenter-bankWidth/2-.15f;
                                if(lane>=shore) return;
                                float scale=Mathf.Min(1,1.85f/w);
                                w*=scale;
                                h*=scale;
                                if(!ClearBank(style,level,side,x,w,shore-h)) return;
                                center=side*(shore-h/2);
                            }
                            else center=side*Mathf.Max(side*center,lane+h/2);
                            section.cover.Add(x,center,w,h);
                        }
                        Draw("Landmark",sprite,x,center,w,h,-32+j%2,root).color=color;
                    }
                    void Wildlife(Sprite species,float center,float w,float h)
                    {
                        var r=Draw("Wildlife",species,x,center,w,h,-32,root);
                        section.wildlife.Add((r,species,r.transform.localPosition));
                    }
                    Color stone=roadTints[region];
                    switch(region)
                    {
                        case 0:
                        case 4:
                        case 6:
                            // Give each bank slot one subject. Ducks stay in the stream.
                            if(region==4 && j%6==level%5) Place(house,2.9f,2.6f,stone);
                            else if(pick==0)
                                Wildlife(duck,side*4.55f,.93f,.66f);
                            else if(pick<=5)
                            {
                                Sprite detail=pick switch
                                {
                                    1=>rabbit, 2=>fox, 3=>region==4?reeds:mushroom,
                                    4=>region==4?fern:flowers, _=>region==6?mineral:flowers
                                };
                                float height=detail==fox?.55f:.6f;
                                float bank=bankCenter-bankWidth/2-height/2-.15f;
                                float width=height*detail.rect.width/detail.rect.height;
                                if(detail==rabbit || detail==fox)
                                {
                                    if(ClearBank(style,level,side,x,width+2*Patrol,bank-height/2-HopHeight))
                                        Wildlife(detail,side*bank,width,height);
                                }
                                else if(ClearBank(style,level,side,x,width,bank-height/2))
                                    Draw("Bank",detail,x,side*bank,width,height,-32,root).flipX=j%2==0;
                            }
                            else
                            {
                                bool broad=pick==6 || pick==7;
                                float size=broad?2.05f:pick==8?2.65f:2.8f;
                                Color leaves=region==6?new Color(.85f,.55f,1):
                                    region==4?new Color(.45f,.74f,.73f):Color.white;
                                Place(broad?oak:pineBlock,size,size,leaves);
                            }
                            break;
                        case 1:
                            if(j%5==level%5) Place(mine,4,2.67f,Color.white);
                            else if(pick<3) Place(mineral,1.24f,1.12f,Color.white);
                            else if(pick==3) Place(skull,.83f,1.64f,stone);
                            else Place(rock,1.65f,1.3f,stone);
                            break;
                        case 2:
                            if(j%7==level%5) Place(keep,3,2.65f,stone);
                            else if(pick==0) Wildlife(rabbit,y,.77f,.72f);
                            else if(pick<3) Place(mineral,1.4f,1.25f,Color.white);
                            else Place(pick<7?pineBlock:rock,3,2.7f,new Color(.65f,.89f,1));
                            break;
                        case 3:
                            if(pick<3) Place(cactus,1.1f,1.45f,Color.white);
                            else if(pick<6) Place(rock,1.55f,1.2f,new Color(1,.69f,.38f));
                            else Place(pick==6?skull:rubble,1.65f,1.75f,stone);
                            break;
                        case 5:
                            if(pick>=8) { Place(mineral,1.6f,1.4f,new Color(1,.36f,.18f)); break; }
                            Place(rock,2.4f,1.9f,new Color(.77f,.4f,.38f));
                            if(pick<5) section.torches.Add(Draw("Vent",flame[0],x,y,2,2,-28,root));
                            break;
                        case 7:
                            if(j%6==level%5) Place(towerRed,1.78f,3.5f,stone);
                            else if(pick<4) Place(grave,1.1f,1.1f,Color.white);
                            else Place(pick<8?rubble:skull,1.55f,1.9f,stone);
                            break;
                        case 8:
                            if(j%5==level%5) Place(keep,4.2f,3.35f,Color.white);
                            else if(pick<3) Place(pennant,1.35f,1.6f,Color.white);
                            else Place(pick<6?house:rock,2,2.05f,stone);
                            break;
                        default:
                            if(j%6==level%5) Place(palace,5,4,Color.white);
                            else if(j%3==level%3) Place(towerRed,1.92f,3.84f,Color.white);
                            else if(pick>=5) Place(pennant,1.35f,1.6f,Color.white);
                            else section.torches.Add(Draw("Beacon",flame[0],x,y,1.65f,1.65f,-27,root));
                            break;
                    }
                }
            }
            section.strip=Ribbon(style,root,level,start);
            if(style==2 && HasMedian(level,centerX))
                for(int j=11;j<=23;j+=3)
                {
                    float width=j==17?3:1.2f;
                    Draw("Median",j==17?palace:towerRed,centerX+j,0,width,2.04f,-28,root).color=roadTints[region];
                    section.cover.Add(centerX+j,0,width,2.04f);
                }
            return section;
        }

        void ScrollRoute(SiegeRun run,float time)
        {
            if(run.Path==Route.Approach)
            {
                if(scenery && scenery.gameObject.activeSelf) scenery.gameObject.SetActive(false);
                return;
            }
            Cover(run);
            if(!scenery.gameObject.activeSelf) scenery.gameObject.SetActive(true);
            scenery.localPosition=Vector3.left*(run.LegDistance-SiegeRun.ForkEnd);
            foreach(var section in sections)
            {
                foreach(var (r,species,origin) in section.wildlife)
                    AnimateAnimal(r,species,origin,time+origin.x*.73f+origin.y);
                foreach(var r in section.torches) r.sprite=flame[(int)(time*10)%flame.Length];
            }
        }
    }
}
