using System;
using RollingSiege;

static class RoadEventTests
{
    static void Check(bool ok,string rule)
    {
        if(!ok) throw new Exception(rule);
    }

    static void Main()
    {
        int decisions=0,dodges=0;
        for(int level=0;level<50;level++)
        for(int side=-1;side<=1;side+=2)
        {
            var run=new SiegeRun(new Garage(),level);
            run.Replay(level,Route.Approach);
            var hazards=new RoadHazards();
            hazards.Reset();
            int offers=0,sites=0;
            bool shown=false,mixed=false;
            Route expected=Route.Approach;
            Check(run.ForkCount>=2 && run.ForkCount<=8,"intersection count");
            while(run.LegDistance<run.BossDistance)
            {
                if(run.AtFork && !shown)
                {
                    shown=true;
                    Check(run.North!=run.South && run.NextFork-run.LegDistance>16,"two choices and full warning");
                    expected=side>0?run.North:run.South;
                    offers++;
                }
                int turns=run.Turns;
                run.Tick(.08f,side*2);
                if(run.Turns!=turns)
                {
                    Check(shown && run.Path==expected && !run.AtFork,"commit once");
                    shown=false;
                }
                bool wasVisible=hazards.Visible;
                float safeY=hazards.Lane>0?-2.4f:2.4f;
                Check(!hazards.Step(run,.08f,-5.65f,safeY),"clear lane");
                Check(!run.AtFork || !hazards.Visible,"unobstructed turn");
                if(!wasVisible && hazards.Visible)
                {
                    Check(hazards.Site-run.LegDistance+5.65f>14,"advance warning");
                    Check(hazards.Site<=run.LegLength-50,"clear boss arena");
                    Check(RoadEvents.EscapeLane(hazards.Site-7,run.LegLength) &&
                        RoadEvents.EscapeLane(hazards.Site+7,run.LegLength),"escape lane buffer");
                    if((int)hazards.Kind!=level/SiegeRun.Legs) mixed=true;
                    sites++;
                }
            }
            Check(offers==run.ForkCount && run.Turns==offers && sites>=2,"all junctions and hazards");
            Check(!hazards.Visible && !hazards.Active,"no boss spillover");
            Check(mixed==(level%SiegeRun.Legs>=2),"mixed hazards on later maps");
            decisions+=offers;
            dodges+=sites;
        }
        for(int region=0;region<10;region++)
        {
            var run=new SiegeRun(new Garage(),region);
            run.Replay(region*5,Route.Mines);
            var hazard=new RoadHazards();
            hazard.Reset();
            run.Distance=run.LegStart+hazard.Site-10;
            Check(!hazard.Step(run,.02f,0,0) && hazard.Visible,"preview");
            Check((int)hazard.Kind==region,"region identity");
            run.Distance=run.LegStart+hazard.Site;
            int hp=run.Hp;
            Check(hazard.Step(run,.02f,0,hazard.Lane) && hazard.Active,"contact");
            Check(!hazard.Step(run,.02f,0,hazard.Lane),"single trigger");
            switch(hazard.Kind)
            {
                case TerrainHazard.Roots: Check(hazard.Steering<1,"roots");break;
                case TerrainHazard.Rockfall: Check(run.Hp<hp,"impact");break;
                case TerrainHazard.Ice: Check(hazard.Grip<1,"slip");break;
                case TerrainHazard.Quicksand: Check(hazard.Throttle<1,"sand");break;
                case TerrainHazard.Poison: Check(run.Hp<hp,"poison");break;
                case TerrainHazard.Lava: Check(hp-run.Hp>10,"lava");break;
                case TerrainHazard.Curse: Check(run.Reload>=2,"curse");break;
                case TerrainHazard.Haunt: Check(run.Hp<hp && run.Reload>0,"haunt");break;
                case TerrainHazard.Wind: Check(hazard.Drift!=0,"wind");break;
                case TerrainHazard.Spikes: Check(hp-run.Hp>10 && run.Reload>0,"spikes");break;
            }
            int hit=run.Hp;
            for(int j=0;j<200;j++)
            {
                run.Tick(.02f,0,false,0);
                hazard.Step(run,.02f,0,0);
            }
            Check(hazard.Kind==TerrainHazard.Poison?run.Hp<hit:run.Hp==hit,"no repeated impact while stuck");
            Check(!hazard.Active && hazard.Grip==1 && hazard.Throttle==1 &&
                hazard.Drift==0 && hazard.Steering==1 && run.Reload==0,"recovery");
        }
        Console.WriteLine($"{decisions} choices, {dodges} dodges and all ten hazard effects passed");
    }
}
