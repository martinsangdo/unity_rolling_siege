using System;

static class SiegeTests
{
    static void Check(bool pass, string rule)
    {
        if (!pass) throw new Exception(rule);
    }

    static Siege Exhaust(int damage)
    {
        var s = new Siege(1);
        for (int i = 0; i < 6; i++)
        {
            Check(s.Launch((Troop)(i / 2)), "stock available");
            Check(!s.Launch(Troop.Worker), "no simultaneous launches");
            if (i == 5) s.Slam(Troop.Worker, 0, (damage - 20) / 2);
            s.FinishDrop();
        }
        return s;
    }

    public static void Main()
    {
        Check(Exhaust(126).State == Phase.Defeat, "exactly 30 percent");
        var s = Exhaust(128);
        Check(s.State == Phase.Offer, "below 30 percent");
        s.ResolveOffer(true);
        Check(s.Count(Troop.Knight) == 2 && s.Remaining == 2, "extra knights");
        for (int i = 0; i < 2; i++) { s.Launch(Troop.Knight); s.FinishDrop(); }
        Check(s.State == Phase.Defeat && !s.CanDouble, "one continue");
        s = Exhaust(128);
        s.ResolveOffer(false);
        Check(s.State == Phase.Defeat, "decline");
        s = new Siege(1);
        s.Launch(Troop.Worker);
        s.Collect(Troop.Worker, 5);
        Check(s.Slam(Troop.Worker, 1, 0) == 30, "combo");
        s.FinishDrop();
        s.Launch(Troop.Knight);
        s.Collect(Troop.Knight, 2);
        Check(s.Slam(Troop.Knight, 2, 1) == 76, "upgrade");
        s.Slam(Troop.Knight, 2, 1);
        Check(s.State == Phase.Falling && s.HP == 0, "wait for both fragments");
        s.FinishDrop();
        Check(s.State == Phase.Victory && s.DoubleBonus() == 12 && s.DoubleBonus() == 0, "reward once");
        Check(Exhaust(180).State == Phase.Victory, "last launch win");
        Console.WriteLine("Siege tests passed");
    }
}
