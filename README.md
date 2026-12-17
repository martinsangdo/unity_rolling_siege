# Rolling Siege: Ballista Rush

Open **Assets/Scenes/RollingSiege.unity** with Unity 6000.6.10f1, set Game view to 16:9, press Play and tap **Start Run**. The camera, event system, sprite sheets and controllers are saved in the scene. The road, vehicle, opponents and interface are built in Awake, so the game appears in Play Mode.

[Garage](Documentation/RollingCamp.png) · [Road](Documentation/RollingRoad.png) · [Fork](Documentation/RollingFork.png) · [Upgraded cart](Documentation/RollingLate.png) · [Workshop](Documentation/RollingWork.png) · [Fortress](Documentation/RollingBoss.png)

| Action | Touch control |
|---|---|
| Dodge | Drag in any direction on the road. Lift to stay in position. |
| Shoot | Tap the field |
| Charge | Hold still for 0.8 seconds and release when the HUD says RELEASE! Use a second finger while steering. |
| Pause | Tap **Menu** at the top right during a run or workshop |

The cart cruises at 3.8 m/s. Drag relative to your starting touch to move across the road or pull back from projectiles. Movement is bounded to leave room for the HUD and fortress. You can tap the field with a second finger while steering. The bar under the bolt icon fills as you reload. Android Back exits the game.

### Chapter combat

- The ballista starts each chapter at Mk 1. Each workshop adds one tier automatically, up to Mk 6 at the fortress. Watch for rails, forward blades, a second bow, crystals and wing bolts. Each tier adds 1 m/s to normal bolt speed. Picking a workshop part also gives its usual effect.
- A full charge adds four to nine damage to the center bolt depending on tier, adds another 4 m/s and pierces one target. It still respects walls, shields and reload. Releasing early fires a normal volley when ready. Dragging the steering finger cancels its charge. Pausing cancels both fingers.
- The two red-centered guns mounted on a champion can be shot even when its body is shielded. Each destroyed gun removes one supporting shot from later special attacks. The body keeps its signature attacks and phase transitions.
- Watch for a crowned regional enemy after the first fork. At most one per level can appear, replacing a fighter in a regular wave away from junctions and active hazards. Its hull is twice normal plus two and it adds a slower follow-up bolt. Destroy it with weapons for 8 extra gold. Ramming it gives no bounty.
- A close projectile dodge earns 50 points. A fighter is worth 100, a cannon or fortress tower 250, an elite 500 and a champion 1,000. Every third qualifying action increases the multiplier, up to 5×. Taking damage, entering a workshop or going 3.5 seconds without scoring ends the chain. Score and best chain belong to the current attempt. Only gold goes into the garage.

The [pause menu](Documentation/RollingMenu.png) lets you swap equipment while preserving upgrades, progress, hull percentage and reload progress. Bolts already in flight retain their original effects. Resume to continue. Confirming Restart or Return to Garage ends the current run and banks collected gold. [Settings](Documentation/RollingSettings.png) saves sound, screen shake and drag sensitivity on this device.

The mounted ballista [releases its string](Documentation/BallistaRelease.png) and recoils when you fire. The string draws back and [loads another bolt](Documentation/BallistaReload.png) during the base 0.83 s cooldown. Volley adds side magazines and increases the spread from three bolts to five.

The cart rolls forward automatically. Dodge barricades or shoot them. The optional Iron guard automatically breaks barriers and reduces collision damage. Shoot rolling barrels to damage nearby enemies. Pick up gold sacks and reach workers for repairs.

## Customization garage

Choose one option in each row. All 64 combinations are available immediately. The garage saves selections with existing local progress. **Test Fire** previews the shot and reload without spending gold. Use **Menu** to change them during a run.

| Machine | Commander | Ammunition |
| --- | --- | --- |
| [Royal](Documentation/GarageRoyal.png) pierces one target | Knight blocks 2 damage per hit | Standard adds 1 direct damage |
| [Iron](Documentation/GarageIron.png) adds 30 hull | Archer reduces reload time by 15% | Fire deals three additional ticks of damage |
| [Forest](Documentation/GarageForest.png) reduces reload time by 20% | Monk heals 2 hull every 6 seconds | Ice slows enemy actions and movement for 2.5 seconds |
| [Goblin](Documentation/GarageGoblin.png) adds 1 blast damage | Goblin adds 1 blast damage | Explosive adds 2 blast damage and increases blast radius |

