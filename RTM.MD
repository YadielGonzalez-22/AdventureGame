# Adventure Game — Requirement Traceability Matrix (RTM)

## Current checkpoint: Lesson 07 — Levers and World-State

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Room.cs, RoomTests.cs, RoomConnectionTests.cs, DoorTests.cs, LeverTests.cs | Five rooms, including Workshop connected through Lever activation. |
| AGB-FR-002 | VERIFIED | Program.HasLight, ShowRoom, LampTests.cs, DoorTests.cs, LeverTests.cs | Visible room descriptions, items, Door states and Lever status. |
| AGB-FR-003 | VERIFIED | Player.TryMove, GoCommand.cs, PlayerTests.cs, DoorTests.cs, LeverTests.cs | Movement respects available exits, Door states and activated passages. |
| AGB-FR-004 | VERIFIED | Player.TryMove, PlayerTests.cs, DarknessStateTests.cs, DoorTests.cs, LeverTests.cs | Failed movement preserves location and return direction. |
| AGB-FR-005 | VERIFIED | Room.IsLit, Program.HasLight, ShowRoom, LampTests.cs, DoorTests.cs | Dark-room contents remain concealed without illumination. |
| AGB-FR-006 | VERIFIED | Program.cs, Player.ReturnDirection, GrueCommandTests.cs | Centralized Grue precedence, safe retreat and Lamp reactivation. |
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
| AGB-FR-017 | VERIFIED | Lever.cs, Room.PlaceLever, Room.FindLever, InteractCommand.cs, LeverTests.cs, GrueCommandTests.cs | INTERACT enables a persistent reciprocal passage once. Repeated activation changes nothing. |
| AGB-FR-018 | PENDING | — | |
| AGB-FR-019 | PENDING | — | |
| AGB-FR-020 | PENDING | — | |
| AGB-FR-021 | PENDING | — | |
| AGB-FR-022 | PENDING | — | |
| AGB-FR-023 | PENDING | — | |
| AGB-FR-024 | PARTIAL | Program.cs, GrueCommandTests.cs | Grue defeat ends the game. Other defeat conditions pending. |
| AGB-FR-025 | VERIFIED | Program.cs, QUIT, NormalizeInput, GrueCommandTests.cs | Voluntary termination in lit and dark rooms. |
| AGB-RULE-001 | PARTIAL | Room.PlaceItem, Room.PlaceLever, ItemTests.cs, LampTests.cs, DoorTests.cs, LeverTests.cs | Item and Lever locations preserved. Cross-room setup uniqueness remains a design invariant. |
| AGB-RULE-002 | VERIFIED | Player.TryTake, Player.TryDrop, TakeTests.cs, LampTests.cs, DoorTests.cs | Original item references and specialized state preserved. |
| AGB-RULE-003 | PARTIAL | Room.Connect, Room.AttachDoor, Door.TryOpen, Lever.TryActivate, LeverTests.cs | Persistent room connections, inventory, Lamp, Door and Lever state. |
| AGB-RULE-004 | PARTIAL | UseCommand.cs, OpenCommand.cs, InteractCommand.cs, LeverTests.cs | Unsupported actions and unavailable interaction targets are rejected normally. |
| AGB-RULE-005 | PARTIAL | UseCommand.cs, GrueCommandTests.cs | Unsupported or unavailable item use is handled during normal execution. |
| AGB-NFR-001 | VERIFIED | Program.cs, ICommand, InputTests.cs | Case-insensitive text-based interface. |
| AGB-NFR-002 | PARTIAL | Program.cs, concrete command classes, Lever.TryActivate, LeverTests.cs | Clear movement, transfers, Door, Lever and defeat feedback. |
| AGB-NFR-003 | PARTIAL | ICommand.HasValidArguments, InteractCommand.cs, GrueCommandTests.cs | Malformed commands rejected before hazard evaluation. |
| AGB-NFR-004 | PENDING | — | |
| AGB-NFR-005 | PARTIAL | C# application, xUnit project, dotnet build, dotnet test, dotnet run | Build and testing supported. Final repository delivery pending. |
| AGB-NFR-006 | VERIFIED | ICommand.DescribeInterruptedAttempt, InteractCommand.cs, GrueCommandTests.cs | Context-sensitive Grue narration including INTERACT attempts. |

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
