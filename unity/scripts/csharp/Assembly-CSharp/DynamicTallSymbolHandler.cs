using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000228")]
public class DynamicTallSymbolHandler : MonoBehaviour, IEvaluationResultHandler, IStopSpinHandler, ICellRefreshHandler, ISpinHandler
{
	[Token(Token = "0x2000B44")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82759C", Offset = "0x82759C")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037C5")]
		[FieldOffset(Offset = "0x10")]
		internal EvaluationResult spinResult;

		[Token(Token = "0x40037C6")]
		[FieldOffset(Offset = "0x18")]
		internal DynamicTallSymbolHandler _0024this;

		[Token(Token = "0x40037C7")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40037C8")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40037C9")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009EF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CC8")]
			[Address(RVA = "0x935C90", Offset = "0x935C90", VA = "0x935C90", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009F0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CC9")]
			[Address(RVA = "0x935C98", Offset = "0x935C98", VA = "0x935C98", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CC6")]
		[Address(RVA = "0x9353C0", Offset = "0x9353C0", VA = "0x9353C0")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004CC7")]
		[Address(RVA = "0x935A10", Offset = "0x935A10", VA = "0x935A10", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CCA")]
		[Address(RVA = "0x935CA0", Offset = "0x935CA0", VA = "0x935CA0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CCB")]
		[Address(RVA = "0x935CA4", Offset = "0x935CA4", VA = "0x935CA4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B45")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8275FC", Offset = "0x8275FC")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037CA")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome outcome;

		[Token(Token = "0x40037CB")]
		[FieldOffset(Offset = "0x18")]
		internal DynamicTallSymbolHandler _0024this;

		[Token(Token = "0x40037CC")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40037CD")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40037CE")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009F1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CCE")]
			[Address(RVA = "0x935F94", Offset = "0x935F94", VA = "0x935F94", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009F2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CCF")]
			[Address(RVA = "0x935F9C", Offset = "0x935F9C", VA = "0x935F9C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CCC")]
		[Address(RVA = "0x935A00", Offset = "0x935A00", VA = "0x935A00")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004CCD")]
		[Address(RVA = "0x935D08", Offset = "0x935D08", VA = "0x935D08", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CD0")]
		[Address(RVA = "0x935FA4", Offset = "0x935FA4", VA = "0x935FA4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CD1")]
		[Address(RVA = "0x935FA8", Offset = "0x935FA8", VA = "0x935FA8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000C25")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<string> _tallSymbolNames;

	[Token(Token = "0x4000C26")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private int _tallSymbolLength;

	[Token(Token = "0x4000C27")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	private char _apendixSplitCharacter;

	[Token(Token = "0x4000C28")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000C29")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private DynamicSymbolsHandler _dynamicSymbolsHandler;

	[Token(Token = "0x4000C2A")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private SpinController _spinController;

	[Token(Token = "0x4000C2B")]
	[FieldOffset(Offset = "0x40")]
	private List<int> _dynamicSymbols;

	[Token(Token = "0x4000C2C")]
	[FieldOffset(Offset = "0x48")]
	private List<PopulationEntry> _reels;

	[Token(Token = "0x4000C2D")]
	[FieldOffset(Offset = "0x50")]
	private List<PopulationEntry> _lastReels;

	[Token(Token = "0x6000DB6")]
	[Address(RVA = "0x934C94", Offset = "0x934C94", VA = "0x934C94")]
	public DynamicTallSymbolHandler()
	{
	}

	[Token(Token = "0x6000DB7")]
	[Address(RVA = "0x934CA4", Offset = "0x934CA4", VA = "0x934CA4", Slot = "7")]
	public void HandleCellRefresh()
	{
	}

	[Token(Token = "0x6000DB8")]
	[Address(RVA = "0x935334", Offset = "0x935334", VA = "0x935334", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000DB9")]
	[Address(RVA = "0x9353C8", Offset = "0x9353C8", VA = "0x9353C8")]
	private void RemoveOnScreenStops(int reelIndex)
	{
	}

	[Token(Token = "0x6000DBA")]
	[Address(RVA = "0x934E7C", Offset = "0x934E7C", VA = "0x934E7C")]
	private void DisplayTallSymbolsOnVisibleCells(int reelIndex)
	{
	}

	[Token(Token = "0x6000DBB")]
	[Address(RVA = "0x935544", Offset = "0x935544", VA = "0x935544")]
	private void DisplayRemainingTallsOnStrip(int reelIndex)
	{
	}

	[Token(Token = "0x6000DBC")]
	[Address(RVA = "0x935974", Offset = "0x935974", VA = "0x935974", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000DBD")]
	[Address(RVA = "0x935A08", Offset = "0x935A08", VA = "0x935A08", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
