using System;

namespace RollingSiege
{
    internal enum Formation { Ranks, Echelon, Pincer }

    // Sample the cart once per wave. Moving after the warning must still be useful.
    internal readonly struct SquadPlan
    {
        internal readonly Formation shape;
        internal readonly float opening,lead,support;
        internal readonly int rows;
        internal const float Lane=2.3f;

        internal SquadPlan(Route route,int stage,int wave,float cartY,int roll)
        {
            shape=(Formation)(wave%3);
            rows=(stage>=2?3:2)+(route==Route.Citadel?1:0);
            float side=cartY<0?-Lane:Lane;
            if(Math.Abs(cartY)<.4f) side=roll==0?-Lane:Lane;
            // Citadel medians can obstruct the middle. Always leave an outside lane.
            bool flank=shape==Formation.Pincer && route!=Route.Citadel;
            if(flank || (shape==Formation.Ranks && route!=Route.Citadel && roll==1))
            {
                opening=0;
                lead=side;
                support=-side;
            }
            else
            {
                opening=-side;
                lead=Math.Abs(cartY)<1.15f?0:side;
                support=side-lead;
            }
        }

        internal float X(int row,bool second)
        {
            float x=11.5f+row*2.25f;
            if(shape==Formation.Echelon && second) x+=1;
            if(shape==Formation.Pincer && second==(row%2==0)) x+=.65f;
            return x;
        }

        internal float Delay(int row,bool second)
        {
            // Alternating ranks, a rolling volley, or paired attacks from both sides.
            return shape switch
            {
                Formation.Ranks=>1.05f+row*.65f+(second?.3f:0),
                Formation.Echelon=>.95f+row*.75f+(second?.45f:0),
                _=>1.25f+row*.85f+(second?.12f:0)
            };
        }

        internal static float Predict(float position,float velocity,int level)
        {
            float leadTime=.08f+.14f*level/49f;
            float offset=Math.Max(-.9f,Math.Min(.9f,velocity*leadTime));
            return Math.Max(-2.7f,Math.Min(2.7f,position+offset));
        }

        internal static float Track(float lane,float predicted)=>
            Math.Max(lane-.58f,Math.Min(lane+.58f,predicted));

        internal static bool CanAmbush(SiegeRun run,int wave)
        {
            if(run.State!=Phase.Road || run.Path==Route.Approach || run.AtFork ||
               run.LegDistance>=run.LegLength-55 || (run.HasFork && run.NextFork-run.LegDistance<45))
                return false;
            // Replace a regular wave. Leave the first one after each fork as an introduction.
            // Vary the approach across levels and junctions. Citadel waves are farther apart.
            int middle=run.Path==Route.Citadel?4:5;
            int late=run.Path==Route.Citadel?7:9;
            int first=(run.Level+run.Turns)%2==0?1:middle;
            if(wave!=first && (run.Chapter<5 || wave!=late)) return false;
            for(int d=RoadEvents.FirstSite;d<=run.LegDistance+24;d+=RoadEvents.Section)
                if(d>=run.LegDistance-12 && RoadEvents.HasSite(d,run.LegLength)) return false;
            return true;
        }
    }
}
