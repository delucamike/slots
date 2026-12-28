using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator;

[Token(Token = "0x2000863")]
public static class PrizeEvaluator
{
	[Token(Token = "0x2000864")]
	private static class PrizeEvaluatorCore
	{
		[Token(Token = "0x4002AD1")]
		[FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FBBC", Offset = "0x84FBBC")]
		private static Func<PrizePay, int> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x4002AD2")]
		[FieldOffset(Offset = "0x8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FBCC", Offset = "0x84FBCC")]
		private static Func<PrizeSymbol, bool> _003C_003Ef__am_0024cache1;

		[Token(Token = "0x4002AD3")]
		[FieldOffset(Offset = "0x10")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FBDC", Offset = "0x84FBDC")]
		private static Func<KeyValuePair<string, int>, bool> _003C_003Ef__am_0024cache2;

		[Token(Token = "0x60031FF")]
		[Address(RVA = "0xCB6BEC", Offset = "0xCB6BEC", VA = "0xCB6BEC")]
		public static void EvaluatePrize(SlotPrize prize, IList<OutcomeCell> patternCells, List<string> symbols, WinOutcome winOutcome, RequiredWinOutcomeItemData winInformation)
		{
		}

		[Token(Token = "0x6003200")]
		[Address(RVA = "0xCB71B4", Offset = "0xCB71B4", VA = "0xCB71B4")]
		public static void EvaluateSymbols(SlotPrize prize, IList<OutcomeCell> patternCells, List<string> symbols, bool ordered, WinOutcome winOutcome, RequiredWinOutcomeItemData winInformation)
		{
		}

		[Token(Token = "0x6003201")]
		[Address(RVA = "0xCB7648", Offset = "0xCB7648", VA = "0xCB7648")]
		public static void EvaluateAdjacentSymbols(SlotPrize prize, IList<OutcomeCell> patternCells, IList<string> symbols, bool forward, bool ordered, WinOutcome winOutcome, RequiredWinOutcomeItemData winInformation)
		{
		}

		[Token(Token = "0x6003202")]
		[Address(RVA = "0xCB795C", Offset = "0xCB795C", VA = "0xCB795C")]
		public static void EvaluateNonAdjacentSymbols(SlotPrize prize, IList<OutcomeCell> patternCells, IList<string> symbols, bool ordered, WinOutcome winOutcome, RequiredWinOutcomeItemData winInformation)
		{
		}

		[Token(Token = "0x6003203")]
		[Address(RVA = "0xCB7B84", Offset = "0xCB7B84", VA = "0xCB7B84")]
		public static void EvaluateGroupSymbols(SlotPrize prize, IList<OutcomeCell> patternCells, List<string> symbols, bool ordered, WinOutcome winOutcome, RequiredWinOutcomeItemData winInformation)
		{
		}

		[Token(Token = "0x6003204")]
		[Address(RVA = "0xCB8608", Offset = "0xCB8608", VA = "0xCB8608")]
		public static void EvaluateOrderedSymbols(SlotPrize prize, IList<OutcomeCell> patternCells, IList<string> symbols, int startIndex, bool forward, bool adjacent, WinOutcome winOutcome, RequiredWinOutcomeItemData winInformation)
		{
		}

		[Token(Token = "0x6003205")]
		[Address(RVA = "0xCB804C", Offset = "0xCB804C", VA = "0xCB804C")]
		public static void EvaluateUnorderedSymbols(SlotPrize prize, IList<OutcomeCell> patternCells, IList<string> symbols, int startIndex, bool forward, bool adjacent, WinOutcome winOutcome, RequiredWinOutcomeItemData winInformation)
		{
		}

		[Token(Token = "0x6003206")]
		[Address(RVA = "0xCB8B3C", Offset = "0xCB8B3C", VA = "0xCB8B3C")]
		public static void AddWinOutcomeItems(IList<OutcomeCell> patternCells, SlotPrize prize, IList<int> matchedIndexes, RequiredWinOutcomeItemData winInformation, WinOutcome winOutcome, IDictionary<string, int> symbolCounts)
		{
		}

		[Token(Token = "0x6003207")]
		[Address(RVA = "0xCB9208", Offset = "0xCB9208", VA = "0xCB9208")]
		public static bool SymbolCountsMet(SlotPrize prize, IDictionary<string, int> symbolCounts)
		{
			return default;
		}

		[Token(Token = "0x6003208")]
		[Address(RVA = "0xCB96BC", Offset = "0xCB96BC", VA = "0xCB96BC")]
		private static bool CheckGroupedSymbolCounts(SlotPrize prize, IDictionary<string, int> symbolCounts)
		{
			return default;
		}

		[Token(Token = "0x6003209")]
		[Address(RVA = "0xCB9928", Offset = "0xCB9928", VA = "0xCB9928")]
		private static bool MatchSymbolsToGroups(IList<PrizeSymbol> prizeSymbols, IDictionary<string, int> symbolCounts, IDictionary<uint, uint> requiredCountPerGroup, uint totalRequiredCount)
		{
			return default;
		}

		[Token(Token = "0x600320A")]
		[Address(RVA = "0xCBA0C8", Offset = "0xCBA0C8", VA = "0xCBA0C8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FBEC", Offset = "0x84FBEC")]
		private static int _003CEvaluateGroupSymbols_003Em__0(PrizePay prizePay)
		{
			return default;
		}

		[Token(Token = "0x600320B")]
		[Address(RVA = "0xCBA0F0", Offset = "0xCBA0F0", VA = "0xCBA0F0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FBFC", Offset = "0x84FBFC")]
		private static bool _003CSymbolCountsMet_003Em__1(PrizeSymbol symbol)
		{
			return default;
		}

		[Token(Token = "0x600320C")]
		[Address(RVA = "0xCBA148", Offset = "0xCBA148", VA = "0xCBA148")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FC0C", Offset = "0x84FC0C")]
		private static bool _003CMatchSymbolsToGroups_003Em__2(KeyValuePair<string, int> kvp)
		{
			return default;
		}
	}

	[Token(Token = "0x2000E68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FC9C", Offset = "0x84FC9C")]
	private sealed class _003CCreateReverseIndexedEnumerator_003Ec__Iterator0<T> : IEnumerable, IEnumerable<KeyValuePair<int, T>>, IEnumerator, IDisposable, IEnumerator<KeyValuePair<int, T>>
	{
		[Token(Token = "0x40047B7")]
		[FieldOffset(Offset = "0x0")]
		internal IList<T> list;

		[Token(Token = "0x40047B8")]
		[FieldOffset(Offset = "0x0")]
		internal int _003Ccount_003E__0;

		[Token(Token = "0x40047B9")]
		[FieldOffset(Offset = "0x0")]
		internal int _003Cindex_003E__1;

		[Token(Token = "0x40047BA")]
		[FieldOffset(Offset = "0x0")]
		internal KeyValuePair<int, T> _0024current;

		[Token(Token = "0x40047BB")]
		[FieldOffset(Offset = "0x0")]
		internal bool _0024disposing;

		[Token(Token = "0x40047BC")]
		[FieldOffset(Offset = "0x0")]
		internal int _0024PC;

		[Token(Token = "0x17000DF3")]
		private KeyValuePair<int, T> System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003Cint_002CT_003E_003E_002ECurrent
		{
			[Token(Token = "0x6005B8C")]
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000DF4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005B8D")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005B8A")]
		[DebuggerHidden]
		public _003CCreateReverseIndexedEnumerator_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005B8B")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005B8E")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005B8F")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005B90")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x6005B91")]
		[DebuggerHidden]
		private IEnumerator<KeyValuePair<int, T>> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003Cint_002CT_003E_003E_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x2000E69")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FD1C", Offset = "0x84FD1C")]
	private sealed class _003CCreateForwardIndexedEnumerator_003Ec__Iterator1<T> : IEnumerable, IEnumerable<KeyValuePair<int, T>>, IEnumerator, IDisposable, IEnumerator<KeyValuePair<int, T>>
	{
		[Token(Token = "0x40047BD")]
		[FieldOffset(Offset = "0x0")]
		internal IList<T> list;

		[Token(Token = "0x40047BE")]
		[FieldOffset(Offset = "0x0")]
		internal int _003Ccount_003E__0;

		[Token(Token = "0x40047BF")]
		[FieldOffset(Offset = "0x0")]
		internal int _003Cindex_003E__1;

		[Token(Token = "0x40047C0")]
		[FieldOffset(Offset = "0x0")]
		internal KeyValuePair<int, T> _0024current;

		[Token(Token = "0x40047C1")]
		[FieldOffset(Offset = "0x0")]
		internal bool _0024disposing;

		[Token(Token = "0x40047C2")]
		[FieldOffset(Offset = "0x0")]
		internal int _0024PC;

		[Token(Token = "0x17000DF5")]
		private KeyValuePair<int, T> System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003Cint_002CT_003E_003E_002ECurrent
		{
			[Token(Token = "0x6005B94")]
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000DF6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005B95")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005B92")]
		[DebuggerHidden]
		public _003CCreateForwardIndexedEnumerator_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005B93")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005B96")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005B97")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005B98")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x6005B99")]
		[DebuggerHidden]
		private IEnumerator<KeyValuePair<int, T>> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003Cint_002CT_003E_003E_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x4002AC5")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FA1C", Offset = "0x84FA1C")]
	private static Func<SlotPrize, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002AC6")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FA2C", Offset = "0x84FA2C")]
	private static Func<PopulationEntry, bool> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x4002AC7")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FA3C", Offset = "0x84FA3C")]
	private static Func<OutcomeCell, string> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x4002AC8")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FA4C", Offset = "0x84FA4C")]
	private static Func<OutcomeCell, string> _003C_003Ef__am_0024cache3;

	[Token(Token = "0x4002AC9")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FA5C", Offset = "0x84FA5C")]
	private static Func<OutcomeCell, string> _003C_003Ef__am_0024cache4;

	[Token(Token = "0x4002ACA")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FA6C", Offset = "0x84FA6C")]
	private static Func<OutcomeCell, string> _003C_003Ef__am_0024cache5;

	[Token(Token = "0x4002ACB")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FA7C", Offset = "0x84FA7C")]
	private static Func<OutcomeCell, string> _003C_003Ef__am_0024cache6;

	[Token(Token = "0x4002ACC")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FA8C", Offset = "0x84FA8C")]
	private static Func<OutcomeCell, string> _003C_003Ef__am_0024cache7;

	[Token(Token = "0x4002ACD")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FA9C", Offset = "0x84FA9C")]
	private static Func<KeyValuePair<int, OutcomeCell>, OutcomeCell> _003C_003Ef__am_0024cache8;

	[Token(Token = "0x4002ACE")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FAAC", Offset = "0x84FAAC")]
	private static Func<OutcomeCell, string> _003C_003Ef__am_0024cache9;

	[Token(Token = "0x4002ACF")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FABC", Offset = "0x84FABC")]
	private static Func<KeyValuePair<int, OutcomeCell>, OutcomeCell> _003C_003Ef__am_0024cacheA;

	[Token(Token = "0x4002AD0")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FACC", Offset = "0x84FACC")]
	private static Func<OutcomeCell, string> _003C_003Ef__am_0024cacheB;

	[Token(Token = "0x60031E6")]
	[Address(RVA = "0xCB64B0", Offset = "0xCB64B0", VA = "0xCB64B0")]
	public static WinOutcome EvaluatePatterns(SlotPrizeScale prizeScale, CellPopulationOutcome patterns)
	{
		return null;
	}

	[Token(Token = "0x60031E7")]
	[Address(RVA = "0xCB6DC8", Offset = "0xCB6DC8", VA = "0xCB6DC8")]
	public static void EvaluatePrize(SlotPrize prize, WinOutcome wins, PopulationEntry pattern, RequiredWinOutcomeItemData winInformation)
	{
	}

	[Token(Token = "0x60031E8")]
	[Address(RVA = "0xCB6FBC", Offset = "0xCB6FBC", VA = "0xCB6FBC")]
	public static void EvaluateSymbols(WinOutcome winOutcome, SlotPrize prize, PopulationEntry pattern, RequiredWinOutcomeItemData winInformation, bool ordered)
	{
	}

	[Token(Token = "0x60031E9")]
	[Address(RVA = "0xCB7468", Offset = "0xCB7468", VA = "0xCB7468")]
	public static void EvaluateAdjacentSymbols(WinOutcome winOutcome, SlotPrize prize, IList<OutcomeCell> patternCells, RequiredWinOutcomeItemData winInformation, bool reverse, bool ordered)
	{
	}

	[Token(Token = "0x60031EA")]
	[Address(RVA = "0xCB778C", Offset = "0xCB778C", VA = "0xCB778C")]
	public static void EvaluateNonAdjacentSymbols(WinOutcome winOutcome, SlotPrize prize, IList<OutcomeCell> patternCells, RequiredWinOutcomeItemData winInformation, bool ordered)
	{
	}

	[Token(Token = "0x60031EB")]
	[Address(RVA = "0xCB79B4", Offset = "0xCB79B4", VA = "0xCB79B4")]
	public static void EvaluateGroupSymbols(WinOutcome winOutcome, SlotPrize prize, List<OutcomeCell> patternCells, RequiredWinOutcomeItemData winInformation, bool ordered)
	{
	}

	[Token(Token = "0x60031EC")]
	[Address(RVA = "0xCB7DDC", Offset = "0xCB7DDC", VA = "0xCB7DDC")]
	public static void EvaluateUnorderedSymbols(SlotPrize prize, IEnumerable<KeyValuePair<int, OutcomeCell>> patternCells, bool adjacent, WinOutcome winOutcome, RequiredWinOutcomeItemData winInformation, IList<OutcomeCell> originalPattern)
	{
	}

	[Token(Token = "0x60031ED")]
	[Address(RVA = "0xCB839C", Offset = "0xCB839C", VA = "0xCB839C")]
	public static void EvaluateOrderedSymbols(SlotPrize prize, IEnumerable<KeyValuePair<int, OutcomeCell>> patternCells, WinOutcome winOutcome, RequiredWinOutcomeItemData winInformation, IList<OutcomeCell> originalPattern, bool adjacent)
	{
	}

	[Token(Token = "0x60031EE")]
	[Address(RVA = "0xCB89C8", Offset = "0xCB89C8", VA = "0xCB89C8")]
	public static void AddWinOutcomeItems(IList<OutcomeCell> patternCells, SlotPrize prize, IList<int> matchedIndexes, RequiredWinOutcomeItemData winInformation, WinOutcome winOutcome, Dictionary<string, int> symbolCounts)
	{
	}

	[Token(Token = "0x60031EF")]
	[Address(RVA = "0xCB5948", Offset = "0xCB5948", VA = "0xCB5948")]
	public static bool CheckSymbolCounts(SlotPrize prize, IDictionary<string, int> symbolCounts)
	{
		return default;
	}

	[Token(Token = "0x60031F0")]
	public static IEnumerable<KeyValuePair<int, T>> CreateIndexedEnumerator<T>(IList<T> list, bool reverse)
	{
		return null;
	}

	[Token(Token = "0x60031F1")]
	[DebuggerHidden]
	public static IEnumerable<KeyValuePair<int, T>> CreateReverseIndexedEnumerator<T>(IList<T> list)
	{
		return null;
	}

	[Token(Token = "0x60031F2")]
	[DebuggerHidden]
	public static IEnumerable<KeyValuePair<int, T>> CreateForwardIndexedEnumerator<T>(IList<T> list)
	{
		return null;
	}

	[Token(Token = "0x60031F3")]
	[Address(RVA = "0xCB9394", Offset = "0xCB9394", VA = "0xCB9394")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FAFC", Offset = "0x84FAFC")]
	private static bool _003CEvaluatePatterns_003Em__0(SlotPrize prize)
	{
		return default;
	}

	[Token(Token = "0x60031F4")]
	[Address(RVA = "0xCB93A0", Offset = "0xCB93A0", VA = "0xCB93A0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FB0C", Offset = "0x84FB0C")]
	private static bool _003CEvaluatePatterns_003Em__1(PopulationEntry pattern)
	{
		return default;
	}

	[Token(Token = "0x60031F5")]
	[Address(RVA = "0xCB93BC", Offset = "0xCB93BC", VA = "0xCB93BC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FB1C", Offset = "0x84FB1C")]
	private static string _003CEvaluatePatterns_003Em__2(OutcomeCell t)
	{
		return null;
	}

	[Token(Token = "0x60031F6")]
	[Address(RVA = "0xCB93E4", Offset = "0xCB93E4", VA = "0xCB93E4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FB2C", Offset = "0x84FB2C")]
	private static string _003CEvaluatePrize_003Em__3(OutcomeCell t)
	{
		return null;
	}

	[Token(Token = "0x60031F7")]
	[Address(RVA = "0xCB940C", Offset = "0xCB940C", VA = "0xCB940C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FB3C", Offset = "0x84FB3C")]
	private static string _003CEvaluateSymbols_003Em__4(OutcomeCell t)
	{
		return null;
	}

	[Token(Token = "0x60031F8")]
	[Address(RVA = "0xCB9434", Offset = "0xCB9434", VA = "0xCB9434")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FB4C", Offset = "0x84FB4C")]
	private static string _003CEvaluateAdjacentSymbols_003Em__5(OutcomeCell t)
	{
		return null;
	}

	[Token(Token = "0x60031F9")]
	[Address(RVA = "0xCB945C", Offset = "0xCB945C", VA = "0xCB945C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FB5C", Offset = "0x84FB5C")]
	private static string _003CEvaluateNonAdjacentSymbols_003Em__6(OutcomeCell t)
	{
		return null;
	}

	[Token(Token = "0x60031FA")]
	[Address(RVA = "0xCB9484", Offset = "0xCB9484", VA = "0xCB9484")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FB6C", Offset = "0x84FB6C")]
	private static string _003CEvaluateGroupSymbols_003Em__7(OutcomeCell t)
	{
		return null;
	}

	[Token(Token = "0x60031FB")]
	[Address(RVA = "0xCB94AC", Offset = "0xCB94AC", VA = "0xCB94AC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FB7C", Offset = "0x84FB7C")]
	private static OutcomeCell _003CEvaluateUnorderedSymbols_003Em__8(KeyValuePair<int, OutcomeCell> t)
	{
		return null;
	}

	[Token(Token = "0x60031FC")]
	[Address(RVA = "0xCB9504", Offset = "0xCB9504", VA = "0xCB9504")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FB8C", Offset = "0x84FB8C")]
	private static string _003CEvaluateUnorderedSymbols_003Em__9(OutcomeCell t)
	{
		return null;
	}

	[Token(Token = "0x60031FD")]
	[Address(RVA = "0xCB952C", Offset = "0xCB952C", VA = "0xCB952C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FB9C", Offset = "0x84FB9C")]
	private static OutcomeCell _003CEvaluateOrderedSymbols_003Em__A(KeyValuePair<int, OutcomeCell> t)
	{
		return null;
	}

	[Token(Token = "0x60031FE")]
	[Address(RVA = "0xCB9584", Offset = "0xCB9584", VA = "0xCB9584")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FBAC", Offset = "0x84FBAC")]
	private static string _003CEvaluateOrderedSymbols_003Em__B(OutcomeCell t)
	{
		return null;
	}
}
