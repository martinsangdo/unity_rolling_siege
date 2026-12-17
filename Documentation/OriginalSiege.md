# Bumper Bastion

Open this folder with Unity **6000.6.10f1**. Open **Assets/Scenes/Siege.unity**, choose **9:16** (or 450 × 800) in Game view and press Play. The camera fits the full playfield in other aspect ratios. The scene is already in Build Settings.

Select a troop on the bottom bar. Press and drag on the board to aim, then release. A click fires straight down. Reduce the gate to zero before running out of troops. Continue reloads the board. Progress persists across Play Mode sessions.

[Portrait preview](Siege.png) · [Tiny Swords CC0 source and checksum](../Assets/TinySwords/LICENSE.txt)

Pixel Frog’s older **Tiny Swords (Update 010)** CC0 edition was downloaded from [itch.io](https://pixelfrog-assets.itch.io/tiny-swords). The scene uses a blue house for the splitter, wood resources for fences, gold for the gold bumper and red goblin towers for the gate. The newer free and paid editions are excluded.

## Project layout

- Assets/Scenes/Siege.unity contains the launcher, terrain, interactive board, camera, EventSystem and world-space HUD. Its 900 × 1600 canvas scales with the camera.
- Assets/Prefabs contains inactive Unit, Arrow, Hit, Slash and Damage prefabs, physics materials and the tiled trajectory material. Systems prewarms the pools in Awake.
- Assets/Settings contains the Universal RP asset and 2D renderer. Assets/TinySwords contains the source sheets with Unity sprite slices.
- Assets/BumperBastion contains runtime scripts. LauncherController reads mouse and touch in LateUpdate after UI input. Active Input Handling is Both.

## Project settings

- Android and iOS, Portrait only, auto rotation off. Render scale 1, MSAA disabled, VSync off. GameManager requests 60 fps. Use Fixed Timestep 0.01666667 and Maximum Allowed Timestep 0.1.
- Physics 2D simulation Fixed Update, gravity (0,-14), velocity iterations 8, position iterations 4, bounce threshold 0.5, default contact offset 0.01, reuse collision callbacks on. Leave collider layer overrides empty.
- Add layers 8–14 in the order below. In Physics 2D disable all pairs touching these layers, then enable just the marked pairs (symmetric). Leave unrelated built-in pairs alone. The gate uses a world Y crossing and has no collider.

| Layer | Unit | Knight | Board | Fence | Smash | Goblin | Arrow |
|---|---|---|---|---|---|---|---|
| Unit | – | – | ✓ | ✓ | – | ✓ | – |
| Knight | – | – | ✓ | – | ✓ | ✓ | – |
| Board | ✓ | ✓ | – | – | – | – | – |
| Fence | ✓ | – | – | – | – | – | ✓ |
| Smash | – | ✓ | – | – | – | – | – |
| Goblin | ✓ | ✓ | – | – | – | – | ✓ |
| Arrow | – | – | – | ✓ | – | ✓ | – |

Create Physics Material 2D assets with friction 0, bounce combine Maximum and friction combine Minimum where available. Assign directly to colliders.

| Material | Bounciness | Objects |
|---|---:|---|
| Ball | 0.25 | Unit |
| Rail | 0.65 | Walls, ceiling |
| Wool | 1.0 | Sheep |
| Stone | 0.78 | Rock, barracks |
| Wood | 0.35 | Barrel, fence, goblin |

## Playfield

Gravity is −14. The launcher starts at (0,5.85) and fires at speed 9 within ±55° of down. Dots show 30 free-flight physics steps. The gate tests Y ≤ −5.65. Units have a radius of 0.29, continuous collision detection, frozen rotation and no damping. Knights weigh 3 and other troops weigh 1. Each launch can split once into two 65% fragments with half mass, inherited combo and full individual damage.

A fence has a Fence solid for ordinary units and arrows, plus a Smash trigger for Knights. Barrels boost upward and deal 3 damage to fences within 2 units. Archers fire three horizontal arrows per bumper impact.

## Rules and integration

Two of each troop per stage. Sheep add 0.5× and 2 gold. Rocks give 5. Workers double pickups. Each crossing deals (36 for Knight or 20 otherwise + 2 per upgrade) times combo. A stalled ball gets a kick after two seconds without descending and expires without damage after 20 seconds. Stage 1 has 180 HP, increasing by 12 per win on the same board. Both outcomes bank pickups. Victory advances the saved stage. Double credits one additional copy of the displayed loot. PlayerPrefs key BumperBastion.v1 stores plain JSON locally. Unfinished drops are transient.

Wire AdManager events in the Inspector to an adapter. On the Unity main thread call Earned once after a rewarded ad closes with confirmed reward, or Cancel on failure, dismissal without reward or interstitial close. No SDK or network is needed. A cancelled extra offer can be retried or declined. A successful continue is limited to once per stage attempt. In the Editor only, empty rewarded events simulate success and log the placement. In builds they cancel. No real ads are served.

## Verification

Run the automated Editor test with the project closed:

```sh
"/Applications/Unity/Hub/Editor/6000.6.10f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "$PWD" -executeMethod SiegeSmoke.Run -logFile Library/SiegeSmoke.log
```

The test uses a separate PlayerPrefs key, invokes the launcher with synthetic drag offsets and writes Library/SiegePreview.png. It does not exercise real mouse or touch events.

Compile Tests/SiegeTests.cs and Assets/BumperBastion/Siege.cs together as a console executable and run it. In Play Mode check touch cancellation, deck touches, both splitter crossings, barrel radius, knight sensors, arrow hits, result-only ads, upgrades and persistence after reload. Test 9:16, 9:20 and tablet portrait. Profile a warmed development build on each target for frame time and GC.Alloc. Pools use fixed arrays (2 units, 96 arrows, 48 hits, 4 slashes and 4 numbers). Excess arrows or feedback are skipped. Pool lookup and return require no managed allocation. Text formatting and UI refreshes can allocate. Check the Profiler for any Instantiate/Destroy during drops.
