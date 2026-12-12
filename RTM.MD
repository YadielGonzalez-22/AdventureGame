# Adventure Game — Requirement Traceability Matrix (RTM)

## Current checkpoint: Lesson 03 — State, Darkness, and the Grue

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Room.cs, RoomTests.cs, RoomConnectionTests.cs | Three interconnected rooms. |
| AGB-FR-002 | PARTIAL | Program.cs, ShowRoom, manual LOOK | Lit-room descriptions and guarded dark-room displays. Active illumination pending. |
| AGB-FR-003 | PARTIAL | Player.TryMove, PlayerTests.cs, DarknessStateTests.cs | Movement and return direction tracking. Door blocking pending. |
| AGB-FR-004 | PARTIAL | PlayerTests.cs, DarknessStateTests.cs | Rejected movement preserves location and return direction. |
| AGB-FR-005 | PARTIAL | Room.IsLit, ShowRoom, DarknessStateTests.cs | Dark rooms conceal descriptions and contents. Lamp illumination pending. |
| AGB-FR-006 | PARTIAL | Player.ReturnDirection, Program.cs, GrueCommandTests.cs | Unsafe attempts in darkness cause defeat. Actual retreat and QUIT are safe. Lamp exceptions pending. |
| AGB-FR-007 | PENDING | — | |
| AGB-FR-008 | VERIFIED | Room.Items, PlaceItem, ShowRoom, ItemTests.cs | Multiple collectible items in a room. |
| AGB-FR-009 | VERIFIED | Player.TryTake, TakeTests.cs, manual TAKE | Current-room item selection. |
| AGB-FR-010 | VERIFIED | Player.Inventory, ShowInventory, TakeTests.cs | Multiple carried items and inventory display. |
| AGB-FR-011 | VERIFIED | Player.TryDrop, Room.PlaceItem, TakeTests.cs | Transfer items to the current room. |
| AGB-FR-012 | PENDING | — | |
| AGB-FR-013 | PENDING | — | |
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
| AGB-FR-024 | PARTIAL | Program.cs, GrueCommandTests.cs | Grue defeat ends the command loop. Other defeat conditions pending. |
| AGB-FR-025 | IMPLEMENTED—UNVERIFIED | Program.cs, QUIT, NormalizeInput, manual QUIT and EOF | Voluntary termination in lit and dark rooms. |
| AGB-RULE-001 | PARTIAL | Initial placement, ItemTests.cs, TakeTests.cs | Cross-room setup duplicates are not prevented. |
| AGB-RULE-002 | VERIFIED | Player.TryTake, Player.TryDrop, TakeTests.cs | Original item references are transferred. |
| AGB-RULE-003 | PARTIAL | RoomTests.cs, PlayerTests.cs, TakeTests.cs, DarknessStateTests.cs | Persistent room and inventory collections and movement history. |
| AGB-RULE-004 | PENDING | — | |
| AGB-RULE-005 | PENDING | — | |
| AGB-NFR-001 | VERIFIED | Program.cs, InputTests.cs, manual command scenarios | Case-insensitive text-based interface. |
| AGB-NFR-002 | PARTIAL | Program.cs, Player.cs, TryTake, TryDrop | Success, rejection, darkness and defeat messages. |
| AGB-NFR-003 | PARTIAL | InputTests.cs, TakeTests.cs, GrueCommandTests.cs | Syntax validation occurs before hazard evaluation. |
| AGB-NFR-004 | PENDING | — | |
| AGB-NFR-005 | PENDING | — | |
| AGB-NFR-006 | IMPLEMENTED—UNVERIFIED | Program.DescribeGrueEncounter, manual GO, DROP and INVENTORY | Command-sensitive Grue encounter narration. |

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
