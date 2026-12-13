# Adventure Game — Requirement Traceability Matrix (RTM)

## Final Checkpoint: Capstone — Requirements and MAP Bonus

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Room.cs, Program.cs, RoomTests.cs, RoomConnectionTests.cs, LeverTests.cs | Seven interconnected rooms with reciprocal connections. |
| AGB-FR-002 | VERIFIED | Program.ShowRoom, LampTests.cs, DoorTests.cs, LeverTests.cs, GoblinTests.cs, TreasureChestTests.cs | Visible room descriptions, exits, items, doors, mechanisms, creatures and containers. |
| AGB-FR-003 | VERIFIED | Player.TryMove, GoCommand.cs, DoorTests.cs, LeverTests.cs, GoblinTests.cs, FinalScenarioTests.cs | Movement respects available exits, closed doors and Goblin guards. |
| AGB-FR-004 | VERIFIED | Player.TryMove, PlayerTests.cs, DarknessStateTests.cs, DoorTests.cs, GoblinTests.cs | Failed movement preserves location and return direction. |
| AGB-FR-005 | VERIFIED | Room.IsLit, Program.HasLight, Program.ShowRoom, LampTests.cs, TreasureChestTests.cs | Darkness conceals room descriptions and contents. |
| AGB-FR-006 | VERIFIED | Program.cs, Player.Defeat, Player.ReturnDirection, GrueCommandTests.cs, FinalScenarioTests.cs | Grue precedence, actual entry-route retreat, Lamp reactivation, alternative exit and dropped inactive Lamp scenarios. |
| AGB-FR-007 | VERIFIED | Lamp.cs, Lamp.Toggle, Lamp.TryUse, Program.HasLight, LampTests.cs, ItemUseTests.cs | Active carried or dropped Lamps illuminate their current room. |
| AGB-FR-008 | VERIFIED | Room.Items, Room.PlaceItem, ItemTests.cs, ItemUseTests.cs | Multiple collectible items supported. |
| AGB-FR-009 | VERIFIED | TakeCommand.cs, Player.TryTake, TakeTests.cs, TreasureChestTests.cs | TAKE transfers the original collectible Item reference. |
| AGB-FR-010 | VERIFIED | InventoryCommand.cs, Player.Inventory, Program.ShowInventory, ItemUseTests.cs | Multiple carried items and inventory display. |
| AGB-FR-011 | VERIFIED | DropCommand.cs, Player.TryDrop, TakeTests.cs, LampTests.cs | DROP preserves item identity and specialized state. |
| AGB-FR-012 | VERIFIED | Item.TryUse, UseCommand.Execute, Player.FindItem, ItemUseTests.cs | USE dispatches to a carried Item with an optional target. |
| AGB-FR-013 | VERIFIED | Lamp.cs, Potion.cs, Weapon.cs, Player.TryRecoverWithPotion, ItemUseTests.cs | Distinct Lamp, Potion and Weapon behavior through virtual dispatch. |
| AGB-FR-014 | VERIFIED | Door.cs, TreasureChest.cs, Program.cs, DoorTests.cs, TreasureChestTests.cs, FinalScenarioTests.cs | Iron Door and Treasure Chest begin locked. Wooden Door begins closed and unlocked. |
| AGB-FR-015 | VERIFIED | IOpenable.cs, Door.TryOpen, TreasureChest.TryOpen, Player.Carries, DoorTests.cs, TreasureChestTests.cs | Exact compatible carried Keys unlock objects without being consumed. |
| AGB-FR-016 | VERIFIED | IOpenable.cs, OpenCommand.cs, DoorTests.cs, TreasureChestTests.cs, FinalScenarioTests.cs | Shared opening capability, unlocked Door opening and repeated OPEN feedback. |
| AGB-FR-017 | VERIFIED | IInteractable.cs, Lever.cs, InteractCommand.cs, Room.PlaceInteractable, LeverTests.cs, InteractableTests.cs | INTERACT enables a persistent passage. Repeated activation has no additional effect. |
| AGB-FR-018 | VERIFIED | Room.Goblins, Room.PlaceGoblin, Room.RemoveGoblin, GoblinTests.cs | Rooms support zero or more registered Goblins. |
| AGB-FR-019 | VERIFIED | Goblin.cs, Room.FindGuard, Program.cs, GoblinTests.cs, GrueCommandTests.cs | Goblins guard designated exits; Grue follows distinct darkness rules. |
| AGB-FR-020 | VERIFIED | Player.ReceiveGoblinAttack, Goblin.TryBlockPassage, Weapon.TryUse, Room.RemoveGoblin, GoblinTests.cs, ItemUseTests.cs | Goblin wounds or defeats Player. Weapon removes Goblin and its movement restriction. |
| AGB-FR-021 | VERIFIED | TreasureChest.cs, Room.PlaceChest, Program.cs, TreasureChestTests.cs | Inner Hall contains a locked Chest holding the designated Treasure. |
| AGB-FR-022 | VERIFIED | TreasureChest.TryOpen, Room.PlaceItem, Player.TryTake, TreasureChestTests.cs | Treasure is inaccessible before opening and released exactly once. |
| AGB-FR-023 | VERIFIED | Program.Main, Player.Carries, TreasureChestTests.cs, GrueCommandTests.cs | Taking the designated Treasure ends the game in Victory. |
| AGB-FR-024 | VERIFIED | PlayerHealth.cs, Player.IsDefeated, Player.Defeat, Program.cs, GoblinTests.cs, GrueCommandTests.cs | Fatal Goblin and Grue encounters terminate gameplay. |
| AGB-FR-025 | VERIFIED | Program.cs, QUIT, NormalizeInput, GrueCommandTests.cs | Voluntary termination in lit and dark rooms. |
| AGB-RULE-001 | VERIFIED | Room placement methods, Program world setup, ItemUseTests.cs, TreasureChestTests.cs | Objects have valid locations. Unique initial placement is a dungeon-designer-enforced invariant. |
| AGB-RULE-002 | VERIFIED | Player.TryTake, Player.TryDrop, Player.Carries, TakeTests.cs, TreasureChestTests.cs | Original item references are transferred without duplication. |
| AGB-RULE-003 | VERIFIED | Door.TryOpen, Lever.TryActivate, Player.Health, Room.RemoveGoblin, TreasureChest.TryOpen | Persistent doors, passages, inventory, health, creatures and Chest state. |
| AGB-RULE-004 | VERIFIED | Item.TryUse, IOpenable, IInteractable, UseCommand.cs, OpenCommand.cs, InteractCommand.cs | Unsupported actions are rejected when normal execution is reached. |
| AGB-RULE-005 | VERIFIED | Item.TryUse overrides, IOpenable.cs, IInteractable.cs, ItemUseTests.cs, InteractableTests.cs | Different object types provide distinct behavior through shared capabilities. |
| AGB-NFR-001 | VERIFIED | Program.cs, ICommand, InputTests.cs | Case-insensitive text-based interface. |
| AGB-NFR-002 | VERIFIED | Program.cs, concrete command classes, domain messages, GrueCommandTests.cs | Clear success, failure, hazard, defeat and Victory feedback. |
| AGB-NFR-003 | VERIFIED | ICommand.HasValidArguments, UseCommand.TryParseArguments, GrueCommandTests.cs, MapCommandTests.cs | Unknown verbs, malformed commands and unavailable targets handled without unexpected crashes. |
| AGB-NFR-004 | VERIFIED | README.MD, automated tests, manual demonstration scenarios, FinalScenarioTests.cs | Repeatable paths cover successful adventure, darkness, creature defeat, interaction, persistence and voluntary termination. |
| AGB-NFR-005 | VERIFIED | Solution, source project, test project, .gitignore, README.MD | Reproducible restore, build, test, run and publish instructions. |
| AGB-NFR-006 | VERIFIED | ICommand.DescribeInterruptedAttempt, concrete command classes, GrueCommandTests.cs, FinalScenarioTests.cs | Context-sensitive Grue narration without reporting interrupted actions as successful. |

