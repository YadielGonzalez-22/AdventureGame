using System;
using static AdventureGame.Room;

namespace AdventureGame;

public class MapCommand : ICommand
{
	public string Verb => ICommand.MAP;

	public bool HasValidArguments(string[] words, out string message)
	{
		if (words.Length == 1)
		{
			message = string.Empty;
			return true;
		}

		message = "MAP takes no arguments.";
		return false;
	}

	public void Execute(Player player, string target)
	{
		if (!Program.HasLight(player))
		{
			Console.WriteLine("It is too dark to inspect the map.");
			return;
		}

		Console.WriteLine();
		Console.WriteLine("========================= DUNGEON MAP =========================");
		Console.WriteLine("                            NORTH");
		Console.WriteLine("                              ^");
		Console.WriteLine();
		Console.WriteLine("[Side Chamber]----------[Archive]           [Workshop]----------[Inner Hall]");
		Console.WriteLine("                            |                   :");
		Console.WriteLine("                            |                   :");
		Console.WriteLine("  [Entrance]------------[Gallery]-----------[Storage]");
		Console.WriteLine();
		Console.WriteLine(": = Lever-controlled passage");
		Console.WriteLine("Connections may be closed or guarded.");
		Console.WriteLine();
		Console.WriteLine($"Current location: {player.CurrentRoom.Name}");
		Console.WriteLine("Current exits:");

		foreach (string direction in new[] { NORTH, SOUTH, EAST, WEST })
		{
			Room? neighbor = player.CurrentRoom.GetNeighbor(direction);

			if (neighbor is null)
			{
				continue;
			}

			Door? door = player.CurrentRoom.GetDoor(direction);
			Goblin? guard = player.CurrentRoom.FindGuard(direction);

			string state = "open";

			if (door is not null && !door.IsOpen)
			{
				state = door.IsLocked ? "locked" : "closed";
			}
			else if (guard is not null)
			{
				state = "guarded";
			}

			Console.WriteLine($"  {direction}: {neighbor.Name} ({state})");
		}

		Console.WriteLine("===============================================================");
	}

	public string DescribeInterruptedAttempt()
	{
		return "You try to find your bearings in the darkness. Something finds you first.";
	}
}
