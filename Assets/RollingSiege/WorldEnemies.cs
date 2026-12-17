namespace RollingSiege
{
    // Consecutive pairs follow the atlas rows. Existing enemy values stay unchanged.
    internal static class WorldEnemies
    {
        internal const int Count=20;
        internal static int Row(Enemy type)=>(int)type-(int)Enemy.BriarBoar;
        internal static bool IsLocal(Enemy type)=>(uint)Row(type)<Count;
        internal static bool Fighter(Enemy type)=>IsLocal(type) ||
            type is Enemy.Torch or Enemy.Bomber or Enemy.Ranger or Enemy.Miner or Enemy.Knight or Enemy.Sentry;

        // Replace a fighter on each selected flank, never a barrier or a pickup.
        // Level 1 teaches A, 2 leads with B, 3 alternates, 4 and 5 combine the pair.
        internal static Enemy Pick(int level,int wave,bool support,Enemy current)
        {
            int stage=level%5;
            if(!Fighter(current) || (wave%3==2 && stage<4)) return current;
            if(support && (stage<3 || (stage==3 && wave%3!=0))) return current;
            int member=stage switch {0=>0,1=>wave%2==0?1:0,_=>wave%2};
            if(support) member=1-member;
            return (Enemy)((int)Enemy.BriarBoar+level/5*2+member);
        }

        internal static bool Rush(Enemy type)=>type is Enemy.BriarBoar or Enemy.DrillMole
            or Enemy.TuskYak or Enemy.EmberHound or Enemy.JadeMantis or Enemy.LionLancer;
        internal static int Health(Enemy type)=>type switch
        {
            Enemy.TuskYak or Enemy.KilnWalker or Enemy.CrownBattery=>5,
            Enemy.IceRay or Enemy.PrismMoth or Enemy.StormRook or Enemy.SporeJelly=>2,
            _=>3
        };
    }
}
