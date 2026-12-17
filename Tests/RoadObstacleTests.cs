using System;
using RollingSiege;

static class RoadObstacleTests
{
    static void Check(bool ok,string rule)
    {
        if(!ok) throw new Exception(rule);
    }

    static void Main()
    {
        var bank=new RoadObstacles();
        bank.Add(12,2.6f,1.85f,1.85f);
        Check(!bank.Blocks(12,1.4f,12,1.4f),"bag center outside tree");
        Check(bank.Blocks(12,1.4f,12,1.4f,.42f),"bag edge overlaps tree");
        Check(!bank.Blocks(12,1.15f,12,1.15f,.42f),"clear spot toward center");
        Check(bank.Blocks(10,1.4f,14,1.4f,.42f),"magnet sweep clips tree");
        var map=new RoadObstacles();
        map.Add(17,0,3,2.04f);
        map.Add(17,5.65f,5,4);
        map.Add(17,-5.65f,5,4);
        for(int stage=0;stage<5;stage++)
        {
            float stop=map.Travel(0,0,30,false,stage);
            Check(stop>13 && stop<15,"stop before palace");
            Check(map.Travel(stop,0,1,false,stage)<.001f,"stay stopped");
            Check(map.Travel(stop,0,-1,false,stage)==-1,"reverse");
            foreach(int side in new[]{-1,1})
            {
                float y=side*2.35f;
                Check(map.Travel(stop,0,y,true,stage)==y,"steer from standstill");
                Check(map.Travel(stop,y,10,false,stage)==10,"pass in either lane");
                Check(Math.Abs(map.Travel(17,y,-2*y,true,stage))<.4f,"cannot switch through wall");
                Check(map.Travel(24,y,-2*y,true,stage)==-2*y,"switch after clearing trailer");
            }
        }
        Check(map.Blocks(8,0,27,0) && map.Blocks(27,0,8,0),"shots in both directions");
        Check(map.Blocks(17,0,20,0),"muzzle inside cover");
        Check(map.Blocks(15,2,18,-2),"diagonal");
        Check(!map.Blocks(10,2,25,2) && !map.Blocks(12,-3,12,3),"open lanes");
        Check(RoadObstacles.Entry(0,0,20,0,5,6,-1,1)==.25f,"first hit along shot");
        Check(RoadObstacles.Entry(20,0,0,0,5,6,-1,1)==.7f,"reverse hit");
        Check(float.IsPositiveInfinity(RoadObstacles.Entry(0,0,1,0,5,6,-1,1)),"short shot");
        map.Clear();
        Check(!map.Blocks(8,0,27,0),"no stale cover");
        map.Add(5,2,1.65f,1.3f);
        Check(map.Travel(0,2,9,false,0)<3 && map.Travel(0,0,9,false,0)==9,"roadside rock");
        // Approach a narrow obstacle over many frames at different scrolling speeds.
        foreach(float dt in new[]{1f/120,1f/60,1f/30,.09f})
        {
            float x=0;
            for(int i=0;i<500;i++) x+=map.Travel(x,2,SiegeRun.Cruise*dt,false,0);
            Check(Math.Abs(x-2.785f)<.001f,"stable contact across frame rates");
            Check(map.Travel(x,2,-2,true,0)==-2,"slide along contact");
            Check(map.Travel(x,0,4,false,0)==4,"clear rock after steering");
        }
        var run=new SiegeRun(new Garage(),1);
        run.Start();
        run.Reload=.4f;
        run.Tick(.2f,0,false,.1f);
        Check(run.Distance==.1f,"partial frame at contact");
        run.Tick(.3f,0,false,0);
        Check(run.Distance==.1f && run.Reload==0 && run.Moving,"can reload at rest");
        run.Tick(.2f,0);
        Check(run.Distance>.1f,"resume progress");
        Console.WriteLine("Road obstacle tests passed");
    }
}
