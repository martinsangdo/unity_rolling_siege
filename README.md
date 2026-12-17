# Rolling Siege: Ballista Rush

Open **Assets/Scenes/RollingSiege.unity** with Unity 6000.6.10f1, set Game view to 16:9, press Play and tap **Start Run**. The camera, event system, sprite sheets and controllers are saved in the scene. The road, vehicle, opponents and interface are built in Awake, so the game appears in Play Mode.

[Garage](Documentation/RollingCamp.png) · [Road](Documentation/RollingRoad.png) · [Fork](Documentation/RollingFork.png) · [Upgraded cart](Documentation/RollingLate.png) · [Workshop](Documentation/RollingWork.png) · [Fortress](Documentation/RollingBoss.png)

| Action | Touch control |
|---|---|
| Dodge | Drag in any direction on the road. Lift to stay in position. |
| Shoot | Tap the field or **Fire** |
| Pause | Tap **Menu** at the top right during a run or workshop |

The cart cruises at 3.8 m/s. Drag relative to your starting touch to move across the road or pull back from projectiles. Movement is bounded to leave room for the HUD and fortress. You can tap Fire with a second finger while steering.

The [pause menu](Documentation/RollingMenu.png) lets you swap equipment while preserving upgrades, progress, hull percentage and reload progress. Bolts already in flight retain their original effects. Resume to continue. Confirming Restart or Return to Garage ends the current run and banks collected gold. [Settings](Documentation/RollingSettings.png) saves sound, screen shake and drag sensitivity on this device.

The mounted ballista [releases its string](Documentation/BallistaRelease.png) and recoils when you fire. The string draws back and [loads another bolt](Documentation/BallistaReload.png) during the base 0.83 s cooldown. Volley adds side magazines and increases the spread from three bolts to five.

The cart rolls forward automatically. Dodge barricades or shoot them. The optional Iron guard automatically breaks barriers and reduces collision damage. Shoot rolling barrels to damage nearby enemies. Pick up gold sacks and reach workers for repairs.

## Customization garage

Choose one option in each row. All 64 combinations are available immediately. The garage saves selections with existing local progress. **Test Fire** previews the shot and reload without spending gold. Use **Menu** to change them during a run.

| Machine | Commander | Ammunition |
| --- | --- | --- |
| [Royal](Documentation/GarageRoyal.png) pierces one target | Knight blocks 2 damage per hit | Standard adds 1 direct damage |
| [Iron](Documentation/GarageIron.png) adds 30 hull | Archer reduces reload time by 15% | Fire deals three additional ticks of damage |
| [Forest](Documentation/GarageForest.png) reduces reload time by 20% | Monk heals 3 hull every 4 seconds | Ice slows enemy actions and movement for 2.5 seconds |
| [Goblin](Documentation/GarageGoblin.png) adds 1 blast damage | Goblin adds 1 blast damage | Explosive adds 2 blast damage and increases blast radius |

Mix choices across rows. Reload modifiers multiply. Blast bonuses add together and any blast bonus enables splash damage. The Iron Marshal's shield blocks loaded bolts. The Monk uses the CC0 Tiny Swords yellow pawn with a custom healing staff. The garage uses the same vehicle and weapon animation as combat.

## Routes and upgrades

Each 160 m pass has a fork. Steer above or below the middle of the road to highlight a sign before the countdown ends. Your cart's position commits the choice at 36 m into the pass. The middle defaults to the upper route. Branches rejoin at the workshop.

| Route | Hazards | Mini-boss | Reward |
| --- | --- | --- | --- |
| [Greenwood](Documentation/RollingGrove.png) | Breakable pines and purple archers who aim at you | [Briar Warden](Documentation/BossGrove.png) charges through the marked lane. Dodge out of the marked lane. | Repair 15 hull on entry and find workers |
| [Gold Mines](Documentation/RollingMines.png) | Zigzagging miners, powder kegs and bouncing rocks on the tracks | [Blastmaster](Documentation/BossMines.png) throws bombs alongside boulders. Shoot a path through the rocks. | Gold trails |
| [Citadel](Documentation/RollingCitadel.png) | Stone barricades, charging knights and red sentries firing down lanes | [Iron Marshal](Documentation/BossCitadel.png) blocks bolts while blue. Dodge the volley and fire when the shield drops. | Double kill bounties |

At 146 m into each pass, the mini-boss stops your advance. You can still dodge and fire. Defeat the boss for 10 bonus gold and access to the workshop. Later passes increase mini-boss health.

The second upgrade adds a rear carriage. Gear changes the silhouette with rotating blades, an iron guard, shield plates, weapon racks and crew stations.

There are five 160 m passes. Each workshop offers three parts from a pool of eight. Pick one to attach for the rest of the run and restore up to 22 hull. At the fortress, shoot the remaining towers and dodge marked barrages. Victory and defeat both bank your gold. The garage sells permanent hull and attack upgrades. Saves use local PlayerPrefs key RollingSiege.v1.

## Project files

- Assets/RollingSiege/SiegeRun.cs holds run state, gear and garage rules.
- MenuHud.cs and RunMenu.cs handle pausing, settings and equipment changes. RoadBattle.cs handles steering, the Rigidbody2D motor, pooled encounters, combat and sound. Contacts use distance checks. Debris uses 2D rigidbodies.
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

The smoke test uses separate PlayerPrefs and accelerated time. It selects and test-fires all 64 loadouts, checks saved choices, then verifies steering release, all three route types, five forks, five mini-boss defeats and wave size. It clicks the menu and workshop controls through the UI event system and drives the cart through its input methods. Captures are written to Library. Compile Tests/RollingTests.cs and Assets/RollingSiege/SiegeRun.cs as a console program to run the isolated progression tests.
