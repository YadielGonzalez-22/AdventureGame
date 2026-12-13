# Adventure Game

## COMP2400 — Capstone Project

**Author:** Yadiel Gonzalez

## Project Description

Adventure Game is a text-based dungeon adventure developed in C# using object-oriented programming principles.

The player explores interconnected rooms, collects items, unlocks doors, activates mechanisms, manages illumination, fights creatures, and searches for hidden treasure.

The objective is to collect the Treasure while surviving the dungeon's hazards.

## Requirements

- Git.
- A .NET SDK compatible with the target framework specified in the project files.
- A terminal or command prompt.
- Visual Studio Code is recommended for development and debugging.

## Clone the Repository

```bash
git clone https://github.com/YadielGonzalez-22/AdventureGame.git
cd AdventureGame
```

## Restore Dependencies

```bash
dotnet restore
```

## Build

```bash
dotnet build
```

## Run Automated Tests

```bash
dotnet test
```

## Run the Game

```bash
dotnet run --project src/AdventureGame
```

## Publish and Deploy

Create a Release version:

```bash
dotnet publish src/AdventureGame/AdventureGame.csproj -c Release -o publish
```

Run the published application:

```bash
dotnet publish/AdventureGame.dll
```

The published application requires a compatible .NET runtime.

## Supported Commands

| Command | Description |
|---|---|
| GO NORTH | Move north. |
| GO SOUTH | Move south. |
| GO EAST | Move east. |
| GO WEST | Move west. |
| LOOK | Inspect the current room. |
| TAKE object | Collect an item. |
| DROP object | Drop a carried item. |
| INVENTORY | Display carried items. |
| USE object | Use a carried item. |
| USE object ON target | Use an item on a named target. |
| OPEN object | Open a door or container. |
| INTERACT object | Activate a mechanism. |
| MAP | Display the dungeon map and current location. |
| QUIT | End the game voluntarily. |

Commands are case-insensitive and support multiword object names.

## Dungeon

| Room | Main Contents |
|---|---|
| Entrance | Starting room. |
| Gallery | Old Coin, Copper Ring, Lamp, Iron Door. |
| Archive | Dark room, Iron Key, Brass Token, Wooden Door. |
| Side Chamber | Spare Lamp. |
| Storage | Weapon and Lever. |
| Workshop | Potion and Goblin. |
| Inner Hall | Chest Key and Treasure Chest. |

## Game Mechanics

- Closed doors block movement.
- Locked objects require compatible keys.
- Keys are not consumed when used.
- Wooden Door begins closed but unlocked.
- An active Lamp illuminates its current room.
- Unsafe gameplay commands in unlit darkness trigger the Grue.
- Safe retreat and carried Lamp reactivation are permitted in darkness.
- The Lever enables a previously unavailable passage.
- The first Goblin attack wounds the Player.
- A second attack while Wounded causes defeat.
- Potion heals a Wounded Player and is consumed on successful use.
- Potion is retained when used while Healthy.
- Weapon defeats a named Goblin in the current room.
- Opening the Treasure Chest releases the Treasure.
- Collecting the designated Treasure wins the game.

## Baseline Demonstration Scenarios

Start a fresh game for each independent scenario.

### 1. Successful Adventure

```text
GO NORTH
MAP
Go EaSt
LOOK
TAKE OLD COIN
TAKE COPPER RING
INVENTORY
DROP OLD COIN
GO WEST
GO EAST
TAKE OLD COIN
GO EAST
OPEN IRON DOOR
TAKE LAMP
USE LAMP
GO NORTH
LOOK
TAKE IRON KEY
GO WEST
OPEN WOODEN DOOR
GO WEST
TAKE SPARE LAMP
GO EAST
GO SOUTH
OPEN IRON DOOR
OPEN IRON DOOR
INVENTORY
GO EAST
TAKE WEAPON
TAKE LEVER
GO NORTH
MAP
INTERACT LEVER
INTERACT LEVER
MAP
GO NORTH
TAKE POTION
USE POTION
USE POTION ON GOBLIN
USE WEAPON
USE WEAPON ON UNKNOWN
GO EAST
USE POTION
USE WEAPON ON GOBLIN
LOOK
MAP
GO EAST
GO WEST
GO SOUTH
GO WEST
GO EAST
GO NORTH
GO EAST
MAP
TAKE TREASURE
OPEN TREASURE CHEST
TAKE CHEST KEY
OPEN TREASURE CHEST
OPEN TREASURE CHEST
LOOK
INVENTORY
TAKE TREASURE
```

Expected final result:

```text
You take the Treasure.
You recovered the Treasure. Victory!
```

### 2. Darkness and Grue Defeat

#### Safe Retreat

```text
GO EAST
GO NORTH
GO SOUTH
QUIT
```

#### Lamp Reactivation and Dropped Lamp

