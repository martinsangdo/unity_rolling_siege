using System;

namespace ArmyRush
{
    public enum Target { Reinforcements, Gold, Barricade, Patrol, Fortress }
    public enum Turn { Active, Offer, Won, Lost }

    public sealed class Campaign
    {
        readonly int[] reserves = { 2, 2, 2 };
        public readonly int Stage, MaxHP;
        public int HP { get; private set; }
        public int Loot { get; private set; }
        public Turn State { get; private set; }
        public int Count(Troop role) => reserves[(int)role];
        public int ActiveSquads { get; private set; }
        public int Remaining => reserves[0]+reserves[1]+reserves[2];
        bool reinforced;
        public bool Doubled { get; private set; }
        public bool Finished => State == Turn.Won || State == Turn.Lost;

        public Campaign(int stage)
        {
            Stage = Math.Max(1,stage);
            HP = MaxHP = 300 + 20*(Stage-1);
        }

        public bool Deploy(Troop role)
        {
            if (State != Turn.Active || Count(role)==0) return false;
            reserves[(int)role]--;
            ActiveSquads++;
            return true;
        }

        public static int Health(Troop role) => role == Troop.Knight ? 38 : 22;
        public static int Damage(Troop role, Target target, int power)
        {
            int value = role == Troop.Worker ? (target == Target.Barricade ? 25 : 6)
                      : role == Troop.Archer ? 10 : 9;
            return value + power*2;
        }

        public void Collect(Troop leader)
        {
            if (State == Turn.Active && ActiveSquads > 0) Loot += leader == Troop.Worker ? 24 : 12;
        }
        public void StrikeGate(int amount)
        {
            if (State != Turn.Active || ActiveSquads == 0) return;
            HP = Math.Max(0,HP-amount);
            if (HP == 0) { ActiveSquads = 0; State = Turn.Won; Loot += 30; }
        }
        public void Wipe()
        {
            if (State != Turn.Active || ActiveSquads == 0) return;
            ActiveSquads--;
            if (ActiveSquads > 0 || Remaining > 0) return;
            State =
                !reinforced && HP*10 < MaxHP*3 ? Turn.Offer : Turn.Lost;
        }
        public void Resolve(bool accepted)
        {
            if (State != Turn.Offer) return;
            reinforced = true;
            if (accepted) reserves[0]=2;
            State = accepted ? Turn.Active : Turn.Lost;
        }
        public int DoubleReward()
        {
            if (State != Turn.Won || Doubled) return 0;
            Doubled = true;
            return Loot;
        }
    }
}