## Lesson 01 — Verification Results

- Build: PASSED — 0 errors.
- Automated tests: PASSED — 21/21.
- Manual tests: PASSED.

## Lesson 02 — Verification Results

- Build: PASSED — 0 errors.
- Automated tests: PASSED — 32/32.
- Manual tests: PASSED.

## Lesson 03 — Verification Results

- Build: PASSED — 0 errors.
- Automated tests: PASSED — 35/35.
- Manual tests: PASSED.

## Lesson 04 — Verification Results

- Build: PASSED — 0 errors.
- Automated tests: PASSED — 39/39.
- Manual tests: PASSED.

## Lesson 05 — Verification Results

- Build: PASSED — 0 errors.
- Automated tests: PASSED — 48/48.
- Manual tests: PASSED.

## Lesson 06 — Verification Results

- Build: PASSED — 0 errors.
- Automated tests: PASSED — 57/57.
- Manual tests: PASSED.

## Lesson 07 — Verification Results

- Build: PASSED — 0 errors.
- Automated tests: PASSED — 65/65.
- Manual tests: PASSED.

## Lesson 08 — Verification Results

- Build: PASSED — 0 errors.
- Automated tests: PASSED — 76/76.
- Manual tests: PASSED.

## Lesson 09 — Verification Results

- Build: PASSED — 0 errors.
- Automated tests: PASSED — 87/87.
- Manual tests: PASSED.

