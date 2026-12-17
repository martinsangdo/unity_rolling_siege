using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadArt
    {
        const int WaterWidth=240, WaterHeight=51, WaterFrames=16;
        readonly Sprite[] current=new Sprite[WaterFrames];
        readonly SpriteRenderer[] crossings=new SpriteRenderer[2];
        Texture2D waterAtlas;

        void BuildWater()
        {
            waterAtlas=new Texture2D(WaterWidth,WaterHeight*WaterFrames,TextureFormat.RGBA32,false)
                {name="River current",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            waterAtlas.SetPixels32(RiverPixels());
            waterAtlas.Apply(false,true);
            for(int i=0;i<WaterFrames;i++)
                current[i]=Cut(waterAtlas,0,(WaterFrames-1-i)*WaterHeight,WaterWidth,WaterHeight);
        }

        // One tile spans 12 metres, so the current lines up across 60-metre sections.
        static Color32[] RiverPixels()
        {
            Color32[] shades={
                new(32,103,158,255),new(38,121,174,255),new(42,138,187,255),
                new(49,155,196,255),new(61,176,201,255),new(93,198,207,255),
                new(144,222,220,255),new(207,246,237,255)
            };
            var pixels=new Color32[WaterWidth*WaterHeight*WaterFrames];
            const float cycle=2*Mathf.PI;
            for(int f=0;f<WaterFrames;f++)
            {
                float phase=f*cycle/WaterFrames;
                int start=f*WaterWidth*WaterHeight;
                for(int x=0;x<WaterWidth;x++)
                {
                    float u=x*cycle/WaterWidth;
                    float channel=4*Mathf.Sin(2*u)+2*Mathf.Sin(5*u);
                    for(int y=0;y<WaterHeight;y++)
                    {
                        int edge=Mathf.Min(y,WaterHeight-1-y);
                        float wave=Mathf.Sin(6*u+y*.7f-phase)+.55f*Mathf.Sin(13*u-y*.5f+phase);
                        float depth=edge+channel*(25-y)*edge/156f+wave;
                        int tone=depth<3?5:depth<6?4:depth<11?3:depth<17?2:depth<23?1:0;
                        if(edge<3 && wave>.35f) tone=edge==1?7:6;
                        pixels[start+y*WaterWidth+x]=shades[tone];
                    }
                }
                // Short glints drift downstream and fade before looping.
                var random=new System.Random(713);
                for(int i=0;i<76;i++)
                {
                    int x=random.Next(WaterWidth), y=random.Next(3,WaterHeight-3);
                    int age=(random.Next(WaterFrames)+f)%WaterFrames;
                    float light=Mathf.Sin(age*cycle/2/WaterFrames);
                    int length=Mathf.RoundToInt(light*random.Next(3,12));
                    for(int j=0;j<length;j++)
                        pixels[start+y*WaterWidth+(x+age+j)%WaterWidth]=shades[light>.9f?7:5];
                }
            }
            return pixels;
        }

        void AnimateWater(float time)
        {
            var frame=current[(int)(time*8)%WaterFrames];
            foreach(var r in crossings) if(r.sprite!=frame) r.sprite=frame;
            foreach(var section in sections)
                foreach(var r in section.waterBands)
                    if(r.sprite!=frame) r.sprite=frame;
        }
    }
}
