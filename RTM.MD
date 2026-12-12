# Adventure Game — Requirement Traceability Matrix (RTM)

## Current checkpoint: Lesson 02 — Items, Take, Drop, and Inventory

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Room.cs, RoomTests.cs, RoomConnectionTests.cs | Three interconnected rooms. |
| AGB-FR-002 | PARTIAL | Program.cs, ShowRoom, manual LOOK | Room descriptions and visible items. Darkness pending. |
| AGB-FR-003 | PARTIAL | Player.cs, TryMove, PlayerTests.cs | Basic movement implemented. Door blocking pending. |
| AGB-FR-004 | PARTIAL | PlayerTests.cs, TryMove | Invalid directions and missing exits are handled. |
| AGB-FR-005 | PENDING | — | |
| AGB-FR-006 | PENDING | — | |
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
| AGB-FR-024 | PENDING | — | |
| AGB-FR-025 | PARTIAL | Program.cs, QUIT | Voluntary termination in the current dungeon. |
| AGB-RULE-001 | PARTIAL | Initial placement, ItemTests.cs, TakeTests.cs | Cross-room setup duplicates are not prevented. |
| AGB-RULE-002 | VERIFIED | Player.TryTake, Player.TryDrop, TakeTests.cs | Original item references are transferred. |
| AGB-RULE-003 | PARTIAL | RoomTests.cs, PlayerTests.cs, TakeTests.cs | Persistent room and inventory collections. |
| AGB-RULE-004 | PENDING | — | |
| AGB-RULE-005 | PENDING | — | |
| AGB-NFR-001 | VERIFIED | Program.cs, InputTests.cs, manual command scenarios | Case-insensitive text-based interface. |
| AGB-NFR-002 | PARTIAL | Program.cs, Player.cs, TryTake, TryDrop | Success and rejection messages. |
| AGB-NFR-003 | PARTIAL | InputTests.cs, TakeTests.cs, manual tests | Input and target validation. |
| AGB-NFR-004 | PENDING | — | |
| AGB-NFR-005 | PENDING | — | |
| AGB-NFR-006 | PENDING | — | |

## Lesson 01 — Verification Results

- Build: PASSED — 0 errors.
- Automated tests: PASSED — 21/21.
- Manual tests: Record actual results.

## Lesson 02 — Verification Results

- Build: PASSED — 0 errors.
- Automated tests: PASSED — 32/32.
- Manual tests: Record actual results.
