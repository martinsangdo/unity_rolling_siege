using System;
using RollingSiege;

static class EnemyTacticsTests
{
    static void Check(bool ok,string rule)
    {
        if(!ok) throw new Exception(rule);
    }

    static void Main()
    {
        int plans=0,ambushes=0;
        for(int level=0;level<50;level++)
        for(int route=1;route<=3;route++)
        {
            var run=new SiegeRun(new Garage(),level);
            run.Replay(level,(Route)route);
            Check(!SquadPlan.CanAmbush(run,0),"opening wave must be regular");
            int scheduled=0;
            for(int wave=0;wave<12;wave++)
            {
                run.Distance=run.LegStart+SiegeRun.ForkEnd+wave*(route==3?17:14);
                if(SquadPlan.CanAmbush(run,wave))
                {
                    scheduled++;
                    Check(run.NextFork-run.LegDistance>=45,"fork buffer");
                    Check(run.LegDistance<run.LegLength-55,"boss buffer");
                    for(int d=RoadEvents.FirstSite;d<run.LegLength;d+=RoadEvents.Section)
                        if(RoadEvents.HasSite(d,run.LegLength))
                            Check(d<run.LegDistance-12 || d>run.LegDistance+24,"hazard buffer");
                }
                for(int roll=0;roll<3;roll++)
                for(int side=-1;side<=1;side++)
                {
                    var plan=new SquadPlan(run.Path,run.Upgrades,wave,side*2.4f,roll);
                    Check(plan.lead!=plan.support && plan.lead!=plan.opening &&
                          plan.support!=plan.opening,"leave a lane open");
                    if(route==3) Check(plan.opening!=0,"citadel median");
                    for(int row=0;row<plan.rows;row++)
                    foreach(bool second in new[]{false,true})
                    {
                        float lane=second?plan.support:plan.lead;
                        float lead=SquadPlan.Predict(side*2.4f,side*9,level);
                        Check(Math.Abs(lead)<=2.7f && Math.Abs(lead-side*2.4f)<=.91f,"bounded aim");
                        Check(Math.Abs(SquadPlan.Track(lane,lead)-plan.opening)>1.6f,"tracking respects opening");
                        Check(plan.X(row,second)>=11.5f && plan.X(row,second)<20,"spawn bounds");
                        Check(plan.Delay(row,second)>.68f,"windup time");
                        if(row>0) Check(plan.Delay(row,second)>plan.Delay(row-1,second),"stagger ranks");
                    }
                    plans++;
                }
            }
            Check(scheduled==(run.Chapter<5?1:2),"ambush pacing");
            run.Distance=run.LegStart+run.NextFork-10;
            Check(!SquadPlan.CanAmbush(run,1),"decision area");
            ambushes+=scheduled;
            run.Distance=run.LegStart+run.BossDistance;
            Check(!SquadPlan.CanAmbush(run,1),"boss encounter");
        }
        Check(SquadPlan.Predict(0,3,49)>SquadPlan.Predict(0,3,0),"later chapters anticipate more");
        Check(SquadPlan.Predict(0,-3,49)<0,"lead follows travel direction");
        Console.WriteLine($"{plans} squad plans and {ambushes} eligible ambush windows passed");
    }
}
