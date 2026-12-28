using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000317")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x831530", Offset = "0x831530")]
public class SymbolMultiplierAnimHandler : MonoBehaviour, ICellPopulationOutcomeHandler, IEvaluationResultHandler, IEnterSectionHandler, IExitSectionHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000318")]
	public class CellPositionAndMultiplier
	{
		[Token(Token = "0x4001225")]
		[FieldOffset(Offset = "0x10")]
		public uint Row;

		[Token(Token = "0x4001226")]
		[FieldOffset(Offset = "0x14")]
		public uint Column;

		[Token(Token = "0x4001227")]
		[FieldOffset(Offset = "0x18")]
		public int MultiplierValue;

		[Token(Token = "0x4001228")]
		[FieldOffset(Offset = "0x1C")]
		public uint StripIndex;

		[Token(Token = "0x6001329")]
		[Address(RVA = "0xA4B448", Offset = "0xA4B448", VA = "0xA4B448")]
		public CellPositionAndMultiplier()
		{
		}
	}

	[Token(Token = "0x2000C47")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83160C", Offset = "0x83160C")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D85")]
		[FieldOffset(Offset = "0x10")]
		internal EvaluationResult spinResult;

		[Token(Token = "0x4003D86")]
		[FieldOffset(Offset = "0x18")]
		internal SymbolMultiplierAnimHandler _0024this;

		[Token(Token = "0x4003D87")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003D88")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D89")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x4003D8A")]
		[FieldOffset(Offset = "0x0")]
		private static Func<WinOutcomeItem, bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000B57")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051AE")]
			[Address(RVA = "0xA4BF48", Offset = "0xA4BF48", VA = "0xA4BF48", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B58")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051AF")]
			[Address(RVA = "0xA4BF50", Offset = "0xA4BF50", VA = "0xA4BF50", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60051AC")]
		[Address(RVA = "0xA4B440", Offset = "0xA4B440", VA = "0xA4B440")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60051AD")]
		[Address(RVA = "0xA4BAA4", Offset = "0xA4BAA4", VA = "0xA4BAA4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051B0")]
		[Address(RVA = "0xA4BF58", Offset = "0xA4BF58", VA = "0xA4BF58", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051B1")]
		[Address(RVA = "0xA4BF5C", Offset = "0xA4BF5C", VA = "0xA4BF5C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60051B2")]
		[Address(RVA = "0xA4BFC0", Offset = "0xA4BFC0", VA = "0xA4BFC0")]
		private static bool _003C_003Em__0(WinOutcomeItem i)
		{
			return default;
		}
	}

	[Token(Token = "0x400121D")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _symbolID;

	[Token(Token = "0x400121E")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _payTablePickSectionName;

	[Token(Token = "0x400121F")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _payTablePickSectionMultiplierValue;

	[Token(Token = "0x4001220")]
	[FieldOffset(Offset = "0x30")]
	[ReadOnly]
	[SerializeField]
	private string _validPickName;

	[Token(Token = "0x4001221")]
	[FieldOffset(Offset = "0x38")]
	private SpinController _spinController;

	[Token(Token = "0x4001222")]
	[FieldOffset(Offset = "0x40")]
	private Reel[] _reels;

	[Token(Token = "0x4001223")]
	[FieldOffset(Offset = "0x48")]
	private Dictionary<CellController, MultiplierDisplayWithImages> _multiplierDisplayPerCellController;

	[Token(Token = "0x4001224")]
	[FieldOffset(Offset = "0x50")]
	private List<CellPositionAndMultiplier> _cellPositionsAndMultiplierValues;

	[Token(Token = "0x600131E")]
	[Address(RVA = "0xA4AB2C", Offset = "0xA4AB2C", VA = "0xA4AB2C")]
	public SymbolMultiplierAnimHandler()
	{
	}

	[Token(Token = "0x600131F")]
	[Address(RVA = "0xA4AB94", Offset = "0xA4AB94", VA = "0xA4AB94")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001320")]
	[Address(RVA = "0xA4AC3C", Offset = "0xA4AC3C", VA = "0xA4AC3C", Slot = "7")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6001321")]
	[Address(RVA = "0xA4AEC8", Offset = "0xA4AEC8", VA = "0xA4AEC8", Slot = "4")]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001322")]
	[Address(RVA = "0xA4B3B4", Offset = "0xA4B3B4", VA = "0xA4B3B4", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6001323")]
	[Address(RVA = "0xA4AEE0", Offset = "0xA4AEE0", VA = "0xA4AEE0")]
	private void AddSymbolsAndMultipliersToList(CellPopulationOutcome cellPopulationOutcome)
	{
	}

	[Token(Token = "0x6001324")]
	[Address(RVA = "0xA4B450", Offset = "0xA4B450", VA = "0xA4B450")]
	private void OnCellSwapInAddMultiplierImages(CellController cellController)
	{
	}

	[Token(Token = "0x6001325")]
	[Address(RVA = "0xA4B718", Offset = "0xA4B718", VA = "0xA4B718")]
	private void OnCellSwapOutHandlerRemoveMultiplierImages(CellController cellController)
	{
	}

	[Token(Token = "0x6001326")]
	[Address(RVA = "0xA4B84C", Offset = "0xA4B84C", VA = "0xA4B84C", Slot = "9")]
	public IEnumerator HandleSpinStop(SpinOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001327")]
	[Address(RVA = "0xA4B8B0", Offset = "0xA4B8B0", VA = "0xA4B8B0", Slot = "8")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6001328")]
	[Address(RVA = "0xA4BA9C", Offset = "0xA4BA9C", VA = "0xA4BA9C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
