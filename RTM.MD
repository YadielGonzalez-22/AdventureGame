# Adventure Game — Requirement Traceability Matrix (RTM)

## Current checkpoint: Lesson 09 — Potions and Weapons

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Room.cs, RoomTests.cs, RoomConnectionTests.cs, DoorTests.cs, LeverTests.cs | Six rooms, including Workshop and Inner Hall. |
| AGB-FR-002 | VERIFIED | Program.HasLight, ShowRoom, LampTests.cs, DoorTests.cs, LeverTests.cs, GoblinTests.cs | Visible room descriptions, items, Doors, Levers and creatures. |
| AGB-FR-003 | VERIFIED | Player.TryMove, GoCommand.cs, DoorTests.cs, GoblinTests.cs, ItemUseTests.cs | Movement respects exits, Doors and Goblin guards. Defeated Goblins no longer block movement. |
| AGB-FR-004 | VERIFIED | Player.TryMove, PlayerTests.cs, DarknessStateTests.cs, DoorTests.cs, GoblinTests.cs | Failed movement preserves location and return direction. Goblin encounters may change health. |
| AGB-FR-005 | VERIFIED | Room.IsLit, Program.HasLight, ShowRoom, LampTests.cs, GoblinTests.cs | Dark-room descriptions, items and creatures remain concealed. |
| AGB-FR-006 | VERIFIED | Program.cs, Player.Defeat, UseCommand.TryParseArguments, GrueCommandTests.cs | Grue precedence, safe retreat and untargeted Lamp reactivation preserved. |
| AGB-FR-007 | VERIFIED | Lamp.cs, Lamp.Toggle, Lamp.TryUse, LampTests.cs, ItemUseTests.cs | Carried or dropped active Lamp illuminates its room. |
| AGB-FR-008 | VERIFIED | Room.Items, PlaceItem, ItemTests.cs, ItemUseTests.cs | Multiple collectible items, including Lamp, Iron Key, Potion and Weapon. |
| AGB-FR-009 | VERIFIED | TakeCommand.cs, Player.TryTake, TakeTests.cs, ItemUseTests.cs | Collect original item references from the current room. |
| AGB-FR-010 | VERIFIED | InventoryCommand.cs, Player.Inventory, ShowInventory, ItemUseTests.cs | Multiple carried items and inventory display. Consumed Potion is removed. |
| AGB-FR-011 | VERIFIED | DropCommand.cs, Player.TryDrop, LampTests.cs, ItemUseTests.cs | Dropped items retain identity and specialized state. |
| AGB-FR-012 | VERIFIED | Item.TryUse, UseCommand.Execute, Player.FindItem, ItemUseTests.cs | USE dispatches to the selected carried Item with an optional target. |
| AGB-FR-013 | VERIFIED | Lamp.cs, Potion.cs, Weapon.cs, Player.TryRecoverWithPotion, ItemUseTests.cs | Lamp toggles, Potion heals and is consumed on success, Weapon defeats local Goblins. |
| AGB-FR-014 | PARTIAL | Door.cs, Door.IsLocked, Door.IsOpen, DoorTests.cs | Locked Door implemented. Treasure Chest pending. |
| AGB-FR-015 | PARTIAL | Door.TryOpen, OpenCommand.cs, DoorTests.cs, GrueCommandTests.cs | Exact carried Key unlocks and opens Door without consumption. Treasure Chest pending. |
| AGB-FR-016 | PARTIAL | Door.TryOpen, OpenCommand.cs, DoorTests.cs | Unlocked and repeated Door opening supported. Other openable objects pending. |
| AGB-FR-017 | VERIFIED | Lever.cs, Room.PlaceLever, Room.FindLever, InteractCommand.cs, LeverTests.cs | INTERACT enables a persistent reciprocal passage once. Repeated activation changes nothing. |
| AGB-FR-018 | PARTIAL | Room.Goblins, Room.PlaceGoblin, Room.RemoveGoblin, GoblinTests.cs, ItemUseTests.cs | Multiple Goblins can occupy a room and defeated Goblins are removed. Broader creature variety remains. |
| AGB-FR-019 | PARTIAL | Goblin.cs, Goblin.GuardedDirection, Room.FindGuard, Weapon.TryUse | Registered Goblins guard designated exits; defeated Goblins are removed. Grue behavior remains distinct. |
| AGB-FR-020 | VERIFIED | Player.ReceiveGoblinAttack, Goblin.TryBlockPassage, Weapon.TryUse, Room.RemoveGoblin, GoblinTests.cs, ItemUseTests.cs | Goblin wounds or defeats Player. Weapon defeats Goblin and removes its movement restriction. |
| AGB-FR-021 | PENDING | — | |
| AGB-FR-022 | PENDING | — | |
| AGB-FR-023 | PENDING | — | |
| AGB-FR-024 | VERIFIED | Player.IsDefeated, Player.Defeat, Program.cs, GoblinTests.cs, GrueCommandTests.cs | Fatal Goblin and Grue encounters terminate the game. |
| AGB-FR-025 | VERIFIED | Program.cs, QUIT, NormalizeInput, GrueCommandTests.cs | Voluntary termination in lit and dark rooms. |
| AGB-RULE-001 | PARTIAL | Room.PlaceItem, Room.PlaceLever, Room.PlaceGoblin, ItemUseTests.cs | Object locations and removal are controlled. Cross-room setup uniqueness remains a design invariant. |
| AGB-RULE-002 | VERIFIED | Player.TryTake, Player.TryDrop, Player.Carries, TakeTests.cs, ItemUseTests.cs | Original references preserved during transfers. Potion consumption removes the exact carried instance. |
| AGB-RULE-003 | PARTIAL | Room.Connect, Door.TryOpen, Lever.TryActivate, Player.Health, Room.RemoveGoblin, ItemUseTests.cs | Persistent world state, health, Potion consumption and Goblin removal. Final treasure state pending. |
| AGB-RULE-004 | PARTIAL | Item.TryUse, UseCommand.cs, OpenCommand.cs, InteractCommand.cs, ItemUseTests.cs | Unsupported actions and unavailable targets are rejected normally. Final openable objects pending. |
| AGB-RULE-005 | VERIFIED | Item.TryUse, Lamp.TryUse, Potion.TryUse, Weapon.TryUse, ItemUseTests.cs | Different Item types respond differently through virtual dispatch. |
| AGB-NFR-001 | VERIFIED | Program.cs, ICommand, InputTests.cs | Case-insensitive text-based interface. |
| AGB-NFR-002 | PARTIAL | Program.cs, concrete command classes, ItemUseTests.cs, GrueCommandTests.cs | Clear movement, transfer, encounter, healing and Weapon feedback. |
| AGB-NFR-003 | PARTIAL | ICommand.HasValidArguments, UseCommand.TryParseArguments, GrueCommandTests.cs | Malformed commands rejected before hazard evaluation. Invalid USE targets handled normally. |
| AGB-NFR-004 | PARTIAL | GrueCommandTests.cs, ItemUseTests.cs, manual gameplay scenarios | Reproducible gameplay paths established. Complete victory demonstration pending. |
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

## Lesson 09 — Verification Results

- Build: PASSED — 0 errors.
- Automated tests: PASSED — 87/87.
- Manual tests: PASSED.