```text
GO EAST
TAKE LAMP
GO NORTH
USE LAMP
LOOK
USE LAMP
USE LAMP
LOOK
DROP LAMP
LOOK
USE LAMP
TAKE LAMP
GO SOUTH
DROP LAMP
GO NORTH
FLY NORTH
LOOK EXTRA
GO SOUTH
QUIT
```

#### Unavailable Action in Darkness

```text
GO EAST
GO NORTH
DROP MICROPHONE
```

Expected: Grue defeat before normal action feedback.

#### Available Item in Darkness

```text
GO EAST
GO NORTH
TAKE BRASS TOKEN
```

Expected: Grue defeat before the item is collected.

#### Alternative Exit in Darkness

```text
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
OPEN WOODEN DOOR
USE LAMP
GO WEST
```

Expected: Grue defeat because WEST is not the actual entry route.

#### Dropped Inactive Lamp

```text
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
OPEN WOODEN DOOR
GO WEST
TAKE SPARE LAMP
USE SPARE LAMP
GO EAST
USE LAMP
DROP LAMP
USE SPARE LAMP
TAKE LAMP
```

Repeat in a fresh game, replacing the last command with USE LAMP.

Both attempts must result in Grue defeat.

### 3. Goblin Defeat

```text
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
GO EAST
INTERACT LEVER
GO NORTH
GO EAST
GO EAST
```

Expected: the first attack wounds the Player and the second attack ends the game.

### 4. Command and Object Interaction

```text
Go EaSt
LOOK EXTRA
GO
GO UP
FLY NORTH
USE WEAPON ON
USE ON GOBLIN
USE WEAPON ON GOBLIN ON OTHER
TAKE OLD COIN
USE OLD COIN
USE MICROPHONE
USE LAMP
TAKE LAMP
USE LAMP ON GOBLIN
QUIT
```

Expected: appropriate syntax and unavailable or unsupported action feedback without unexpected crashes.

### 5. World-State Persistence

The successful adventure scenario includes:

- Taking, dropping, leaving, returning, and recovering an item.
- Revisiting an unlocked Door.
- Revisiting a defeated Goblin's room.
- Traversing a previously activated Lever passage.
- Repeated OPEN and INTERACT commands.

Previous state changes must remain in effect.

### 6. Voluntary Termination

From Entrance:

```text
QUIT
```

From a fresh game in unlit darkness:

```text
GO EAST
GO NORTH
QUIT
```

Expected: normal voluntary termination in both cases.

## Bonus Feature — Dungeon Map

The MAP command displays a fixed ASCII drawing of the dungeon.

It also displays dynamic information:

- The player's current location.
- Available exits.
- Closed and locked doors.
- Guarded passages.
- Passages enabled by the Lever.

MapCommand implements the ICommand interface.

The drawing represents the designed dungeon layout, including the potential Lever-controlled passage. The current exit information reflects the actual game state.

MAP respects the existing darkness and Grue rules.

### Bonus Demonstration

Use MAP at Entrance and Gallery.

Use MAP in Storage before and after activating the Lever.

Use MAP in Workshop before and after defeating the Goblin.

Observe the current location and changing exit states.

## Object-Oriented Programming Concepts

### Encapsulation

Room and Player protect internal collections through read-only views and controlled operations.

Private setters protect object state.

### Inheritance

Lamp, Potion, and Weapon inherit from Item.

### Abstraction and Interfaces

- ICommand defines gameplay command behavior.
- IOpenable defines the opening capability.
- IInteractable defines the interaction capability.

### Polymorphism

Program executes commands through ICommand references.

UseCommand delegates specialized item behavior through the virtual Item.TryUse method and its overrides.

Door and TreasureChest implement IOpenable.

Lever implements IInteractable.

### Object Identity

Items retain their original references when transferred between Room and Player.

The same Treasure moves from TreasureChest to Room.Items and then to Player.Inventory.

Victory depends on possession of the designated Treasure reference.

## Testing

The solution includes xUnit automated tests covering:

- Room connections and movement.
- Inventory and item transfers.
- Darkness and Grue behavior.
- Command validation and dispatch.
- Lamps.
- Doors and keys.
- Interactive mechanisms.
- Goblin encounters.
- Potions and weapons.
- Treasure Chest and Victory.
- Additional baseline requirements.
- Bonus MAP command.

The final expected test count is 107.

## Development History

The project was developed incrementally through ten lessons:

1. Dungeon and Player
2. Items and Inventory
3. Darkness and Grue
4. Command Refactoring
5. Lamp
6. Doors, Keys and Locks
7. Levers
8. Goblins
9. Potions and Weapons
10. Treasure Chests and Victory

The main branch integrates the final Capstone requirements and the bonus feature.

## Requirement Traceability

See [RTM.MD](RTM.MD) for the GDD requirement traceability matrix and verification evidence.

## Academic Project

Developed for COMP2400 following the assigned Adventure Game lessons and Capstone requirements.
