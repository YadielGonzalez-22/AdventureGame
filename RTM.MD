# Adventure Game — Requirement Traceability Matrix (RTM)

## Current checkpoint: Lesson 05 — Lamp

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Room.cs, RoomTests.cs, RoomConnectionTests.cs | Three interconnected rooms. |
| AGB-FR-002 | VERIFIED | Program.HasLight, ShowRoom, GoCommand.cs, LookCommand.cs, LampTests.cs | Room descriptions and contents depend on available light. |
| AGB-FR-003 | PARTIAL | GoCommand.cs, Player.TryMove, PlayerTests.cs, CommandDispatchTests.cs | Movement and return direction preserved. Door blocking pending. |
| AGB-FR-004 | PARTIAL | GoCommand.cs, PlayerTests.cs, DarknessStateTests.cs | Rejected movement preserves location and return direction. |
| AGB-FR-005 | VERIFIED | Room.IsLit, Program.HasLight, ShowRoom, LampTests.cs | Dark-room contents are concealed unless illumination is available. |
| AGB-FR-006 | VERIFIED | Program.cs, Player.ReturnDirection, GrueCommandTests.cs | Grue hazard, safe retreat and carried Lamp reactivation. |
| AGB-FR-007 | VERIFIED | Lamp.cs, Lamp.Toggle, UseCommand.cs, LampTests.cs | Carried or dropped active Lamp illuminates its room. |
| AGB-FR-008 | VERIFIED | Room.Items, PlaceItem, ItemTests.cs, LampTests.cs | Multiple collectible items and specialized Lamp objects. |
| AGB-FR-009 | VERIFIED | TakeCommand.cs, Player.TryTake, TakeTests.cs, LampTests.cs | Collect original item references from the current room. |
| AGB-FR-010 | VERIFIED | InventoryCommand.cs, Player.Inventory, ShowInventory, TakeTests.cs | Multiple carried items and inventory display. |
| AGB-FR-011 | VERIFIED | DropCommand.cs, Player.TryDrop, LampTests.cs | Dropped items retain identity and state. |
| AGB-FR-012 | PARTIAL | UseCommand.cs, Player.FindItem, LampTests.cs | USE implemented for carried Lamp. Other usable items pending. |
| AGB-FR-013 | PARTIAL | UseCommand.cs, Lamp.Toggle | Lamp-specific use and unsupported-use feedback. Potions and weapons pending. |
| AGB-FR-014 | PENDING | — | |
| AGB-FR-015 | PENDING | — | |
| AGB-FR-016 | PENDING | — | |
| AGB-FR-017 | PENDING | — | |
| AGB-FR-018 | PENDING | — | |
| AGB-FR-019 | PENDING | — | |
| AGB-FR-020 | PENDING | — | |
| AGB-FR-021 | PENDING | — | |
| AGB-FR-022 | PENDING | — | |
| AGB-FR-023 | PENDING | — | |
| AGB-FR-024 | PARTIAL | Program.cs, GrueCommandTests.cs | Grue defeat ends the game. Other defeat conditions pending. |
| AGB-FR-025 | VERIFIED | Program.cs, QUIT, NormalizeInput, GrueCommandTests.cs | Voluntary termination in lit and dark rooms. |
| AGB-RULE-001 | PARTIAL | Room.PlaceItem, initial placement, ItemTests.cs, LampTests.cs | Item transfers preserve location membership. Cross-room setup duplicates are not prevented. |
| AGB-RULE-002 | VERIFIED | Player.TryTake, Player.TryDrop, TakeTests.cs, LampTests.cs | Original item references and Lamp state are preserved. |
| AGB-RULE-003 | PARTIAL | RoomTests.cs, PlayerTests.cs, TakeTests.cs, LampTests.cs | Room, inventory and Lamp state persist across commands. |
| AGB-RULE-004 | PARTIAL | UseCommand.cs, Player.FindItem, LampTests.cs | Carried Lamp use is supported. Additional item-use behavior pending. |
| AGB-RULE-005 | PARTIAL | UseCommand.cs, GrueCommandTests.cs | Unsupported or unavailable item use is handled when normal execution is reached. |
| AGB-NFR-001 | VERIFIED | Program.cs, ICommand, InputTests.cs | Case-insensitive text-based interface. |
| AGB-NFR-002 | PARTIAL | Program.cs, concrete command classes, Lamp.Toggle | Feedback for movement, transfers, USE, light loss and defeat. |
| AGB-NFR-003 | PARTIAL | ICommand.HasValidArguments, UseCommand.cs, GrueCommandTests.cs | Invalid syntax is rejected before hazard evaluation. |
| AGB-NFR-004 | PENDING | — | |
| AGB-NFR-005 | PARTIAL | C# application, xUnit project, dotnet build, dotnet test, dotnet run | Build and testing supported. Final repository delivery pending. |
| AGB-NFR-006 | VERIFIED | ICommand.DescribeInterruptedAttempt, UseCommand.cs, GrueCommandTests.cs | Context-sensitive Grue narration including USE attempts. |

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
