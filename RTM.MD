# Adventure Game — Requirement Traceability Matrix (RTM)

## Current checkpoint: Lesson 06 — Doors, Keys, and Locks

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Room.cs, RoomTests.cs, RoomConnectionTests.cs, DoorTests.cs | Four interconnected rooms with reciprocal connections. |
| AGB-FR-002 | VERIFIED | Program.HasLight, ShowRoom, LookCommand.cs, LampTests.cs, DoorTests.cs | Visible room descriptions, items and Door states. |
| AGB-FR-003 | VERIFIED | Player.TryMove, GoCommand.cs, PlayerTests.cs, DoorTests.cs | Closed Doors block movement; open Doors permit traversal. |
| AGB-FR-004 | VERIFIED | Player.TryMove, PlayerTests.cs, DarknessStateTests.cs, DoorTests.cs | Failed movement preserves location and return direction. |
| AGB-FR-005 | VERIFIED | Room.IsLit, Program.HasLight, ShowRoom, LampTests.cs, DoorTests.cs | Dark-room contents remain concealed without illumination. |
| AGB-FR-006 | VERIFIED | Program.cs, Player.ReturnDirection, GrueCommandTests.cs | Grue precedence, safe retreat and carried Lamp reactivation preserved. |
| AGB-FR-007 | VERIFIED | Lamp.cs, Lamp.Toggle, UseCommand.cs, LampTests.cs | Carried or dropped active Lamp illuminates its room. |
| AGB-FR-008 | VERIFIED | Room.Items, PlaceItem, ItemTests.cs, LampTests.cs | Multiple collectible items, including Lamp and Iron Key. |
| AGB-FR-009 | VERIFIED | TakeCommand.cs, Player.TryTake, TakeTests.cs, DoorTests.cs | Collect original item references from the current room. |
| AGB-FR-010 | VERIFIED | InventoryCommand.cs, Player.Inventory, ShowInventory, TakeTests.cs | Multiple carried items and inventory display. |
| AGB-FR-011 | VERIFIED | DropCommand.cs, Player.TryDrop, LampTests.cs | Dropped items retain identity and state. |
| AGB-FR-012 | PARTIAL | UseCommand.cs, Player.FindItem, LampTests.cs | USE implemented for carried Lamp. Other usable items pending. |
| AGB-FR-013 | PARTIAL | UseCommand.cs, Lamp.Toggle | Lamp-specific use and unsupported-use feedback. Potions and weapons pending. |
| AGB-FR-014 | PARTIAL | Door.cs, Door.IsLocked, Door.IsOpen, DoorTests.cs | Locked Door implemented. Treasure Chest pending. |
| AGB-FR-015 | PARTIAL | Door.TryOpen, OpenCommand.cs, DoorTests.cs, GrueCommandTests.cs | Exact carried Key unlocks and opens Door without being consumed. Treasure Chest pending. |
| AGB-FR-016 | PARTIAL | Door.TryOpen, OpenCommand.cs, DoorTests.cs | Unlocked and repeated Door opening supported. Other openable objects pending. |
| AGB-FR-017 | PENDING | — | |
| AGB-FR-018 | PENDING | — | |
| AGB-FR-019 | PENDING | — | |
| AGB-FR-020 | PENDING | — | |
| AGB-FR-021 | PENDING | — | |
| AGB-FR-022 | PENDING | — | |
| AGB-FR-023 | PENDING | — | |
| AGB-FR-024 | PARTIAL | Program.cs, GrueCommandTests.cs | Grue defeat ends the game. Other defeat conditions pending. |
| AGB-FR-025 | VERIFIED | Program.cs, QUIT, NormalizeInput, GrueCommandTests.cs | Voluntary termination in lit and dark rooms. |
| AGB-RULE-001 | PARTIAL | Room.PlaceItem, ItemTests.cs, LampTests.cs, DoorTests.cs | Item locations and Key identity preserved. Cross-room setup duplicates are not prevented. |
| AGB-RULE-002 | VERIFIED | Player.TryTake, Player.TryDrop, TakeTests.cs, LampTests.cs, DoorTests.cs | Original item references and specialized state are preserved. |
| AGB-RULE-003 | PARTIAL | Room.AttachDoor, Door.TryOpen, PlayerTests.cs, LampTests.cs, DoorTests.cs | Persistent room, inventory, Lamp and shared Door state. |
| AGB-RULE-004 | PARTIAL | UseCommand.cs, OpenCommand.cs, Door.TryOpen, DoorTests.cs | Normal unsupported actions and incompatible Key attempts are rejected. |
| AGB-RULE-005 | PARTIAL | UseCommand.cs, GrueCommandTests.cs | Unsupported or unavailable item use is handled during normal execution. |
| AGB-NFR-001 | VERIFIED | Program.cs, ICommand, InputTests.cs | Case-insensitive text-based interface. |
| AGB-NFR-002 | PARTIAL | Program.cs, concrete command classes, Door.TryOpen, DoorTests.cs | Clear movement, transfer, lighting, Door and defeat feedback. |
| AGB-NFR-003 | PARTIAL | ICommand.HasValidArguments, OpenCommand.cs, GrueCommandTests.cs | Malformed OPEN and other invalid syntax rejected before hazard evaluation. |
| AGB-NFR-004 | PENDING | — | |
| AGB-NFR-005 | PARTIAL | C# application, xUnit project, dotnet build, dotnet test, dotnet run | Build and testing supported. Final repository delivery pending. |
| AGB-NFR-006 | VERIFIED | ICommand.DescribeInterruptedAttempt, OpenCommand.cs, GrueCommandTests.cs | Context-sensitive Grue narration including OPEN attempts. |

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
