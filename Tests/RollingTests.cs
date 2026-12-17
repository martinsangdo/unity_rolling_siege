using System;
using RollingSiege;

static class RollingTests
{
    static void Check(bool ok,string rule)
    {
        if(!ok) throw new Exception(rule);
    }
    static void Main()
    {
        for(int id=0;id<64;id++)
        {
            var g=new Garage();
            g.Select(id/16); g.Select(4+id/4%4); g.Select(8+id%4);
            var run=new SiegeRun(g,id);
            run.Start();
            Check(run.Hp==(id/16==1?150:120),"machine hull");
            Check(g.BlastDamage==(id/16==3?1:0)+(id/4%4==3?1:0)+(id%4==3?2:0),"blast stacking");
            Check(Math.Abs(g.Interval-.83f*(id/16==2?.8f:1)*(id/4%4==1?.85f:1))<.001f,"reload stacking");
            run.Hurt(10);
            Check(run.MaxHp-run.Hp==(id/4%4==0?8:10),"knight armour");
        }
        Check(Campaign.Levels.Length==50,"campaign roster");
        int previousLength=0;
        for(int level=0;level<Campaign.Levels.Length;level++)
        {
            var replay=new SiegeRun(new Garage(),level);
            replay.Replay(level,Route.Mines);
            Check(replay.Level==level && replay.LegDistance==SiegeRun.ForkEnd,"replay offset");
            Check(replay.LegLength>=previousLength && replay.LegLength>=300,"route length progression");
            previousLength=replay.LegLength;
            replay.Distance=replay.LegStart+replay.BossDistance;
            for(int tick=0;tick<120;tick++) replay.Tick(1f/60,0,true);
            Check(replay.LegDistance==replay.LegLength-14 && replay.State==Phase.Road,"boss hold");
            for(int tick=0;tick<300 && replay.Moving;tick++) replay.Tick(1f/60);
            Check(replay.State==Phase.Workshop && replay.LegDistance==replay.LegLength,"replay finish");
        }
        Check(previousLength==1500,"final route");
        var garage=new Garage();
        Check(!garage.Buy(true),"no overdraft");
        for(int side=-1;side<=1;side+=2)
        {
            var route=new SiegeRun(garage,42);
            route.Start();
            route.Hurt(20);
            for(int j=0;j<1200 && route.Path==Route.Approach;j++)
            {
                route.Tick(1f/60,side);
                Check(route.Speed<=SiegeRun.Cruise,"unboosted cruise");
            }
            Check(route.Path==(side>0?Route.Grove:Route.Mines),"steered branch");
            Check(route.Hp==(side>0?117:102),"grove repair once");
            for(int j=0;j<150;j++) route.Tick(1f/60,-side);
            Check(route.Turns==1 && route.Path==(side>0?route.North:route.South),"committed route");
        }
        var r=new SiegeRun(garage,42);
        r.Start();
        for(int i=0;i<70;i++) r.Tick(1f/60);
        Check(r.Speed==SiegeRun.Cruise,"steady cruise");
        r.Hurt(12);
        int hp=r.Hp;
        r.Reload=garage.Interval*.5f;
        r.ChangeLoadout(1);
        Check(r.MaxHp==150,"iron hull");
        r.ChangeLoadout(2);
        Check(r.Hp==hp && Math.Abs(r.Reload/garage.Interval-.5f)<.001,"preserve hull and reload");
        r.ChangeLoadout(0);
        int forks=0;
        for(int i=0;i<5;i++)
        {
            forks+=r.ForkCount;
            int end=r.LegStart+300+i*25;
            for(int j=0;j<8000 && r.State==RollingSiege.Phase.Road;j++) r.Tick(1f/60);
            Check(r.State==RollingSiege.Phase.Workshop && r.Distance==end,"checkpoint");
            var a=r.choices;
            Check(a[0]!=a[1] && a[1]!=a[2] && a[0]!=a[2],"three choices");
            foreach(var item in a) Check(!r.Has(item),"no repeat");
            r.Choose(1);
            r.Choose(2);
            Check(r.Upgrades==i+1,"single selection");
        }
        Check(r.State==RollingSiege.Phase.Fortress && r.Turns==forks,"fortress after all intersections");
        r.End(true);
        r.End(true);
        Check(garage.gold==60 && garage.wins==1,"bank once");
        Check(garage.Buy(true) && garage.gold==25,"buy armour");
        r=new SiegeRun(garage,12);
        r.Start();
        Check(r.Hp==135,"permanent armour");
        r.Loot=12;
        r.Hurt(1000);
        Check(r.State==RollingSiege.Phase.Wrecked && garage.gold==37,"loss banks loot");
        Check(garage.Buy(false) && r.Power==3,"permanent damage");
        Console.WriteLine("Rolling Siege rules passed");
    }
}
