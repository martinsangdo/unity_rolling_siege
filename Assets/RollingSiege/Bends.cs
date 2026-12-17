using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadArt
    {
        static bool HasMedian(int level,float start)=>start+34<=Campaign.Length(level)-SiegeRun.ForkEnd-32;

        // Both steering and terrain sample the same coordinate from the fork.
        internal static float Bend(int i,float x,int level)
        {
            float straight=Campaign.Length(level)-SiegeRun.ForkEnd-32;
            float fade=Mathf.SmoothStep(0,1,x/6)*Mathf.SmoothStep(1,0,(x-straight)/9);
            if(RoadEvents.Junction(x,Campaign.Length(level)))
            {
                float localFork=x-Mathf.Round(x/RoadEvents.ForkSpacing)*RoadEvents.ForkSpacing;
                fade*=Mathf.SmoothStep(1,0,(localFork+30)/10)+Mathf.SmoothStep(0,1,localFork/9);
            }
            if(fade<=0) return 0;
            int variant=level%5;
            float phase=level/5*.57f;
            // Vary the turn spacing continuously across section boundaries.
            float u=x*(.19f+.023f*variant)+phase;
            u+=.85f*Mathf.Sin(.082f*x+phase+variant);
            float y;
            switch(variant)
            {
                case 0: y=Mathf.Sin(u)+.18f*Mathf.Sin(2*u); break;
                case 1: y=Mathf.Clamp((Mathf.PingPong(u,4)-2)*.85f,-1,1); break;
                case 2: y=.66f*Mathf.Sin(u)+.39f*Mathf.Sin(u*1.6f); break;
                case 3: y=Mathf.Sin(u+.75f*Mathf.Sin(x*.12f)); break;
                default: y=Mathf.Clamp(1.38f*Mathf.Sin(u),-1,1); break;
            }
            // Broad meanders, switchbacks and alternating straightaways.
            float stretch=.5f+.5f*Mathf.Cos(x*.105f+phase);
            if(variant==1) y*=.45f+.55f*stretch;
            if(variant==3) y=Mathf.Lerp(y,Mathf.Sin(u*.5f),stretch);
            if(i==0) return fade*1.88f*y;
            if(i==1) return fade*1.83f*Mathf.Clamp(.52f*y+.48f*(Mathf.PingPong(u+2,4)-2),-1,1);
            float local=Mathf.Repeat(x,SectionLength);
            if(!HasMedian(level,x-local)) return 0;
            float split=Mathf.SmoothStep(0,1,(local-1)/9)*Mathf.SmoothStep(1,0,(local-24)/10);
            return fade*split*(2.04f+.32f*y);
        }

        internal static float Angle(int i,float x,int level) =>
            Mathf.Atan((Bend(i,x+1,level)-Bend(i,x-1,level))*.5f)*Mathf.Rad2Deg;

        static Color32 C(int r,int g,int b)=>new Color32((byte)r,(byte)g,(byte)b,255);

        static Color32 Surface(int i,float d,int x,int y)
        {
            if(i==0)
            {
                d+=.04f*Mathf.Sin(x/5f)+.035f*Mathf.Sin(x/2f);
                if(d>1.42f) return default;
                int v=(int)(Mathf.PerlinNoise(x*.088f,y*.12f)*5)*6;
                if(d>1.34f) return C(145,154,64);
                if(d>1.24f) return C(190,161,83);
                return Mathf.Abs(d-.62f)<.12f?C(221+v,180+v,101+v):C(207+v,165+v,90+v);
            }
            if(i==1)
            {
                float r=Mathf.Abs(d-.68f);
                if(r>.094f) return default;
                return r>.058f?C(47,36,37):d>.68f?C(255,221,161):C(155,126,100);
            }
            if(d>1.25f) return default;
            return d>1.2f?C(94,29,48):d>1.12f?C(255,198,80):d>1?C(213,50,56):C(164,29,48);
        }

        Sprite Ribbon(int i,Transform root,int level,int start)
        {
            const int density=24,w=SectionLength*density,h=10*density;
            var t=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            var pixels=new Color32[w*h];
            for(int j=0;j<w;j++)
            {
                float x=start+(float)j/density,y=Bend(i,x,level);
                float scale=Mathf.Cos(Angle(i,x,level)*Mathf.Deg2Rad);
                for(int l=0;l<h;l++)
                {
                    float z=(float)l/density-5;
                    float d=Mathf.Abs((i==2?Mathf.Abs(z):z)-y)*scale;
                    pixels[l*w+j]=Surface(i,d,j+start*density,l);
                }
            }
            t.SetPixels32(pixels);
            t.Apply(false,true);
            var strip=Sprite.Create(t,new Rect(0,0,w,h),Vector2.one*.5f,density,0,SpriteMeshType.FullRect);
            Draw("Route",strip,start+SectionLength/2,0,SectionLength,10,i==1?-35:-37,root).color=roadTints[level/5];
            var rng=new System.Random(33+level+start*19);
            for(int j=Mathf.CeilToInt(start/.78f);j*.78f<start+SectionLength;j++)
            {
                float x=j*.78f,y=Bend(i,x,level);
                if(i==1)
                    Draw("Tie",deck,x,y,2.12f,.36f,-36,root).transform.localRotation=Quaternion.Euler(0,0,90+Angle(i,x,level));
                if(i==2 && j%3==0)
                    for(int side=1;side>=-1;side-=2)
                    {
                        if(side<0 && y<.3f) continue;
                        var r=Draw("Diamond",blank,x,y*side,.32f,.32f,-36,root);
                        r.color=new Color(.96f,.49f,.22f);
                        r.transform.localRotation=Quaternion.Euler(0,0,45+side*Angle(i,x,level));
                    }
                if(i==0)
                {
                    float offset=(float)rng.NextDouble()*2-1;
                    Draw("Pebble",blank,x,y+offset,.14f,.07f,-35,root).color=new Color(.77f,.56f,.27f);
                }
            }
            return strip;
        }
    }
}
