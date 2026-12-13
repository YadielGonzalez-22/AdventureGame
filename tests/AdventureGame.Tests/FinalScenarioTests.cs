using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class FinalScenarioTests
{
	[Fact]
	public void WoodenDoor_OpensWithoutKeyAndAllowsMovement()
	{
		string output = Play(
				"GO EAST",
				"TAKE LAMP",
				"USE LAMP",
				"GO NORTH",
				"GO WEST",
				"OPEN WOODEN DOOR",
				"GO WEST",
				"LOOK",
				"QUIT");

		Assert.Contains("WEST door: Wooden Door (closed)", output);
		Assert.Contains("The Wooden Door is closed. You cannot pass.", output);
		Assert.Contains("You open the Wooden Door.", output);
		Assert.Contains("You move WEST to Side Chamber.", output);
		Assert.Contains("Spare Lamp", output);
		Assert.DoesNotContain("A Grue devours you.", output);
	}

	[Fact]
	public void Darkness_AlternativeOpenExitIsNotSafeRetreat()
	{
		string output = Play(
				"GO EAST",
				"TAKE LAMP",
				"USE LAMP",
				"GO NORTH",
				"OPEN WOODEN DOOR",
				"USE LAMP",
				"GO WEST",
				"QUIT");

		Assert.Contains("You open the Wooden Door.", output);
		Assert.Contains("The room falls dark.", output);
		Assert.Contains("A Grue devours you.", output);
		Assert.DoesNotContain("You move WEST to Side Chamber.", output);
		Assert.DoesNotContain("You leave the dungeon.", output);
	}

	[Theory]
	[InlineData("TAKE LAMP", "You take the Lamp.")]
	[InlineData("USE LAMP", "You are not carrying LAMP.")]
	public void Darkness_DroppedInactiveLampCannotBeRecoveredOrUsed(
			string attempt, string forbiddenMessage)
	{
		string output = Play(
				"GO EAST",
				"TAKE LAMP",
				"USE LAMP",
				"GO NORTH",
				"OPEN WOODEN DOOR",
				"GO WEST",
				"TAKE SPARE LAMP",
				"USE SPARE LAMP",
				"GO EAST",
				"USE LAMP",
				"DROP LAMP",
				"USE SPARE LAMP",
				attempt,
				"QUIT");

		Assert.Contains("You drop the Lamp.", output);

		int darkness = output.IndexOf(
				"The room falls dark.",
				StringComparison.Ordinal);

		Assert.True(darkness >= 0);

		string afterDarkness = output.Substring(darkness);

		Assert.Contains("A Grue devours you.", afterDarkness);
		Assert.DoesNotContain(forbiddenMessage, afterDarkness);
		Assert.DoesNotContain("You leave the dungeon.", afterDarkness);
	}

	[Fact]
	public void Darkness_InterruptedDropDoesNotReportSuccessfulTransfer()
	{
		string output = Play(
				"GO EAST",
				"TAKE OLD COIN",
				"GO NORTH",
				"DROP OLD COIN",
				"QUIT");

		Assert.Contains("You fumble with your belongings.", output);
		Assert.Contains("A Grue devours you.", output);
		Assert.DoesNotContain("You drop the Old Coin.", output);
		Assert.DoesNotContain("You leave the dungeon.", output);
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
