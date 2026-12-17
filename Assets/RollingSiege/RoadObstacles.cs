using System;
using System.Collections.Generic;

namespace RollingSiege
{
    // Coordinates stay fixed on the map. Scrolling and driving both move the car through it.
    internal sealed class RoadObstacles
    {
        readonly List<(float left,float right,float bottom,float top)> boxes=new();
        const float Epsilon=.0002f;

        internal void Clear()=>boxes.Clear();
        internal void Append(RoadObstacles section)=>boxes.AddRange(section.boxes);
        internal void Add(float x,float y,float width,float height)
        {
            boxes.Add((x-width/2,x+width/2,y-height/2,y+height/2));
        }

        // Sweep each axis separately. A blocked front wheel must not prevent steering sideways.
        internal float Travel(float x,float y,float delta,bool vertical,int upgrades)
        {
            if(delta==0) return 0;
            float scale=1+.035f*upgrades;
            float rear=(upgrades>=2?2.18f:1.25f)*scale;
            float front=1.39f*scale,halfHeight=scale;
            foreach(var b in boxes)
            {
                float left=b.left-front,right=b.right+rear;
                float bottom=b.bottom-halfHeight,top=b.top+halfHeight;
                if(vertical)
                {
                    if(x<=left+Epsilon || x>=right-Epsilon) continue;
                    delta=Limit(y,delta,bottom,top);
                }
                else
                {
                    if(y<=bottom+Epsilon || y>=top-Epsilon) continue;
                    delta=Limit(x,delta,left,right);
                }
            }
            return delta;
        }

        static float Limit(float p,float delta,float low,float high)
        {
            if(delta>0 && p<=low+Epsilon) return Math.Min(delta,Math.Max(0,low-p));
            if(delta<0 && p>=high-Epsilon) return Math.Max(delta,Math.Min(0,high-p));
            return delta;
        }

        // Segment against both slabs, including shots starting inside cover.
        internal bool Blocks(float x,float y,float endX,float endY,float padding=0)
        {
            foreach(var b in boxes)
                if(Entry(x,y,endX,endY,b.left-padding,b.right+padding,b.bottom-padding,b.top+padding)<=1) return true;
            return false;
        }

        internal static float Entry(float x,float y,float endX,float endY,
            float left,float right,float bottom,float top)
        {
            float enter=0,exit=1;
            return Clip(x,endX-x,left,right,ref enter,ref exit) &&
                   Clip(y,endY-y,bottom,top,ref enter,ref exit)?enter:float.PositiveInfinity;
        }

        static bool Clip(float start,float delta,float low,float high,ref float enter,ref float exit)
        {
            if(Math.Abs(delta)<.000001f) return start>=low && start<=high;
            float a=(low-start)/delta,b=(high-start)/delta;
            enter=Math.Max(enter,Math.Min(a,b));
            exit=Math.Min(exit,Math.Max(a,b));
            return enter<=exit;
        }
    }
}
