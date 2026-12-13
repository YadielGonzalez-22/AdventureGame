using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class MapCommandTests
{
	[Fact]
	public void Map_DisplaysDungeonAndCurrentLocation()
	{
		string output = Play(
				"MAP",
				"GO EAST",
				"MAP",
				"QUIT");

		Assert.Contains("DUNGEON MAP", output);
		Assert.Contains("[Entrance]", output);
		Assert.Contains("[Gallery]", output);
		Assert.Contains("[Archive]", output);
		Assert.Contains("[Side Chamber]", output);
		Assert.Contains("[Storage]", output);
		Assert.Contains("[Workshop]", output);
		Assert.Contains("[Inner Hall]", output);

		Assert.Contains("Current location: Entrance", output);
		Assert.Contains("Current location: Gallery", output);
		Assert.Contains("EAST: Storage (locked)", output);
	}

	[Fact]
	public void Map_ShowsPassageAfterLeverActivation()
	{
		string output = Play(
				"GO EAST",
				"TAKE LAMP",
				"USE LAMP",
				"GO NORTH",
				"TAKE IRON KEY",
				"GO SOUTH",
				"OPEN IRON DOOR",
				"GO EAST",
				"MAP",
				"INTERACT LEVER",
				"MAP",
				"TAKE WEAPON",
				"GO NORTH",
				"MAP",
				"USE WEAPON ON GOBLIN",
				"MAP",
				"QUIT");

		int storage = output.IndexOf(
				"Current location: Storage",
				StringComparison.Ordinal);

		int activation = output.IndexOf(
				"You pull the Lever.",
				StringComparison.Ordinal);

		Assert.True(storage >= 0);
		Assert.True(activation > storage);

		Assert.DoesNotContain(
				"NORTH: Workshop (open)",
				output.Substring(storage, activation - storage));

		Assert.Contains(
				"NORTH: Workshop (open)",
				output.Substring(activation));

		Assert.Contains("Current location: Workshop", output);
		Assert.Contains("EAST: Inner Hall (guarded)", output);
		Assert.Contains("EAST: Inner Hall (open)", output);
		Assert.DoesNotContain("A Grue devours you.", output);
	}

	[Fact]
	public void Map_InUnlitDarknessIsInterrupted()
	{
		string output = Play(
				"GO EAST",
				"GO NORTH",
				"MAP",
				"QUIT");

		Assert.Contains("A Grue devours you.", output);
		Assert.DoesNotContain("DUNGEON MAP", output);
		Assert.DoesNotContain("You leave the dungeon.", output);
	}

	[Fact]
	public void Map_MalformedCommandIsRejectedSafely()
	{
		string output = Play(
				"GO EAST",
				"GO NORTH",
				"MAP EXTRA",
				"GO SOUTH",
				"MAP",
				"QUIT");

		Assert.Contains("MAP takes no arguments.", output);
		Assert.Contains("You move SOUTH to Gallery.", output);
		Assert.Contains("Current location: Gallery", output);
		Assert.DoesNotContain("A Grue devours you.", output);
		Assert.Contains("You leave the dungeon.", output);
	}

	private static string Play(params string[] commands)
	{
		TextReader originalInput = Console.In;
		TextWriter originalOutput = Console.Out;

		using StringReader input = new StringReader(
				string.Join(Environment.NewLine, commands));

		using StringWriter output = new StringWriter();

		try
		{
			Console.SetIn(input);
			Console.SetOut(output);

			Program.Main();

			return output.ToString();
		}
		finally
		{
			Console.SetIn(originalInput);
			Console.SetOut(originalOutput);
		}
	}
}