Mix choices across rows. Reload modifiers multiply. Blast bonuses add together and any blast bonus enables splash damage. The Iron Marshal's shield blocks loaded bolts. The Monk uses the CC0 Tiny Swords yellow pawn with a custom healing staff. The garage uses the same vehicle and weapon animation as combat.

## Campaign and checkpoints

The campaign has ten chapters of five levels. Start Run begins Level 1. Continue loads the saved level, unfinished workshop or chapter fortress with full hull. Restart also loads the campaign checkpoint. Mid-level positions are temporary.

- Completing a road banks its gold and saves the three workshop offers. Choosing a part saves the next level immediately.
- The fifth workshop leads to the chapter fortress. A defeat here lets you retry the fortress with all five parts.
- After winning, select Next Chapter or return to the garage. Temporary parts reset. Gold, permanent upgrades and loadout carry forward.
- Completing the tenth fortress finishes the campaign. Levels and route shortcuts remain available for replay. Replays can earn gold without changing the checkpoint.
- Saves use the local PlayerPrefs key `RollingSiege.v1`. Existing garage saves retain their purchases and start the campaign at Level 1. Reset Game clears both garage and campaign progress.

## Routes and upgrades

Routes range from 300 m in Level 1 to 1,500 m in Level 50. Each level has two to eight forks. The first comes at 36 m, followed by a choice every 180 m with at least 80 m left in the level. Signs appear 17 m before each fork. Steer above or below the middle of the road before the countdown ends. The middle selects the upper route. Each intersection rotates the pair of routes on offer.

| Route | Hazards | Reward |
| --- | --- | --- |
| [Greenwood](Documentation/RollingGrove.png) | Breakable pines and purple archers | Repair 15 hull on entry and find workers |
| [Gold Mines](Documentation/RollingMines.png) | Miners, powder kegs and bouncing rocks | Gold trails |
| [Citadel](Documentation/RollingCitadel.png) | Barricades, charging knights and sentries | Double kill bounties |

The last three maps of each chapter mix in hazards from a neighbouring region. Watch the warning above the road before choosing a lane.

### Enemy formations and ambushes

Each world introduces two [regional enemies](Documentation/WorldEnemies.md) with distinct silhouettes and attacks. Their warning lines show the initial aim. Watch for delayed shots and changes of direction.

The cart starts with 85 hull and gains 8 per permanent upgrade. Combined armour can block at most half of each hit. Saw wheels protect against fighter contact only. The field forge restores 2 hull every 5 seconds.

Waves arrive every 10 m in Greenwood and the mines, and every 12 m in the Citadel. Road squads use paired ranks, a staggered echelon, a pincer or alternating chevrons. Their starting lanes depend on the cart's position. Each formation leaves a gap, but moving hazards and incoming arrows can still cross it. Citadel squads leave an outside lane open where the middle may contain towers.

- A thin gold line marks an archer's committed shot. Move after the line appears or put solid cover between the cart and the archer. Rangers lead moving targets and sentries defend their assigned lane.
- A wide orange line marks a knight's charge. Knights stop tracking before they rush. Miners move towards the cart within their lane before committing.
- A pulsing orange band and arrow announce an ambush. Move to the opposite side. Greenwood sends three rangers, the mines send a powder keg and two miners, and the Citadel sends two knights backed by a sentry.
- Ambushes replace regular waves. The warning lasts 1.8 seconds in Level 1 and 1.35 seconds in Level 50. From Level 3 onward, a second ambush can occur on long stretches. Forks, nearby regional hazards and boss arenas suppress new ambushes.

### Regional hazards

Watch for a pulsing strip and a steering prompt up to 15 m ahead. Keep the centre of the cart outside the strip until it passes. Each hazard triggers once. A clear lane is always available beside the marked area. Hazards stay out of intersections and boss arenas.

| Chapter | Hazard | Effect on contact |
| --- | --- | --- |
| 1 · Forest | Tangling roots | Slower steering for 2 seconds |
| 2 · Mines | Rockfall | 10 damage |
| 3 · Ice | Thin ice | Low traction for 2.4 seconds |
| 4 · Desert | Quicksand | 45% cruise speed for 3 seconds |
| 5 · Swamp | Poison pool | Up to three hits of 5 damage, one second apart |
| 6 · Volcano | Lava vent | 16 damage |
| 7 · Enchanted forest | Cursed rune | At least 2 seconds until the next manual shot |
| 8 · Graveyard | Ghost | 8 damage and 1 extra second of reload |
| 9 · Sky | Crosswind | Sideways push for 1.2 seconds |
| 10 · Citadel | Spike trap | 14 damage and 0.6 extra seconds of reload |

