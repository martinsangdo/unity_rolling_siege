namespace RollingSiege
{
    internal sealed class Campaign
    {
        internal readonly string title,boss,atlas;
        internal readonly int size,attack,idle,run;
        internal readonly float density,pivot;

        Campaign(string title,string boss,string atlas,int size,int attack,int idle,int run,float density,float pivot)
        {
            this.title=title;
            this.boss=boss.ToUpperInvariant();
            this.atlas=atlas;
            this.size=size;
            this.attack=attack;
            this.idle=idle;
            this.run=run;
            this.density=density;
            this.pivot=pivot;
        }

        // Metres, indexed by campaign level. The final stretch is reserved for the boss.
        internal static int Length(int level)=>level switch
        {
            <5=>300+25*level,
            <10=>400+25*(level-5),
            <20=>500+15*(level-10),
            <30=>650+15*(level-20),
            <40=>800+20*(level-30),
            <49=>1000+25*(level-40),
            _=>1500
        };

        internal static readonly Campaign[] Levels={
            new("Willow Run","Elder Oak","ElderOak",368,63,14,0,82f,.48f),
            new("Hornwood","Starhorn","Starhorn",260,35,14,8,48f,0.346f),
            new("Foxglove Ford","Spelleater","Spelleater",200,19,14,8,40.78f,0.41652f),
            new("Mosslight","Shidai","Shidai",250,20,14,8,40.0f,0.3136f),
            new("Elder Hollow","Vaath","Vaath",228,34,14,8,53.33f,0.41168f),
            new("Quartz Cut","Wolfpunch","Wolfpunch",160,13,14,8,27.06f,0.39619f),
            new("Gold Mines","Kron","Kron",220,23,14,8,48f,0.39f),
            new("Iron Spur","EMP","EMP",200,26,12,8,47.84f,0.43747f),
            new("Ochre Ridge","Sajj","Sajj",260,25,14,8,51.37f,0.35227f),
            new("Crown Quarry","Argeon","Argeon",200,40,12,8,34.9f,0.36242f),
            new("Frostglass","Crystal","Crystal",160,15,14,8,33.73f,0.44454f),
            new("Snowbell","Santaur","Santaur",160,27,14,8,39.61f,0.47467f),
            new("Boreal Pass","Boreal Juggernaut","BorealJuggernaut",240,26,14,8,38.04f,0.30886f),
            new("Icefall","Ilena","Ilena",200,26,16,8,33.33f,0.35331f),
            new("Ivory Lake","Kara","Kara",280,30,14,8,56.47f,0.34109f),
            new("Sun Dunes","Sand Panther","SandPanther",240,26,14,8,34.76f,0.29301f),
            new("Mirage","Harmony","Harmony",200,20,14,8,51.76f,0.47021f),
            new("Amber Wells","Mana Man","ManaMan",200,35,12,6,49.8f,0.42884f),
            new("Kingsway","Zirix","Zirix",280,22,14,8,50.2f,0.32226f),
            new("Gilded Arch","Paragon","Paragon",250,25,14,6,54.12f,0.37912f),
            new("Reedbank","Antiswarm","Antiswarm",260,43,14,8,51.76f,0.35401f),
            new("Serpent Fen","Serpenti","Serpenti",240,22,14,8,40.39f,0.32855f),
            new("Bog Lanterns","Grym","Grym",230,20,14,8,45.88f,0.37053f),
            new("Blackwater","Maehv","Maehv",260,33,14,10,38.04f,0.29279f),
            new("Moon Marsh","Andromeda","Andromeda",200,23,10,8,46.27f,0.45337f),
            new("Ashfields","Malyk","Malyk",200,21,14,8,40.0f,0.392f),
            new("Cinder Pass","Solfist","Solfist",200,41,12,8,36.86f,0.37379f),
            new("Ember Rift","Cindera","Cindera",260,40,14,8,44.71f,0.3264f),
            new("Caldera","Ragnora","Ragnora",260,18,14,8,40.0f,0.29385f),
            new("Basalt Gate","Calibero","Calibero",240,29,14,10,47.06f,0.44412f),
            new("Starwood","Skurge","Skurge",160,14,14,8,31.76f,0.43026f),
            new("Jade Glade","Reva","Reva",260,28,14,6,48.63f,0.34004f),
            new("Violet Grove","Taskmaster","Taskmaster",240,27,14,8,41.57f,0.35092f),
            new("Dusk Bower","Shadow Lord","ShadowLord",240,23,14,8,40.78f,0.33044f),
            new("Oracle Steps","Orias","Orias",160,29,11,8,31.37f,0.42743f),
            new("Ghost Wharf","Wraith","Wraith",240,16,14,8,54.9f,0.39868f),
            new("Hollow Abbey","Unhallowed","Unhallowed",240,26,14,8,48.63f,0.36838f),
            new("Red Chapel","Vampire","Vampire",200,39,14,8,33.73f,0.38563f),
            new("Bone Road","Legion","Legion",240,26,14,8,60.39f,0.42522f),
            new("Night Court","Lilithe","Lilithe",200,25,14,8,57.25f,0.49205f),
            new("Cloudbridge","Gol","Gol",280,29,14,6,44.71f,0.29951f),
            new("Soul Spire","Soulstealer","Soulstealer",160,14,14,8,31.76f,0.45526f),
            new("Sky Forge","D3cepticle Prime","D3cepticlePrime",260,30,14,6,44.31f,0.31308f),
            new("Storm Wall","Faie","Faie",280,40,12,8,49.41f,0.31898f),
            new("Highwatch","Skyfall Tyrant","SkyfallTyrant",200,32,14,8,56.08f,0.50526f),
            new("Lion Gate","Wujin","Wujin",200,32,14,8,34.51f,0.36016f),
            new("Silk Ward","Shinkage Zendo","ShinkageZendo",260,38,14,6,43.92f,0.31903f),
            new("Obsidian Hall","Monolith Guardian","MonolithGuardian",200,22,14,8,38.04f,0.38063f),
            new("War Gardens","Invader","Invader",260,35,14,8,47.84f,0.35575f),
            new("Last Citadel","Chaos Knight","ChaosKnight",280,39,14,10,48f,0.36f),
        };
    }
}
