using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator;

[Token(Token = "0x20008A3")]
public static class StripBasedPopulator
{
	[Token(Token = "0x6003460")]
	[Address(RVA = "0xCCB4A8", Offset = "0xCCB4A8", VA = "0xCCB4A8")]
	public static CellPopulationOutcome CreateCellPopulationOutcome(StripList stripList, CellPopulation windowDefinition, IRandomNumbers randomNumberGenerator)
	{
		return null;
	}

	[Token(Token = "0x6003461")]
	[Address(RVA = "0xCCBF50", Offset = "0xCCBF50", VA = "0xCCBF50")]
	public static CellPopulationOutcome CreateCellPopulationOutcome(StripList stripList, CellPopulation windowDefinition, ICollection<int> stopNumbers)
	{
		return null;
	}

	[Token(Token = "0x6003462")]
	[Address(RVA = "0xCCC344", Offset = "0xCCC344", VA = "0xCCC344")]
	public static CellPopulationOutcome UpdateCellPopulationOutcome(CellPopulationOutcome basedSymbolWindow, StripList stripList, CellPopulation windowDefinition, IRandomNumbers randomNumberGenerator, ICollection<int> outcomeIndexsToUpdate)
	{
		return null;
	}

	[Token(Token = "0x6003463")]
	[Address(RVA = "0xCCC824", Offset = "0xCCC824", VA = "0xCCC824")]
	public static CellPopulationOutcome UpdateCellPopulationOutcome(CellPopulationOutcome basedSymbolWindow, StripList stripList, CellPopulation windowDefinition, List<int> shiftPositions)
	{
		return null;
	}

	[Token(Token = "0x6003464")]
	[Address(RVA = "0xCCCBB0", Offset = "0xCCCBB0", VA = "0xCCCBB0")]
	private static PopulationEntry UpdatePopulationEntry(PopulationEntry basedPopulationEntry, Strip strip, CellPopulationPopulationEntry populationEntryDefinition, int shiftPosition)
	{
		return null;
	}

	[Token(Token = "0x6003465")]
	[Address(RVA = "0xCCC658", Offset = "0xCCC658", VA = "0xCCC658")]
	private static PopulationEntry CreatePopulationEntry(StripList stripList, CellPopulationPopulationEntry reelDefinition, IRandomNumbers randomNumberGenerator)
	{
		return null;
	}

	[Token(Token = "0x6003466")]
	[Address(RVA = "0xCCCD1C", Offset = "0xCCCD1C", VA = "0xCCCD1C")]
	private static PopulationEntry CreatePopulationEntry(Strip strip, CellPopulationPopulationEntry populationEntry, int physicalStop)
	{
		return null;
	}

	[Token(Token = "0x6003467")]
	[Address(RVA = "0xCCC258", Offset = "0xCCC258", VA = "0xCCC258")]
	private static PopulationEntry CreatePopulationEntryByVirtualStop(Strip strip, CellPopulationPopulationEntry populationEntry, int virtualStop)
	{
		return null;
	}

	[Token(Token = "0x6003468")]
	[Address(RVA = "0xCCBC78", Offset = "0xCCBC78", VA = "0xCCBC78")]
	private static Strip MatchStrip(StripList stripList, CellPopulationPopulationEntry population)
	{
		return null;
	}
}
