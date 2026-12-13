# Adventure Game — Requirement Traceability Matrix (RTM)

## Current checkpoint: Lesson 08 — Goblins

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Room.cs, RoomTests.cs, RoomConnectionTests.cs, DoorTests.cs, LeverTests.cs | Six rooms, including Workshop and Inner Hall. |
| AGB-FR-002 | VERIFIED | Program.HasLight, ShowRoom, LampTests.cs, DoorTests.cs, LeverTests.cs, GoblinTests.cs | Visible room descriptions, items, Doors, Levers and creatures. |
| AGB-FR-003 | VERIFIED | Player.TryMove, GoCommand.cs, DoorTests.cs, LeverTests.cs, GoblinTests.cs | Movement respects available exits, Door states and Goblin guards. |
| AGB-FR-004 | VERIFIED | Player.TryMove, PlayerTests.cs, DarknessStateTests.cs, DoorTests.cs, GoblinTests.cs | Failed movement preserves location and return direction. Goblin encounters may change health. |
| AGB-FR-005 | VERIFIED | Room.IsLit, Program.HasLight, ShowRoom, LampTests.cs, GoblinTests.cs | Dark-room descriptions, items and creatures remain concealed. |
| AGB-FR-006 | VERIFIED | Program.cs, Player.Defeat, Player.ReturnDirection, GrueCommandTests.cs | Grue precedence, safe retreat and Lamp reactivation preserved. |
| AGB-FR-007 | VERIFIED | Lamp.cs, Lamp.Toggle, UseCommand.cs, LampTests.cs | Carried or dropped active Lamp illuminates its room. |
| AGB-FR-008 | VERIFIED | Room.Items, PlaceItem, ItemTests.cs, LampTests.cs | Multiple collectible items, including Lamp and Iron Key. |
| AGB-FR-009 | VERIFIED | TakeCommand.cs, Player.TryTake, TakeTests.cs, DoorTests.cs | Collect original item references from the current room. |
| AGB-FR-010 | VERIFIED | InventoryCommand.cs, Player.Inventory, ShowInventory, TakeTests.cs | Multiple carried items and inventory display. |
| AGB-FR-011 | VERIFIED | DropCommand.cs, Player.TryDrop, LampTests.cs | Dropped items retain identity and state. |
| AGB-FR-012 | PARTIAL | UseCommand.cs, Player.FindItem, LampTests.cs | USE implemented for carried Lamp. Other usable items pending. |
| AGB-FR-013 | PARTIAL | UseCommand.cs, Lamp.Toggle | Lamp-specific use and unsupported-use feedback. Potions and weapons pending. |
| AGB-FR-014 | PARTIAL | Door.cs, Door.IsLocked, Door.IsOpen, DoorTests.cs | Locked Door implemented. Treasure Chest pending. |
| AGB-FR-015 | PARTIAL | Door.TryOpen, OpenCommand.cs, DoorTests.cs, GrueCommandTests.cs | Exact carried Key unlocks and opens Door without consumption. Treasure Chest pending. |
| AGB-FR-016 | PARTIAL | Door.TryOpen, OpenCommand.cs, DoorTests.cs | Unlocked and repeated Door opening supported. Other openable objects pending. |
| AGB-FR-017 | VERIFIED | Lever.cs, Room.PlaceLever, Room.FindLever, InteractCommand.cs, LeverTests.cs | INTERACT enables a persistent reciprocal passage once. Repeated activation changes nothing. |
| AGB-FR-018 | PARTIAL | Room.Goblins, Room.PlaceGoblin, Room.FindGoblin, GoblinTests.cs | Rooms support multiple Goblins guarding distinct exits. Broader creature variety remains. |
| AGB-FR-019 | PARTIAL | Goblin.cs, Goblin.GuardedDirection, Room.FindGuard, GoblinTests.cs | Goblin guards a designated existing exit. Defeated-Goblin behavior pending. |
| AGB-FR-020 | PARTIAL | PlayerHealth.cs, Player.ReceiveGoblinAttack, Goblin.TryBlockPassage, GoblinTests.cs, GrueCommandTests.cs | Healthy player becomes Wounded; second attack causes defeat. Weapon-based Goblin removal pending. |
| AGB-FR-021 | PENDING | — | |
| AGB-FR-022 | PENDING | — | |
| AGB-FR-023 | PENDING | — | |
| AGB-FR-024 | VERIFIED | Player.IsDefeated, Player.Defeat, Program.cs, GoblinTests.cs, GrueCommandTests.cs | Fatal Goblin and Grue encounters terminate the game. |
| AGB-FR-025 | VERIFIED | Program.cs, QUIT, NormalizeInput, GrueCommandTests.cs | Voluntary termination in lit and dark rooms. |
| AGB-RULE-001 | PARTIAL | Room.PlaceItem, Room.PlaceLever, Room.PlaceGoblin, LeverTests.cs, GoblinTests.cs | Item, Lever and Goblin locations preserved. Cross-room setup uniqueness remains a design invariant. |
| AGB-RULE-002 | VERIFIED | Player.TryTake, Player.TryDrop, TakeTests.cs, LampTests.cs, DoorTests.cs | Original item references and specialized state preserved. |
| AGB-RULE-003 | PARTIAL | Room.Connect, Door.TryOpen, Lever.TryActivate, Player.Health, GoblinTests.cs | Persistent room connections, inventory, Lamp, Door, Lever and Player health state. |
| AGB-RULE-004 | PARTIAL | UseCommand.cs, OpenCommand.cs, InteractCommand.cs, LeverTests.cs | Unsupported actions and unavailable interaction targets are rejected normally. |
| AGB-RULE-005 | PARTIAL | UseCommand.cs, GrueCommandTests.cs | Unsupported or unavailable item use is handled during normal execution. |
| AGB-NFR-001 | VERIFIED | Program.cs, ICommand, InputTests.cs | Case-insensitive text-based interface. |
| AGB-NFR-002 | PARTIAL | Program.cs, GoCommand.cs, Goblin.TryBlockPassage, GoblinTests.cs | Clear movement, transfer, lighting, interaction, wound and defeat feedback. |
| AGB-NFR-003 | PARTIAL | ICommand.HasValidArguments, GrueCommandTests.cs, GoblinTests.cs | Malformed commands rejected before hazard evaluation. Terminal encounters stop command processing. |
| AGB-NFR-004 | PENDING | — | |
| AGB-NFR-005 | PARTIAL | C# application, xUnit project, dotnet build, dotnet test, dotnet run | Build and testing supported. Final repository delivery pending. |
| AGB-NFR-006 | VERIFIED | ICommand.DescribeInterruptedAttempt, concrete command classes, GrueCommandTests.cs | Context-sensitive Grue narration preserved. |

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
