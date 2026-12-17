using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadArt
    {
        const int Frames=16, Bands=10;
        const float Radius=.375f;
        readonly SpriteRenderer[] wheels=new SpriteRenderer[6];
        readonly Sprite[] tread=new Sprite[Frames];
        Texture2D wheelTexture;
        float previousRoad, previousX, angle;

        // Project bands around the cylinder onto the visible upper half.
        // The axle runs across the vehicle, so the tread travels along X.
        void BuildWheels()
        {
            const int w=40,h=18;
            wheelTexture=new Texture2D(w*Frames,h,TextureFormat.RGBA32,false)
                {filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            for(int frame=0;frame<Frames;frame++)
            for(int y=0;y<h;y++)
            for(int x=0;x<w;x++)
            {
                float u=(x-19.5f)/18;
                int edge=Mathf.Min(y,h-1-y);
                Color c=Color.clear;
                if(Mathf.Abs(u)<=1 && edge+18-Mathf.Abs(x-19.5f)>2)
                {
                    float phase=Mathf.Repeat(Mathf.Asin(u)*Bands/(2*Mathf.PI)-frame/(float)Frames,1);
                    float light=.45f+.55f*Mathf.Sqrt(1-u*u)-.17f*u;
                    c=edge<2 || Mathf.Abs(u)>.93f ? Ink :
                        edge==2 ? Silver : edge==3 ? Steel :
                        phase<.14f ? Ink : phase<.26f ? Silver : Steel;
                    if(edge>1 && !c.Equals((Color)Ink)) c=new Color(c.r*light,c.g*light,c.b*light);
                }
                wheelTexture.SetPixel(frame*w+x,y,c);
            }
            wheelTexture.Apply(false,true);
            for(int i=0;i<Frames;i++) tread[i]=Cut(wheelTexture,w*i,0,w,h);
            for(int i=0;i<6;i++)
            {
                float x=i<2?-.73f:i<4?.72f:-1.67f;
                float side=i%2==0?-1:1;
                var parent=i<4?cart:extension;
                if(side>0) Draw("Cross axle",blank,x,0,.15f,1.84f,34,parent).color=Ink;
                Draw("Contact",tread[0],x+.04f,side*.805f-.08f,.87f,.4f,33,parent).color=new Color(.1f,.06f,.09f,.45f);
                wheels[i]=Draw("Iron tyre",tread[0],x,side*.805f,.83f,.37f,36,parent);
            }
        }

        void RollWheels(float road,bool home)
        {
            float x=cart.position.x;
            float travel=road-previousRoad+x-previousX;
            previousRoad=road;
            previousX=x;
            angle=home?0:Mathf.Repeat(angle+travel/(Radius*cart.localScale.x),2*Mathf.PI);
            int frame=Mathf.RoundToInt(angle*Bands*Frames/(2*Mathf.PI))%Frames;
            foreach(var w in wheels) w.sprite=tread[frame];
        }
    }
}
