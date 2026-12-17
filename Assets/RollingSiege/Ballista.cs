using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadArt
    {
        const int DrawSteps=20;
        const int FrameWidth=112, FrameHeight=144;
        readonly Sprite[] tension=new Sprite[DrawSteps+1];
        Texture2D bowAtlas;
        SpriteRenderer weapon, loadedBolt;
        public Vector2 LaunchPoint => cart.TransformPoint(new Vector3(1.38f,0,0));

        void BuildBallista()
        {
            // Bake the curved limbs and string together so their endpoints stay joined.
            int width=FrameWidth*7;
            bowAtlas=new Texture2D(width,FrameHeight*3,TextureFormat.RGBA32,false)
                {filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color32[width*bowAtlas.height];
            for(int i=0;i<=DrawSteps;i++)
                PaintBow(pixels,width,i%7*FrameWidth,i/7*FrameHeight+72,i/(float)DrawSteps);
            bowAtlas.SetPixels32(pixels);
            bowAtlas.Apply(false,true);
            for(int i=0;i<=DrawSteps;i++)
                tension[i]=Cut(bowAtlas,i%7*FrameWidth,(2-i/7)*FrameHeight,FrameWidth,FrameHeight);

            Draw("Turntable",wheel,.41f,0,.88f,.88f,49,cart);
            weapon=Draw("Ballista",tension[DrawSteps],.45f,0,FrameWidth/48f,3,50,cart);
            loadedBolt=Draw("Quarrel",missile,.56f,0,1.82f,.55f,51,cart);
        }

        static void PaintBow(Color32[] pixels,int stride,int origin,int center,float draw)
        {
            Color32 brass=new(243,177,63,255), shine=new(255,231,147,255),
                rope=new(255,222,164,255), dark=new(98,48,35,255);
            void Dot(int x,int y,int r,Color32 color)
            {
                for(int j=-r;j<=r;j++)
                    for(int k=-r;k<=r;k++)
                        if(j*j+k*k<=r*r+r) pixels[(center+y+j)*stride+origin+x+k]=color;
            }
            void Line(int x,int y,int endX,int endY,int r,Color32 color)
            {
                int steps=Mathf.Max(1,Mathf.Max(Mathf.Abs(endX-x),Mathf.Abs(endY-y)));
                for(int i=0;i<=steps;i++)
                    Dot(x+(endX-x)*i/steps,y+(endY-y)*i/steps,r,color);
            }
            void Pin(int x,int y,int size)
            {
                Dot(x,y,size,Ink);
                Dot(x,y,size-2,brass);
                Dot(x-1,y+1,size-4,shine);
                Dot(x,y,1,Ink);
            }
            int latch=Mathf.RoundToInt(79-61*draw);
            for(int side=-1;side<=1;side+=2)
            {
                int span=Mathf.RoundToInt(65-7*draw);
                int Curve(float t)=>Mathf.RoundToInt(83-9*t-(12+27*draw)*t*t);
                int tip=Curve(1);
                Line(latch,0,tip,side*span,1,Ink);
                Line(latch,0,tip,side*span,0,rope);
                // Laminated oak arms, tapering towards the bound tips.
                for(int layer=0;layer<4;layer++)
                for(int y=9;y<=span;y++)
                {
                    float t=y/(float)span;
                    int x=Curve(t), r=8-Mathf.RoundToInt(5*t);
                    if(layer==0) Dot(x,side*y,r+1,Ink);
                    if(layer==1) Dot(x,side*y,r-1,dark);
                    if(layer==2) Dot(x-1,side*y,r-2,Oak);
                    if(layer==3) Dot(x-r+2,side*y,1,Honey);
                }
                foreach(int y in new[]{25,span-6})
                {
                    int x=Curve(y/(float)span), r=y==25?6:4;
                    Line(x-r,side*y,x+r,side*y,3,Ink);
                    Line(x-r,side*y,x+r,side*y,2,brass);
                    Line(x-r,side*y+1,x+r,side*y+1,0,shine);
                }
                Line(42,side*6,78,side*21,4,Ink);
                Line(42,side*6,78,side*21,2,Steel);
                Line(42,side*7,78,side*22,0,Silver);
                Pin(80,side*17,9);
            }
            // Iron-bound stock and central bolt groove.
            Line(17,0,94,0,11,Ink);
            Line(17,0,94,0,9,Oak);
            Line(17,7,94,7,1,Honey);
            for(int x=27;x<=93;x+=33)
            {
                Line(x,-9,x,9,3,Ink);
                Line(x,-9,x,9,2,Steel);
                Line(x-1,-9,x-1,9,0,Silver);
            }
            Line(15,0,101,0,4,Ink);
            Line(15,0,101,0,2,Steel);
            Line(latch,-5,latch,5,1,brass);
            Pin(12,0,9);
        }

        void AnimateBallista(float reload)
        {
            float t=Mathf.Max(0,SiegeRun.ShotInterval-reload);
            float draw=t<.085f?1-Mathf.Sin(t/.085f*Mathf.PI*.5f):Mathf.SmoothStep(0,1,(t-.18f)/.46f);
            weapon.sprite=tension[Mathf.RoundToInt(draw*DrawSteps)];
            float kick=Mathf.Min(1,t/.065f)*(1-Mathf.SmoothStep(0,1,(t-.065f)/.22f));
            weapon.transform.localPosition=new Vector2(.45f-.21f*kick,0);
            loadedBolt.enabled=t>=.58f;
            float slide=Mathf.SmoothStep(0,1,(t-.58f)/.23f);
            loadedBolt.transform.localPosition=new Vector2(.56f-.45f*(1-slide),-.23f*(1-slide));
        }
    }
}