Damage values precede armour and hit protection. The Bow crew operates independently of the manual cannon.

### Bosses and workshops

With 14 m left in each pass, the mini-boss stops your advance. You can still dodge and fire. Defeat the boss for 10 bonus gold and access to the workshop. Later passes increase mini-boss health.

Fire manually during boss and fortress fights. The three marks on the health bar show where attacks change, at 70%, 40% and 15% health rounded down. A cyan shield blocks damage until the opening volley of each new phase finishes launching. Healing never resets a phase.

- **I** — Learn the boss’s signature attack.
- **II** — Signature attacks alternate with a chapter ability such as splitting frost shards or a returning projectile.
- **III** — After the first shot, move sideways out of the marked column.
- **Enraged** — Expect faster attacks, a spread of arrows and shots from both ends of the column.

The three fortress towers share one phase meter. Lane barrages give way to vertical strikes, crossing shots and finally returning cannonballs.

The second upgrade adds a rear carriage. Gear changes the silhouette with rotating blades, an iron guard, shield plates, weapon racks and crew stations.

Each workshop offers three parts from a pool of eight. Pick one for the rest of the chapter and restore up to 22 hull. At the fortress, shoot the towers and dodge marked barrages. The garage sells permanent hull and attack upgrades.

## Project files

- Assets/RollingSiege/SiegeRun.cs holds run state, gear and garage rules.
- MenuHud.cs and RunMenu.cs handle pausing, settings and equipment changes. RoadBattle.cs handles steering, the Rigidbody2D motor, pooled encounters, combat and sound. Contacts use distance checks. Debris uses 2D rigidbodies.
- EnemyTactics.cs plans lane assignments and attack timing. SquadBattle.cs handles road enemy movement, warnings and ambushes.
- RouteArt.cs builds the three landscapes. RouteBattle.cs controls route enemies and mini-boss attacks.
- Ballista.cs draws the weapon and synchronizes the bow, recoil and loading animation with SiegeRun.ShotInterval. RoadBattle.cs launches bolts from the front of the stock.
- RoadArt.cs animates the original sprite sheets and assembles the vehicle and scrolling terrain. SiegeFrame.cs draws the timber deck, reinforced prow and riveted skirts. WagonWheel.cs animates the top surfaces of the iron tyres using travel distance and scaled radius. SiegeHud.cs creates the world-space HUD.
- The sprites in Assets/RollingSiege/Art and Assets/RollingSiege/Resources/Routes come from the same [Tiny Swords CC0 archive](Assets/TinySwords/LICENSE.txt) as Assets/TinySwords and Assets/ArmyRush/Ruins.png. Sound effects are synthesized locally. No ad or backend service is needed.
- The earlier [Army Rush](Documentation/ArmyRush.md) and [Siege](Documentation/OriginalSiege.md) scenes remain available independently.

## Verification

With the project closed, use a graphics-capable Unity session on macOS.

```sh
"/Applications/Unity/Hub/Editor/6000.6.10f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "$PWD" -executeMethod RollingSmoke.Run -logFile /tmp/roll-test.log
```

The smoke test uses separate PlayerPrefs and accelerated time. It selects and test-fires all 64 loadouts, checks saved choices, then verifies steering release, all three route types, ten forks, five mini-boss defeats and wave size. It clicks the menu and workshop controls through the UI event system and drives the cart through its input methods. Captures are written to Library. Compile Tests/RollingTests.cs with SiegeRun.cs, WorldEnemies.cs, Campaign.cs and RoadEvents.cs from Assets/RollingSiege as a console program to run the isolated progression tests.

Compile `Tests/CampaignTests.cs` with the same four game files in a .NET console project with System.Text.Json to exercise all 50 checkpoints, fortress retries, legacy saves, replay isolation and rewards.

Run `Tests/RoadEventTests.cs` with those four game files to simulate both steering directions through every level and test all ten hazard effects.

Run `Tests/EnemyTacticsTests.cs` with the same four game files and `EnemyTactics.cs` to test formation spacing, predictive targeting and ambush windows.

The Unity batch check `RollingSiege.RoadBattle.TestWorlds` also tests tapping, both charge gestures, pause cancellation, close dodges, elite bounties and destroying both cannons on each of the 50 bosses. Use an isolated project copy and omit `-quit` so Play Mode can finish.
