using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadArt
    {
        static readonly Color32 Ink=new(33,25,41,255), Steel=new(87,106,126,255),
            Silver=new(179,201,207,255), Oak=new(166,91,51,255),
            Honey=new(229,157,77,255), Blue=new(44,98,159,255);
        Texture2D frameArt;

        // One point-filtered atlas for the deck, trailer, armour and fittings.
        void BuildFrame()
        {
            frameArt=new Texture2D(256,128,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            var pixels=new Color32[256*128];
            void Rect(int x,int y,int w,int h,Color32 c)
            {
                for(int j=y;j<y+h;j++)
                    for(int i=x;i<x+w;i++) pixels[j*256+i]=c;
            }
            void Bar(int x,int y,int w,int h,Color32 body,Color32 highlight)
            {
                Rect(x,y,w,h,Ink);
                Rect(x+1,y+1,w-2,h-2,body);
                Rect(x+1,y+h-3,w-2,2,highlight);
                Rect(x+1,y+2,1,h-4,highlight);
            }
            void Stud(int x,int y)
            {
                Rect(x-2,y-2,5,5,Ink);
                Rect(x-1,y-1,3,3,Honey);
                Rect(x-1,y,2,2,new Color32(255,228,146,255));
            }
            void Bed(int start,int width)
            {
                Bar(start,0,width,62,Oak,Honey);
                for(int i=0;i<6;i++)
                {
                    int y=6+i*9;
                    Bar(start+2,y,width-4,10,i%2==0?Oak:new Color32(190,112,58,255),Honey);
                    for(int n=0;n<width/12;n++)
                        Rect(start+4+(i*17+n*31)%(width-18),y+2+n%4,4+n%6,1,new Color32(135,70,43,255));
                }
                for(int side=0;side<2;side++)
                {
                    int y=side==0?1:52;
                    Bar(start,y,width,10,Oak,Honey);
                    Bar(start+13,y+2,width-26,6,Blue,Silver);
                    int x=side==0?start+4:start+width-14;
                    Bar(x,2,10,59,Steel,Silver);
                    Stud(x+5,7);
                    Stud(x+5,55);
                }
            }
            Bed(0,112);
            Bed(120,48);
            // Tapered steel prow with a raised central ridge.
            for(int y=0;y<58;y++)
            {
                int d=Mathf.Abs(29-y);
                int tip=207-d/3;
                Rect(178,y,tip-178,1,Ink);
                if(y<2 || y>=56) continue;
                Rect(180,y,tip-4-180,1,y>28?Steel:new Color32(55,69,92,255));
                Rect(tip-6,y,4,1,Silver);
            }
            Bar(179,25,25,8,Steel,Silver);
            Stud(185,29);
            Stud(184,7);
            Stud(184,50);
            for(int i=0;i<4;i++)
            {
                int x=i*27;
                Bar(x,72,28,15,Blue,Silver);
                Stud(x+6,79);
                Stud(x+21,79);
            }
            Bar(120,72,16,16,Steel,Silver);
            Stud(128,80);
            // Faceted ice payload, in unused space beside the stock fittings.
            for(int x=-11;x<=11;x++)
            {
                int half=(11-Mathf.Abs(x))*2/3;
                Rect(155+x,83-half,1,2*half+1,Ink);
                if(half<2) continue;
                Rect(155+x,84-half,1,half,new Color32(35,160,236,255));
                Rect(155+x,83,1,half,new Color32(126,243,255,255));
                Rect(155+x,83,1,1,Color.white);
            }
            frameArt.SetPixels32(pixels);
            frameArt.Apply(false,true);
            var bed=Cut(frameArt,0,66,112,62);
            var trailer=Cut(frameArt,120,66,48,62);
            var prow=Cut(frameArt,178,70,29,58);
            var armour=Cut(frameArt,0,41,109,15);
            wheel=Cut(frameArt,120,40,16,16);
            gear[(int)Gear.Blades]=wheel;
            Draw("Ground shadow",bed,.05f,-.13f,2.55f,1.48f,32,cart).color=new Color(.12f,.06f,.1f,.46f);
            hull=Draw("Timber chassis",bed,-.08f,0,2.34f,1.29f,40,cart);
            Draw("Prow",prow,1.09f,0,.6f,1.2f,42,cart);
            Draw("Rear carriage bed",trailer,-1.68f,0,1,1.29f,39,extension);
            Draw("Rear shadow",trailer,-1.65f,-.13f,1,1.45f,32,extension).color=new Color(.12f,.06f,.1f,.46f);
            foreach(int side in new[]{-1,1})
                Draw("Riveted skirt",armour,-.07f,side*.53f,2.27f,.31f,45,parts[(int)Gear.Plates].transform);
        }
    }
}
