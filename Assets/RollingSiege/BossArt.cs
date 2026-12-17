using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadArt
    {
        // Atlases are packed bottom-up in seven columns: attack, breathing, run.
        internal sealed class Boss
        {
            readonly Sprite[] frames;
            readonly Campaign level;
            readonly Texture2D sheet;
            internal Boss(Campaign level)
            {
                this.level=level;
                sheet=Sheet(level.atlas);
                frames=new Sprite[level.attack+level.idle+level.run];
                float width=sheet.width/7f;
                for(int j=0;j<frames.Length;j++)
                {
                    var rect=new Rect(j%7*width,j/7*width,width,width);
                    frames[j]=Sprite.Create(sheet,rect,new Vector2(.5f,level.pivot),
                        level.density*width/level.size,0,SpriteMeshType.FullRect);
                }
            }

            internal Sprite Frame(float age,float cycle,bool retreat,float duration,int round,float windup)
            {
                if(level.atlas=="ElderOak")
                {
                    // Retiming each swing keeps its impact on the lane bomb release.
                    int clip=round%3;
                    int impact=clip==0?15:clip==1?9:12;
                    int count=level.attack/3;
                    if(cycle>=duration) return frames[level.attack+(int)(age*8.4f)%level.idle];
                    float frame=cycle<windup ? impact*cycle/windup
                        : impact+(count-impact)*(cycle-windup)/(duration-windup);
                    return frames[clip*count+Mathf.Min(count-1,(int)frame)];
                }
                if(retreat) return frames[level.attack+level.idle+(int)(age*12)%level.run];
                int index=(int)(cycle*Mathf.Max(18,level.attack/duration));
                return frames[index<level.attack?index:level.attack+(int)(age*12)%level.idle];
            }

            internal void Release()
            {
                foreach(var frame in frames) Destroy(frame);
                Resources.UnloadAsset(sheet);
            }
        }

        int loaded=-1;
        internal Boss boss;
        internal void LoadBoss(int index)
        {
            if(loaded==index) return;
            boss?.Release();
            boss=new Boss(Campaign.Levels[index]);
            loaded=index;
        }

        internal SpriteRenderer contact;
        void BuildBosses()
        {
            var tex=new Texture2D(112,28,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            for(int y=0;y<28;y++)
                for(int x=0;x<112;x++)
                {
                    float d=Mathf.Pow((x-55.5f)/56,2)+Mathf.Pow((y-13.5f)/14,2);
                    tex.SetPixel(x,y,new Color(.07f,.08f,.17f,d<.45f?.42f:d<.8f?.3f:.16f*Mathf.Clamp01((1-d)*5)));
                }
            tex.Apply(false,true);
            var oval=Sprite.Create(tex,new Rect(0,0,112,28),Vector2.one*.5f,45);
            contact=Draw("Boss shadow",oval,0,0,2.48f,.62f,2);
            contact.enabled=false;
        }
    }
}
