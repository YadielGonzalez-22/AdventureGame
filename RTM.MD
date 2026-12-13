# Adventure Game — Requirement Traceability Matrix (RTM)

## Current checkpoint: Lesson 10 — Treasure Chests and Victory

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Room.cs, RoomTests.cs, RoomConnectionTests.cs, DoorTests.cs, LeverTests.cs | Six rooms with reciprocal connections and a Lever-enabled passage. |
| AGB-FR-002 | VERIFIED | Program.HasLight, ShowRoom, LampTests.cs, DoorTests.cs, LeverTests.cs, GoblinTests.cs, TreasureChestTests.cs | Visible room descriptions, exits, items, Doors, mechanisms, creatures and Chest state. |
| AGB-FR-003 | VERIFIED | Player.TryMove, GoCommand.cs, DoorTests.cs, LeverTests.cs, GoblinTests.cs, ItemUseTests.cs | Movement respects exits, Door states and Goblin guards. |
| AGB-FR-004 | VERIFIED | Player.TryMove, PlayerTests.cs, DarknessStateTests.cs, DoorTests.cs, GoblinTests.cs | Failed movement preserves location and return direction. |
| AGB-FR-005 | VERIFIED | Room.IsLit, Program.HasLight, ShowRoom, LampTests.cs, GoblinTests.cs, TreasureChestTests.cs | Darkness conceals room descriptions and contents. |
| AGB-FR-006 | VERIFIED | Program.cs, Player.Defeat, UseCommand.TryParseArguments, GrueCommandTests.cs | Grue precedence, safe retreat and untargeted Lamp reactivation. |
| AGB-FR-007 | VERIFIED | Lamp.cs, Lamp.Toggle, Lamp.TryUse, LampTests.cs, ItemUseTests.cs | Carried or dropped active Lamp illuminates its room. |
| AGB-FR-008 | VERIFIED | Room.Items, Room.PlaceItem, ItemTests.cs, ItemUseTests.cs | Multiple collectible items supported. |
| AGB-FR-009 | VERIFIED | TakeCommand.cs, Player.TryTake, TakeTests.cs, TreasureChestTests.cs | TAKE transfers the original collectible Item reference. |
| AGB-FR-010 | VERIFIED | InventoryCommand.cs, Player.Inventory, Program.ShowInventory, ItemUseTests.cs | Multiple carried items and inventory display. |
| AGB-FR-011 | VERIFIED | DropCommand.cs, Player.TryDrop, TakeTests.cs, LampTests.cs | DROP preserves Item identity and specialized state. |
| AGB-FR-012 | VERIFIED | Item.TryUse, UseCommand.Execute, Player.FindItem, ItemUseTests.cs | USE dispatches to the selected carried Item with an optional target. |
| AGB-FR-013 | VERIFIED | Lamp.cs, Potion.cs, Weapon.cs, Player.TryRecoverWithPotion, ItemUseTests.cs | Distinct Lamp, Potion and Weapon behavior through virtual dispatch. |
| AGB-FR-014 | PARTIAL | Door.cs, TreasureChest.cs, DoorTests.cs, TreasureChestTests.cs | Locked Door and Chest implemented. Unlocked closed Door supported and tested but not yet placed in the baseline dungeon. |
| AGB-FR-015 | VERIFIED | IOpenable.cs, Door.TryOpen, TreasureChest.TryOpen, Player.Carries, DoorTests.cs, TreasureChestTests.cs | Exact compatible carried Keys unlock objects without being consumed. |
| AGB-FR-016 | VERIFIED | IOpenable.cs, OpenCommand.cs, DoorTests.cs, TreasureChestTests.cs | Shared opening capability, unlocked opening and repeated OPEN feedback. |
| AGB-FR-017 | VERIFIED | IInteractable.cs, Lever.cs, InteractCommand.cs, Room.PlaceInteractable, LeverTests.cs, InteractableTests.cs | INTERACT enables a persistent passage. Repeated activation has no additional effect. |
| AGB-FR-018 | VERIFIED | Room.Goblins, Room.PlaceGoblin, Room.RemoveGoblin, GoblinTests.cs | Rooms support zero or more registered Goblins. |
| AGB-FR-019 | VERIFIED | Goblin.cs, Room.FindGuard, Program.cs, GoblinTests.cs, GrueCommandTests.cs | Goblins guard designated exits; Grue follows distinct darkness rules. |
| AGB-FR-020 | VERIFIED | Player.ReceiveGoblinAttack, Goblin.TryBlockPassage, Weapon.TryUse, Room.RemoveGoblin, GoblinTests.cs, ItemUseTests.cs | Goblin wounds or defeats Player; Weapon removes Goblin and unblocks its exit. |
| AGB-FR-021 | VERIFIED | TreasureChest.cs, Room.PlaceChest, Program.cs, TreasureChestTests.cs | Inner Hall contains a locked Chest holding the designated Treasure. |
| AGB-FR-022 | VERIFIED | TreasureChest.TryOpen, Room.PlaceItem, Player.TryTake, TreasureChestTests.cs | Treasure is released once and cannot be collected before opening. |
| AGB-FR-023 | VERIFIED | Program.Main, Player.Carries, TreasureChestTests.cs, GrueCommandTests.cs | Taking the designated Treasure ends the game in Victory. |
| AGB-FR-024 | VERIFIED | PlayerHealth.cs, Player.IsDefeated, Player.Defeat, Program.cs, GoblinTests.cs, GrueCommandTests.cs | Fatal Goblin and Grue encounters terminate gameplay. |
| AGB-FR-025 | VERIFIED | Program.cs, QUIT, NormalizeInput, GrueCommandTests.cs | Voluntary termination in lit and dark rooms. |
| AGB-RULE-001 | VERIFIED | Room placement methods, Program world setup, ItemUseTests.cs, TreasureChestTests.cs | Objects have valid locations. Unique initial placement is a dungeon-designer-enforced invariant. |
| AGB-RULE-002 | VERIFIED | Player.TryTake, Player.TryDrop, Player.Carries, TakeTests.cs, TreasureChestTests.cs | Original Item references are transferred without duplication. |
| AGB-RULE-003 | VERIFIED | Door.TryOpen, Lever.TryActivate, Player.Health, Room.RemoveGoblin, TreasureChest.TryOpen | Persistent Door, passage, inventory, health, creature and Chest state. |
| AGB-RULE-004 | VERIFIED | Item.TryUse, IOpenable, IInteractable, UseCommand.cs, OpenCommand.cs, InteractCommand.cs | Unsupported actions are rejected when normal execution is reached. |
| AGB-RULE-005 | VERIFIED | Item.TryUse overrides, IOpenable.cs, IInteractable.cs, ItemUseTests.cs, InteractableTests.cs | Different object types provide distinct behavior through shared capabilities. |
| AGB-NFR-001 | VERIFIED | Program.cs, ICommand, InputTests.cs | Case-insensitive text-based interface. |
| AGB-NFR-002 | VERIFIED | Program.cs, concrete command classes, domain messages, GrueCommandTests.cs | Clear success, failure, hazard, defeat and Victory feedback. |
| AGB-NFR-003 | VERIFIED | ICommand.HasValidArguments, UseCommand.TryParseArguments, GrueCommandTests.cs | Unknown verbs, malformed commands and unavailable targets handled without unexpected crashes. |
| AGB-NFR-004 | PARTIAL | Automated tests, winning route and manual scenarios | Repeatable paths established. Final baseline demonstration and unlocked Door scenario pending. |
| AGB-NFR-005 | PARTIAL | AdventureGame.slnx, C# application, xUnit project, dotnet build, dotnet test, dotnet run | Final README and repository submission pending. |
| AGB-NFR-006 | VERIFIED | ICommand.DescribeInterruptedAttempt, concrete command classes, GrueCommandTests.cs | Context-sensitive Grue narration. |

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

## Final Capstone Delivery

- Initially unlocked, closed Door in baseline dungeon: PENDING.
- README and build/run instructions: PENDING.
- Final baseline demonstration verification: PENDING.
- Final repository submission: PENDING.
- Gameplay demonstration video: PENDING.
- Code walkthrough video: PENDING.
