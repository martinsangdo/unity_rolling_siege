using System;
using System.Linq;
using System.Text.Json;
using RollingSiege;

// Console regression tests. Round-trip the public save fields only, as Unity does.
static class CampaignTests
{
    static readonly JsonSerializerOptions Fields=new JsonSerializerOptions
        { IncludeFields=true,IgnoreReadOnlyProperties=true };

    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    static SiegeRun Reload(Garage garage)
    {
        string json=JsonSerializer.Serialize(garage,Fields);
        var run=new SiegeRun(JsonSerializer.Deserialize<Garage>(json,Fields),83);
        run.Start();
        return run;
    }

    static void FinishLevel(SiegeRun run)
    {
        run.Loot+=7;
        while(run.State==Phase.Road) run.Tick(.1f);
        Check(run.State==Phase.Workshop,"missing workshop");
    }

    static void Main()
    {
        var old=JsonSerializer.Deserialize<Garage>("{\"gold\":42,\"armour\":2,\"attack\":3,\"wins\":4}",Fields);
        var run=Reload(old);
        int gold=42;
        bool plates=false;
        for(int level=0;level<50;level++)
        {
            int stage=level%5, chapter=level/5;
            Check(run.Level==level && run.Chapter==chapter+1 && run.Upgrades==stage,"wrong campaign start");
            Check(run.State==Phase.Road && run.LegDistance==0,"wrong road offset");
            Check(run.Hp==run.MaxHp && run.Hp==(plates?185:150) && run.Power==5,"restored hull or attack");
            Check(run.gear.Count(x=>x)==stage,"incorrect gear count");
            run.Hurt(999);
            Check(run.State==Phase.Wrecked,"expected defeat");
            run=Reload(run.Garage);
            Check(run.Level==level && run.Hp==run.MaxHp,"defeat skipped level");
            FinishLevel(run);
            gold+=7;
            Check(run.Garage.gold==gold && run.Unbanked==0,"level gold");
            run.BankLoot();
            var pending=Reload(run.Garage);
            Check(pending.State==Phase.Workshop && pending.Level==level &&
                pending.choices.SequenceEqual(run.choices),"lost workshop offers");
            Check(pending.Garage.gold==gold,"duplicate banking");
            int pick=Array.IndexOf(pending.choices,Gear.Plates);
            pending.Choose(pick<0?0:pick);
            plates=pending.Has(Gear.Plates);
            run=Reload(pending.Garage);
            Check(run.gear.SequenceEqual(pending.gear),"lost selected part");
            if(stage!=4) continue;
            Check(run.State==Phase.Fortress && run.Level==level,"fifth workshop must lead to fortress");
            run.Hurt(999);
            run=Reload(run.Garage);
            Check(run.State==Phase.Fortress && run.Hp==run.MaxHp && run.Upgrades==5,"fortress retry");
            run.End(true);
            run.End(true);
            gold+=60;
            Check(run.Garage.gold==gold && run.Garage.wins==5+chapter,"fortress reward");
            Check(run.Garage.clearedChapters==chapter+1 && run.Garage.Stage==0,"chapter reset");
            run=Reload(run.Garage);
            plates=false;
        }
        Check(run.Garage.Complete && run.State==Phase.Camp,"completed campaign looped");

        var campaign=new SiegeRun(new Garage(),1);
        campaign.Start();
        FinishLevel(campaign);
        var offers=(Gear[])campaign.choices.Clone();
        var replay=new SiegeRun(campaign.Garage,8);
        replay.Replay(49,Route.Citadel);
        FinishLevel(replay);
        replay.Choose(1);
        replay.End(true);
        var restored=Reload(replay.Garage);
        Check(restored.Chapter==1 && restored.Level==0 && restored.State==Phase.Workshop &&
            restored.choices.SequenceEqual(offers),"replay changed campaign");
        Console.WriteLine("50 levels, 10 fortresses, retries, checkpoint reloads and replay isolation passed");
    }
}
