using System;

namespace RollingSiege
{
    // One schedule in level metres for steering, terrain generation and the HUD.
    internal static class RoadEvents
    {
        internal const int Section=60, ForkSpacing=3*Section, Warning=17;
        internal static int ForkCount(int length)=>1+(length-SiegeRun.ForkEnd-80)/ForkSpacing;
        internal static int ForkAt(int index)=>SiegeRun.ForkEnd+index*ForkSpacing;

        // Keep the last few metres of a split and the entire decision area open.
        internal static bool Junction(float x,int length)
        {
            int index=Math.Max(0,(int)Math.Round(x/ForkSpacing));
            float local=x-index*ForkSpacing;
            return index<ForkCount(length) && local>=-30 && local<=9;
        }

        // A site falls after the Citadel median, never inside a fork or boss arena.
        internal const int FirstSite=SiegeRun.ForkEnd+44;
        internal static bool HasSite(int distance,int length)=>
            distance>=FirstSite && distance<=length-50 && !Junction(distance-SiegeRun.ForkEnd,length);

        internal static bool EscapeLane(float distance,int length)
        {
            int closest=FirstSite+(int)Math.Round((distance-FirstSite)/Section)*Section;
            return Math.Abs(closest-distance)<=7 && HasSite(closest,length);
        }
    }

    internal enum TerrainHazard { Roots, Rockfall, Ice, Quicksand, Poison, Lava, Curse, Haunt, Wind, Spikes }

    internal sealed class RoadHazards
    {
        internal TerrainHazard Kind {get;private set;}
        internal int Site {get;private set;}=RoadEvents.FirstSite;
        internal float Lane {get;private set;}
        internal bool Visible {get;private set;}
        internal float Remaining {get;private set;}
        internal bool Active=>Remaining>0;
        internal const float HalfWidth=1.5f,HalfHeight=1.05f;
        internal float Throttle=>Active && Kind==TerrainHazard.Quicksand?.45f:1;
        internal float Grip=>Active && Kind==TerrainHazard.Ice?.2f:1;
        internal float Steering=>Active && Kind==TerrainHazard.Roots?.45f:1;
        internal float Drift=>Active && Kind==TerrainHazard.Wind?(Lane>0?-4.5f:4.5f):0;
        int poisonTicks;

        internal void Reset()
        {
            Site=RoadEvents.FirstSite;
            Visible=false;
            Remaining=0;
            poisonTicks=0;
        }

        internal bool Step(SiegeRun run,float dt,float carX,float carY)
        {
            if(run.State!=Phase.Road || run.Path==Route.Approach || run.AtFork ||
               run.LegDistance>=run.LegLength-32)
            {
                Visible=false;
                Remaining=0;
                poisonTicks=0;
                return false;
            }
            Remaining=Math.Max(0,Remaining-dt);
            if(poisonTicks>0 && Remaining<=poisonTicks)
            {
                run.Hurt(5);
                poisonTicks--;
            }

            float position=run.LegDistance+carX;
            while(Site<=run.LegLength-50 &&
                  (position>Site+HalfWidth || !RoadEvents.HasSite(Site,run.LegLength)))
                Site+=RoadEvents.Section;
            Visible=Site<=run.LegLength-50 && Site-position<=15;
            if(!Visible) return false;
            int index=(Site-RoadEvents.FirstSite)/RoadEvents.Section;
            int region=run.Level/SiegeRun.Legs;
            // Later maps revisit a neighbouring biome between local hazards.
            bool border=run.Level%SiegeRun.Legs>=2 && index%3==1;
            Kind=(TerrainHazard)(border?(region==0?1:region-1):region);
            Lane=((index+run.Level+(int)run.Path)%3-1)*1.35f;
            if(Site-position>HalfWidth || Math.Abs(carY-Lane)>HalfHeight) return false;

            // Consume the site on contact, even if the cart stops or reverses.
            Visible=false;
            Site+=RoadEvents.Section;
            Remaining=1.6f;
            switch(Kind)
            {
                case TerrainHazard.Roots: Remaining=2; break;
                case TerrainHazard.Rockfall: run.Hurt(10); break;
                case TerrainHazard.Ice: Remaining=2.4f; break;
                case TerrainHazard.Quicksand: Remaining=3; break;
                case TerrainHazard.Poison: run.Hurt(5); poisonTicks=2; Remaining=3; break;
                case TerrainHazard.Lava: run.Hurt(16); break;
                case TerrainHazard.Curse: run.Reload=Math.Max(run.Reload,2); Remaining=2; break;
                case TerrainHazard.Haunt: run.Hurt(8); run.Reload+=1; break;
                case TerrainHazard.Wind: Remaining=1.2f; break;
                case TerrainHazard.Spikes: run.Hurt(14); run.Reload+=.6f; break;
            }
            return true;
        }
    }
}
