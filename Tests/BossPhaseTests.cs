using System;
using RollingSiege;

static class BossPhaseTests
{
    static void Check(bool ok)
    {
        if(!ok) throw new Exception("Boss phase invariant failed");
    }

    static void Main()
    {
        var phases=new BossPhases();
        int[] percent={70,40,15};
        for(int max=18;max<=62;max++)
        foreach(int hit in new[]{1,4,999})
        {
            phases.Reset();
            Check(phases.Index==0 && !phases.Guarded && phases.Pace==1);
            int hp=max;
            for(int i=0;i<3;i++)
            {
                int target=max*percent[i]/100;
                float pace=phases.Pace;
                while(hp>target)
                {
                    int damage=phases.Hit(hp,max,hit);
                    Check(damage==Math.Min(hit,hp-target));
                    hp-=damage;
                    Check(phases.Guarded==(hp==target));
                }
                Check(phases.Index==i+1 && phases.Pace>pace);
                Check(phases.Hit(hp,max,999)==0);
                phases.Release();
                // A drain heal across the old threshold must not trigger it twice.
                Check(phases.Hit(hp+2,max,2)==2 && phases.Index==i+1 && !phases.Guarded);
            }
            Check(phases.Enraged && phases.Hit(hp,max,999)==hp && !phases.Guarded);
        }
        Console.WriteLine("Boss phase checks passed for 45 health totals and three damage sizes");
    }
}
