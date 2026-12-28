using System;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator;

[Token(Token = "0x2000861")]
public static class MultiwayPrizeEvaluator
{
	[Token(Token = "0x4002AC3")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F99C", Offset = "0x84F99C")]
	private static Func<Way, IEnumerable<OutcomeCell>> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x60031DE")]
	[Address(RVA = "0xCB3A78", Offset = "0xCB3A78", VA = "0xCB3A78")]
	public static WinOutcome EvaluatePatterns(SlotPrizeScale prizeScale, IList<CellPopulationOutcome> patterns, string patternListName)
	{
		return null;
	}

	[Token(Token = "0x60031DF")]
	[Address(RVA = "0xCB417C", Offset = "0xCB417C", VA = "0xCB417C")]
	public static void EvaluatePrize(SlotPrize prize, WinOutcome wins, CellPopulationOutcome pattern, RequiredWinOutcomeItemData winInformation)
	{
	}

	[Token(Token = "0x60031E0")]
	[Address(RVA = "0xCB43F0", Offset = "0xCB43F0", VA = "0xCB43F0")]
	public static void EvaluateSymbols(WinOutcome winOutcome, SlotPrize prize, CellPopulationOutcome pattern, RequiredWinOutcomeItemData winInformation)
	{
	}

	[Token(Token = "0x60031E1")]
	[Address(RVA = "0xCB4710", Offset = "0xCB4710", VA = "0xCB4710")]
	public static void EvaluateAdjacentSymbols(SlotPrize prize, IList<PopulationEntry> pattern, WinOutcome winOutcome, RequiredWinOutcomeItemData winInformation)
	{
	}

	[Token(Token = "0x60031E2")]
	[Address(RVA = "0xCB4D08", Offset = "0xCB4D08", VA = "0xCB4D08")]
	public static void AddWinOutcomeItems(SlotPrize prize, WinOutcome winOutcome, RequiredWinOutcomeItemData winInformation, int matchedPopulations, IList<Way> ways)
	{
	}

	[Token(Token = "0x60031E3")]
	[Address(RVA = "0xCB58A8", Offset = "0xCB58A8", VA = "0xCB58A8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F9AC", Offset = "0x84F9AC")]
	private static IEnumerable<OutcomeCell> _003CAddWinOutcomeItems_003Em__0(Way way)
	{
		return null;
	}
}
