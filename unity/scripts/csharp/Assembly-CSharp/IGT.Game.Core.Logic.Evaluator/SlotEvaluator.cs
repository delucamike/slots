using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator;

[Token(Token = "0x20008A2")]
public static class SlotEvaluator
{
	[Token(Token = "0x600345B")]
	[Address(RVA = "0xCCB398", Offset = "0xCCB398", VA = "0xCCB398")]
	public static EvaluationResult EvaluatePaytableSection(SlotPaytableSection paytableSection, IRandomNumbers randomNumbers, BetDefinitionList betDefinitions, ProgressiveLevels progressiveLevels, long denomination)
	{
		return null;
	}

	[Token(Token = "0x600345C")]
	[Address(RVA = "0xCCB760", Offset = "0xCCB760", VA = "0xCCB760")]
	public static EvaluationResult EvaluatePaytableSection(SlotPaytableSection paytableSection, CellPopulationOutcome populatedWindow, BetDefinitionList betDefinitions, ProgressiveLevels progressiveLevels, long denomination)
	{
		return null;
	}

	[Token(Token = "0x600345D")]
	[Address(RVA = "0xCCB9EC", Offset = "0xCCB9EC", VA = "0xCCB9EC")]
	public static WinOutcome EvaluateLineWins(SlotPaytableSection paytableSection, CellPopulationOutcome populatedWindow, BetDefinitionList betDefinitions)
	{
		return null;
	}

	[Token(Token = "0x600345E")]
	[Address(RVA = "0xCCBABC", Offset = "0xCCBABC", VA = "0xCCBABC")]
	public static WinOutcome EvaluateScatterWins(SlotPaytableSection paytableSection, CellPopulationOutcome populatedWindow, BetDefinitionList betDefinitions)
	{
		return null;
	}

	[Token(Token = "0x600345F")]
	[Address(RVA = "0xCCBB8C", Offset = "0xCCBB8C", VA = "0xCCBB8C")]
	public static WinOutcome EvaluateMultiwayWins(SlotPaytableSection paytableSection, CellPopulationOutcome populatedWindow, BetDefinitionList betDefinitions)
	{
		return null;
	}
}
