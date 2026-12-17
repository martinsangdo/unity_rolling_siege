using System;

public enum Troop { Knight, Archer, Worker }
public enum Phase { Ready, Falling, Offer, Victory, Defeat }

[Serializable]
public sealed class Progress
{
    public int stage = 1, gold, power;
}

public sealed class Siege
{
    public readonly int stage;
    readonly int[] stock = { 2, 2, 2 };
    bool extended, doubled;
    public readonly int maxHP;
    public int HP { get; private set; }
    public int Loot { get; private set; }
    public Phase State { get; private set; }
    public int Count(Troop type) => stock[(int)type];
    public int Remaining => stock[0] + stock[1] + stock[2];

    public Siege(int stage)
    {
        this.stage = stage;
        HP = maxHP = 180 + (stage - 1) * 12;
    }

    public bool Launch(Troop type)
    {
        if (State != Phase.Ready || Count(type) == 0) return false;
        stock[(int)type]--;
        State = Phase.Falling;
        return true;
    }

    public void Collect(Troop type, int amount)
    {
        if (State == Phase.Falling) Loot += type == Troop.Worker ? amount * 2 : amount;
    }

    public int Slam(Troop type, int sheep, int power)
    {
        if (State != Phase.Falling) return 0;
        int damage = ((type == Troop.Knight ? 36 : 20) + power * 2) * (2 + sheep) / 2;
        HP = Math.Max(0, HP - damage);
        return damage;
    }

    // Called after every fragment and arrow has returned.
    public void FinishDrop()
    {
        if (State != Phase.Falling) return;
        if (HP == 0) State = Phase.Victory;
        else if (Remaining > 0) State = Phase.Ready;
        else State = !extended && HP * 10 < maxHP * 3 ? Phase.Offer : Phase.Defeat;
    }

    public void ResolveOffer(bool earned)
    {
        if (State != Phase.Offer) return;
        extended = true;
        if (earned) stock[0] = 2;
        State = earned ? Phase.Ready : Phase.Defeat;
    }

    public bool CanDouble => State == Phase.Victory && !doubled;
    public int DoubleBonus()
    {
        if (!CanDouble) return 0;
        doubled = true;
        return Loot;
    }
}
