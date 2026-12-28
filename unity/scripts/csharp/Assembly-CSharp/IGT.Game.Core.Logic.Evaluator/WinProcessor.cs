using System;
using System.Collections.Generic;
using System.Linq;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator;

[Token(Token = "0x20008A7")]
public static class WinProcessor
{
	[Token(Token = "0x4002BED")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855244", Offset = "0x855244")]
	private static Func<IGrouping<_003C_003E__AnonType0<uint, uint, uint>, OutcomeCell>, OutcomeCell> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x4002BEE")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855254", Offset = "0x855254")]
	private static Func<WinOutcomeItem, WinOutcomeItem> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002BEF")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855264", Offset = "0x855264")]
	private static Func<Way, IEnumerable<OutcomeCell>> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x4002BF0")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855274", Offset = "0x855274")]
	private static Func<OutcomeCell, _003C_003E__AnonType0<uint, uint, uint>> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x600347D")]
	[Address(RVA = "0x8F5BA4", Offset = "0x8F5BA4", VA = "0x8F5BA4")]
	public static void ExecuteBestStaticMode(WinOutcome winOutcome, ProgressiveLevels progressiveLevels)
	{
	}

	[Token(Token = "0x600347E")]
	[Address(RVA = "0x8F6648", Offset = "0x8F6648", VA = "0x8F6648")]
	public static void ExecuteBestWinPerPrize(WinOutcome winOutcome, ProgressiveLevels progressiveLevels)
	{
	}

	[Token(Token = "0x600347F")]
	[Address(RVA = "0x8F6B94", Offset = "0x8F6B94", VA = "0x8F6B94")]
	public static void ExecuteBestPayPerWay(WinOutcome winOutcome, int rows, int cols, ProgressiveLevels progressiveLevels)
	{
	}

	[Token(Token = "0x6003480")]
	[Address(RVA = "0x8F6B9C", Offset = "0x8F6B9C", VA = "0x8F6B9C")]
	public static void ExecuteBestPayPerWay(WinOutcome winOutcome, int rows, int cols, ProgressiveLevels progressiveLevels, IDictionary<string, List<Way>> removedWays)
	{
	}

	[Token(Token = "0x6003481")]
	[Address(RVA = "0x8F6244", Offset = "0x8F6244", VA = "0x8F6244")]
	public static Dictionary<string, WinOutcomeItem> FindBestPrizePerPattern(IDictionary<string, WinOutcomeItem> bestPays, ProgressiveLevels progressiveLevels)
	{
		return null;
	}

	[Token(Token = "0x6003482")]
	[Address(RVA = "0x8F5F50", Offset = "0x8F5F50", VA = "0x8F5F50")]
	public static Dictionary<string, WinOutcomeItem> FindBestWinPerPrizePerPattern(WinOutcome winOutcome, ProgressiveLevels progressiveLevels)
	{
		return null;
	}

	[Token(Token = "0x6003483")]
	[Address(RVA = "0x8F688C", Offset = "0x8F688C", VA = "0x8F688C")]
	public static Dictionary<string, WinOutcomeItem> FindBestWinPerPrize(WinOutcome winOutcome, ProgressiveLevels progressiveLevels)
	{
		return null;
	}

	[Token(Token = "0x6003484")]
	[Address(RVA = "0x8F7D60", Offset = "0x8F7D60", VA = "0x8F7D60")]
	public static bool CompareWinOutcomeItems(WinOutcomeItem item1, WinOutcomeItem item2, ProgressiveLevels progressiveLevels)
	{
		return default;
	}

	[Token(Token = "0x6003485")]
	[Address(RVA = "0x8F7D78", Offset = "0x8F7D78", VA = "0x8F7D78")]
	public static bool CompareWinOutcomeItemAmounts(WinOutcomeItem item1, WinOutcomeItem item2)
	{
		return default;
	}

	[Token(Token = "0x6003486")]
	[Address(RVA = "0x8F7D90", Offset = "0x8F7D90", VA = "0x8F7D90")]
	public static bool CompareProgressiveLevels(WinOutcomeItem item1, WinOutcomeItem item2, ProgressiveLevels progressiveLevels)
	{
		return default;
	}

	[Token(Token = "0x6003487")]
	[Address(RVA = "0x8F7DA8", Offset = "0x8F7DA8", VA = "0x8F7DA8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855284", Offset = "0x855284")]
	private static WinOutcomeItem _003CExecuteBestPayPerWay_003Em__0(WinOutcomeItem win)
	{
		return null;
	}

	[Token(Token = "0x6003488")]
	[Address(RVA = "0x8F7DB0", Offset = "0x8F7DB0", VA = "0x8F7DB0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855294", Offset = "0x855294")]
	private static IEnumerable<OutcomeCell> _003CExecuteBestPayPerWay_003Em__1(Way way)
	{
		return null;
	}

	[Token(Token = "0x6003489")]
	[Address(RVA = "0x8F7DDC", Offset = "0x8F7DDC", VA = "0x8F7DDC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8552A4", Offset = "0x8552A4")]
	private static _003C_003E__AnonType0<uint, uint, uint> _003CExecuteBestPayPerWay_003Em__2(OutcomeCell x)
	{
		return null;
	}
}
