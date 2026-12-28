using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

namespace IGT.Gemini.LogicFramework;

[Token(Token = "0x20008B1")]
public static class SlotEvaluationHelpers
{
	[Token(Token = "0x60034C3")]
	[Address(RVA = "0x8F9F1C", Offset = "0x8F9F1C", VA = "0x8F9F1C")]
	public static List<int> GetVirtualStopsFromPhysicalStops(StripList stripList, List<int> physicalStops)
	{
		return null;
	}

	[Token(Token = "0x60034C4")]
	[Address(RVA = "0x8FA138", Offset = "0x8FA138", VA = "0x8FA138")]
	public static List<int> GetReelStops(SlotPaytableSection slotPaytableSection, IRandomNumbers rng)
	{
		return null;
	}

	[Token(Token = "0x60034C5")]
	[Address(RVA = "0x8FA068", Offset = "0x8FA068", VA = "0x8FA068")]
	public static int ConvertPhysicalStopToVirtualStop(Strip reelStrip, int physicalStop)
	{
		return default;
	}

	[Token(Token = "0x60034C6")]
	[Address(RVA = "0x8FA608", Offset = "0x8FA608", VA = "0x8FA608")]
	public static Strip MatchStrip(StripList stripList, CellPopulationPopulationEntry population)
	{
		return null;
	}
}
