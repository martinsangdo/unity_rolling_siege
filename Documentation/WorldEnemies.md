# Rolling Siege · World enemies

Each world has two signature enemies. Read the artwork left to right, two worlds per row.

![Twenty world enemies, from the forest boar to the crown battery](WorldEnemies.png)

| Levels | World | First encounter | Second encounter | How to play the pair |
|---|---|---|---|---|
| 1–5 | Forest | Briar Boar rushes for one second | Acorn Slinger fires two aimed shots | Dodge the boar across lanes and wait for the second acorn before returning. |
| 6–10 | Mines | Drill Mole gains speed as it charges | Geode Crab splits a crystal into three shots | Destroy the crystal before it opens, then sidestep the mole. |
| 11–15 | Frost | Ice Ray sends two diverging darts | Tusk Yak advances steadily | Draw the darts to one side and cross behind the yak. |
| 16–20 | Desert | Sun Scarab fires a returning bolt | Dune Scorpion delays its sting, then redirects it | Move once for the bolt and again when the sting accelerates. |
| 21–25 | Marsh | Bog Toad plants a vertical burst | Spore Jelly launches a short-lived tracking shot | Move horizontally out of the burst before changing lanes. |
| 26–30 | Volcano | Ember Hound pauses between two sprints | Kiln Walker accelerates a slow lane shot | Stay off the hound's line through its pause. Shoot the slow projectile early. |
| 31–35 | Starwood | Jade Mantis lunges and fires from its new position | Prism Moth spreads three shots | Dodge the lunge first. Move through the wider part of the fan. |
| 36–40 | Haunted coast | Bone Arbalist anticipates movement with a fast bolt | Lantern Wisp sends an oscillating shot | Reverse after the warning, then stay outside the oscillating lane. |
| 41–45 | Sky | Storm Rook splits a shot into two diagonal bolts | Gale Skiff launches two opposing waves | Move beyond the skiff's sweep, or shoot one of the crossing bolts. |
| 46–50 | Citadel | Lion Lancer fires a spear and follows it | Crown Battery shoots a pair, then a delayed center bolt | Clear the charge lane and avoid returning to the center too soon. |

## Why these patterns

These are design hypotheses. The sources describe mechanics and production decisions. They do not quantify player acquisition or retention.

- **Simple input, varied decisions.** The [official Strikers 1945 listing](https://store.steampowered.com/app/4123570/Strikers_1945) describes two buttons, six aircraft and different escort formations. Rolling Siege keeps drag and tap. The decision changes from breaking a projectile before it splits to letting a charge pass or changing direction after a warning.
- **Variety with recognizable rules.** [Shmups Wiki's arcade breakdown](https://shmups.wiki/library/Strikers_1945) describes a shuffled opening sequence, compact stages, aggressive bosses and a second loop. Here the campaign order stays predictable for saved checkpoints. The enemy mix changes inside the existing fork and formation system.
- **Readability on a small screen.** [Cave designer Hiroyuki Tanaka](https://shmuplations.com/cavestghistory/) describes planning backgrounds around projectile visibility. Our sprites have dark outlines, a bright preparation pose and a warning line or band for 0.8 seconds. The line shows the initial aim. Splitting, tracking and returning projectiles change course afterward.

## How the challenge grows

1. The opening level uses A in selected waves and keeps familiar fighters in the rotation.
2. The second level leads with B and brings back A.
3. The third leads with A and alternates B into regular formations.
4. The fourth pairs A and B in selected formations.
5. The fifth pairs them in every eligible regular wave. Ambushes keep their original composition.

The second flank gets an extra 1.1 seconds on its initial timer. Cover, late entry and ice effects can change the actual separation. The new enemies replace fighters. They leave existing barriers, rewards, wave spacing and fork choices intact. Bosses retain their own attack sequences.

## Phone playtest

Try levels 1, 2 and 5 with the same loadout. Then compare 23, 29 and 45. Record whether you can predict each attack by the second encounter, which threats blend into the road, and whether a hit felt unavoidable. Test the late pairs at both 30 and 60 fps. If several people miss the same warning, adjust its contrast or timing before changing damage.

A later experiment could reward shooting a splitting projectile before it opens. Compare voluntary replays and deaths per attempt against the current version before changing the economy. This build adds no telemetry, score changes or new controls.

## Development

- Regenerate the atlas and preview with `node Tools/world-art.mjs` using Node 22.2 or newer. Check the hashes recorded in [AssetRights.md](AssetRights.md). The atlas contains 20 rows of six 32-pixel frames.
- Run Unity in batch mode with `-executeMethod RollingSiege.RoadBattle.TestWorlds` on an isolated project copy. Omit `-quit` so Play Mode can finish. The check exits automatically after exercising real pooled enemies and the first regular wave on each of three routes for all 50 levels.
