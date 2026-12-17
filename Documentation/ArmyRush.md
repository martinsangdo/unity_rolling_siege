# Bumper Bastion — Army Rush

Open **Assets/Scenes/ArmyRush.unity** in Unity 6000.6.10f1. Set Game view to 9:16 and press Play. Choose a squad at the bottom and click or tap a road. Soldiers march, collect supplies and fight automatically. Tap again immediately to reinforce that road or send another squad down a different road. All six squads can fight at once. The blue road banner hides while occupied, but the road remains tappable until reserves run out.

[Deployment](ArmyRush.png) · [Combat](ArmyBattle.png) · [Victory](ArmyVictory.png)

## Tactics

You have two squads of each type. A squad starts with three soldiers. Damage to guards, spikes and the fortress persists between deployments. Clearing a road makes it safer for the next squad.

- Knights have 38 HP and deal 9 damage per hit. They can survive two 13-damage fortress volleys.
- Archers have 22 HP and deal 10 damage. Their first attack against a field obstacle or patrol gets no retaliation.
- Workers have 22 HP, deal 25 damage against spikes and 6 otherwise. They collect 24 gold per cache instead of 12.
- Only the first squad to reach a cache or reinforcements gets the pickup. Blue reinforcements add two knights. Enemies strike the front soldier. The fortress hits every survivor.
- If all squads fall while the fortress has less than 30% health, a one-time reward can restore two knight squads. A victory adds 30 gold and advances to a stronger fortress. A permanent upgrade costs 30 gold for +2 damage per soldier. Double Loot applies once per victory.

The old [Siege prototype](OriginalSiege.md) is available separately. Both scenes use the existing offline PlayerPrefs progression. Editor rewards simulate success without an ad network. A device build needs an ad adapter for those bonuses.

## Implementation

Assets/ArmyRush contains the campaign rules, deployment controller, Fighter prefab, sprite animation and fortress effects. The board is authored in the ArmyRush scene. The nine encounters are stored in lane order, top to bottom. Each squad has its own formation, arrows and attack timing. Defeat is checked only when both reserves and active squads reach zero. No projectile physics is applied to soldiers.

All game sprites come from the existing [Tiny Swords CC0 archive](../Assets/TinySwords/LICENSE.txt). Road.png is the sand strip from Tilemap_Flat.png. Ruins.png is Wood_Tower_Destroyed.png. Animation frames are sliced at runtime from the original 192-pixel grids.

## Tests

With the Editor closed, run this from the project root on macOS using a graphics-capable session.

```sh
"/Applications/Unity/Hub/Editor/6000.6.10f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "$PWD" -executeMethod ArmyRushSmoke.Run -logFile /tmp/army-rush.log
```

The test uses a separate PlayerPrefs key. It checks HUD raycasts, six concurrent deployments across three roads, recruitment, archery, victory, rewards, upgrading, stage reload and six squads sharing one road. Captures are written to Library. Compile Tests/ArmyRushTests.cs with Assets/ArmyRush/RushCampaign.cs and Assets/BumperBastion/Siege.cs as a console executable for the rule tests.
