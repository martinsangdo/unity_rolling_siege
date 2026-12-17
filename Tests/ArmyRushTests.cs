using System;
using ArmyRush;

static class ArmyRushTests
{
    static void Check(bool pass,string rule)
    {
        if(!pass) throw new Exception(rule);
    }

    static Campaign Exhaust(int hp)
    {
        var c=new Campaign(1);
        for(int i=0;i<6;i++)
        {
            Check(c.Deploy((Troop)(i/2)),"available squad");
            if(i==5) c.StrikeGate(c.MaxHP-hp);
            c.Wipe();
        }
        return c;
    }

    public static void Main()
    {
        var army=new Campaign(1);
        for(int i=0;i<6;i++) Check(army.Deploy((Troop)(i/2)),"deploy all at once");
        Check(army.ActiveSquads==6 && !army.Deploy(Troop.Worker),"respect reserves");
        army.StrikeGate(250);
        for(int i=0;i<5;i++) army.Wipe();
        Check(army.State==Turn.Active && army.ActiveSquads==1,"last squad still fighting");
        army.Wipe();
        Check(army.State==Turn.Offer,"offer after final loss");
        army.Resolve(true);
        Check(army.Deploy(Troop.Knight) && army.Deploy(Troop.Knight),"concurrent reinforcements");
        army.StrikeGate(50);
        army.StrikeGate(50);
        army.Wipe();
        army.Collect(Troop.Worker);
        Check(army.State==Turn.Won && army.Loot==30 && army.ActiveSquads==0,"victory once");
        Check(Exhaust(90).State==Turn.Lost,"exactly 30 percent");
        var c=Exhaust(89);
        Check(c.State==Turn.Offer,"offer");
        c.Resolve(true);
        Check(c.Remaining==2,"extra squads");
        for(int i=0;i<2;i++){c.Deploy(Troop.Knight);c.Wipe();}
        Check(c.State==Turn.Lost,"only one offer");
        c=Exhaust(1);
        c.Resolve(false);
        Check(c.State==Turn.Lost,"decline");
        c=new Campaign(1);
        c.Deploy(Troop.Worker);
        c.Collect(Troop.Worker);
        Check(c.Loot==24,"worker loot");

        c.StrikeGate(300);
        Check(c.State==Turn.Won && c.DoubleReward()==54 && c.DoubleReward()==0,"single reward");
        Check(Campaign.Damage(Troop.Worker,Target.Barricade,1)==27,"upgraded workers");
        Console.WriteLine("Army Rush tests passed");
    }
}