## Lesson 10 — Verification Results

- Build: PASSED — 0 errors.
- Automated tests: PASSED — 98/98.
- Manual tests: PASSED.

## Final Capstone — Additional Requirements

| Scenario | Evidence | Status |
|---|---|---|
| Initially unlocked and closed Wooden Door | FinalScenarioTests.cs | VERIFIED |
| Alternative exit in unlit darkness | FinalScenarioTests.cs | VERIFIED |
| TAKE dropped inactive Lamp in darkness | FinalScenarioTests.cs | VERIFIED |
| USE dropped inactive Lamp in darkness | FinalScenarioTests.cs | VERIFIED |
| Interrupted DROP narration | FinalScenarioTests.cs | VERIFIED |

## Bonus Feature — Dungeon Map

| Feature | Evidence | Status |
|---|---|---|
| MAP command registration | ICommand.cs, Program.cs | VERIFIED |
| Fixed ASCII dungeon layout | MapCommand.cs | VERIFIED |
| Current player location | MapCommand.cs, MapCommandTests.cs | VERIFIED |
| Dynamic door and exit states | MapCommand.cs, MapCommandTests.cs | VERIFIED |
| Lever-enabled passage | MapCommandTests.cs | VERIFIED |
| Goblin guard removal | MapCommandTests.cs | VERIFIED |
| Darkness and Grue precedence | MapCommandTests.cs | VERIFIED |
| Malformed MAP rejection | MapCommandTests.cs | VERIFIED |

## Final Baseline Demonstration

| GDD Scenario | Status |
|---|---|
| 9.1 Successful Adventure | VERIFIED |
| 9.2 Darkness and Grue Defeat | VERIFIED |
| 9.3 Goblin Defeat | VERIFIED |
| 9.4 Command and Object Interaction | VERIFIED |
| 9.5 World-State Persistence | VERIFIED |
| 9.6 Voluntary Termination | VERIFIED |

## Final Verification Results

- Restore: PASSED.
- Build: PASSED — 0 errors.
- Inherited lesson tests: 98.
- Additional baseline tests: 5.
- Bonus MAP tests: 4.
- Total automated tests: PASSED — 107/107.
- Manual baseline scenarios: PASSED.
- Bonus MAP demonstration: PASSED.
- Publish: PASSED.
- Published application execution: PASSED.

## Final Documentation

- README.MD includes clone, restore, build, test, run and deployment instructions.
- RTM.MD includes all GDD requirements and verification evidence.
- Repository preserves all ten incremental lesson checkpoints.
- Main branch contains the final Capstone implementation and MAP bonus.


## Final Delivery

- Public repository and fresh-clone verification: VERIFIED.
- Gameplay demonstration video: PENDING.
- Code walkthrough video: PENDING.
- Reviewed closed captions and submission links: PENDING.
