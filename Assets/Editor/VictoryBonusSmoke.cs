using RollingSiege;
using UnityEngine;

static class VictoryBonusSmoke
{
    public static void Run()
    {
        foreach(int chapter in new[]{1,2,10})
        foreach(bool won in new[]{false,true})
        {
            var garage=new Garage{gold=100,clearedChapters=chapter-1,chapterParts=new Gear[SiegeRun.Legs]};
            var run=new SiegeRun(garage,1);
            run.Start();
            run.Loot=21;
            Check(!run.ClaimVictoryBonus());
            run.End(won);
            int normal=won?181:121;
            bool eligible=won && chapter>1;
            Check(garage.gold==normal && run.Unbanked==0);
            Check(run.VictoryBonus==(eligible?40:0));
            Check(run.ClaimVictoryBonus()==eligible && !run.ClaimVictoryBonus());
            Check(run.Unbanked==0 && garage.clearedChapters==chapter-(won?0:1));
            Check(JsonUtility.FromJson<Garage>(JsonUtility.ToJson(garage)).gold==normal+run.VictoryBonus);
        }
        Debug.Log("VICTORY BONUS PASSED");
    }

    static void Check(bool ok)
    {
        if(!ok) throw new System.Exception("Victory bonus check failed");
    }
}
