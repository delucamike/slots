using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200030E")]
public class StickySymbolHandler : MonoBehaviour, ICellPopulationOutcomeHandler, IEvaluationResultHandler, IStopSpinHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x200030F")]
	public class StickySymbol
	{
		[Token(Token = "0x40011E2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public OutcomeCell StickyCell;

		[Token(Token = "0x40011E3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public Symbol StickyVisual;

		[Token(Token = "0x60012E4")]
		[Address(RVA = "0xA3C878", Offset = "0xA3C878", VA = "0xA3C878")]
		public StickySymbol()
		{
		}
	}

	[Token(Token = "0x2000C35")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830A1C", Offset = "0x830A1C")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D3B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x4003D3C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal StickySymbolHandler _0024this;

		[Token(Token = "0x4003D3D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003D3E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D3F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B3D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005155")]
			[Address(RVA = "0xA3E260", Offset = "0xA3E260", VA = "0xA3E260", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B3E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005156")]
			[Address(RVA = "0xA3E268", Offset = "0xA3E268", VA = "0xA3E268", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005153")]
		[Address(RVA = "0xA3C474", Offset = "0xA3C474", VA = "0xA3C474")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005154")]
		[Address(RVA = "0xA3DFA4", Offset = "0xA3DFA4", VA = "0xA3DFA4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005157")]
		[Address(RVA = "0xA3E270", Offset = "0xA3E270", VA = "0xA3E270", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005158")]
		[Address(RVA = "0xA3E274", Offset = "0xA3E274", VA = "0xA3E274", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C36")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830A7C", Offset = "0x830A7C")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D40")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal EvaluationResult evalResult;

		[Token(Token = "0x4003D41")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal StickySymbolHandler _0024this;

		[Token(Token = "0x4003D42")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003D43")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D44")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B3F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600515B")]
			[Address(RVA = "0xA3E570", Offset = "0xA3E570", VA = "0xA3E570", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B40")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600515C")]
			[Address(RVA = "0xA3E578", Offset = "0xA3E578", VA = "0xA3E578", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005159")]
		[Address(RVA = "0xA3C508", Offset = "0xA3C508", VA = "0xA3C508")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600515A")]
		[Address(RVA = "0xA3E2D8", Offset = "0xA3E2D8", VA = "0xA3E2D8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600515D")]
		[Address(RVA = "0xA3E580", Offset = "0xA3E580", VA = "0xA3E580", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600515E")]
		[Address(RVA = "0xA3E584", Offset = "0xA3E584", VA = "0xA3E584", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830AEC", Offset = "0x830AEC")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D47")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003D48")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal StickySymbolHandler _0024this;

		[Token(Token = "0x4003D49")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003D4A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D4B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B41")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005163")]
			[Address(RVA = "0xA3E640", Offset = "0xA3E640", VA = "0xA3E640", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B42")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005164")]
			[Address(RVA = "0xA3E648", Offset = "0xA3E648", VA = "0xA3E648", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005161")]
		[Address(RVA = "0xA3DCE4", Offset = "0xA3DCE4", VA = "0xA3DCE4")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005162")]
		[Address(RVA = "0xA3E5E8", Offset = "0xA3E5E8", VA = "0xA3E5E8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005165")]
		[Address(RVA = "0xA3E650", Offset = "0xA3E650", VA = "0xA3E650", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005166")]
		[Address(RVA = "0xA3E654", Offset = "0xA3E654", VA = "0xA3E654", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40011DB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[SortingLayer]
	[SerializeField]
	private int _stickiedLayer;

	[Token(Token = "0x40011DC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
	[SerializeField]
	private int _stickiedOrder;

	[Token(Token = "0x40011DD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private Transform _stickyRoot;

	[Token(Token = "0x40011DE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[SerializeField]
	private List<string> _symbolsToSticky;

	[Token(Token = "0x40011DF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private List<StickySymbol> _stickySymbols;

	[Token(Token = "0x40011E0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private Dictionary<StickySymbol, string> _originalIds;

	[Token(Token = "0x40011E1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private SpinController _spinController;

	[Token(Token = "0x60012D4")]
	[Address(RVA = "0xA3C2F8", Offset = "0xA3C2F8", VA = "0xA3C2F8")]
	public StickySymbolHandler()
	{
	}

	[Token(Token = "0x60012D5")]
	[Address(RVA = "0xA3C368", Offset = "0xA3C368", VA = "0xA3C368")]
	private void Awake()
	{
	}

	[Token(Token = "0x60012D6")]
	[Address(RVA = "0xA3C3E8", Offset = "0xA3C3E8", VA = "0xA3C3E8", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60012D7")]
	[Address(RVA = "0xA3C47C", Offset = "0xA3C47C", VA = "0xA3C47C", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult evalResult)
	{
		return null;
	}

	[Token(Token = "0x60012D8")]
	[Address(RVA = "0xA3C510", Offset = "0xA3C510", VA = "0xA3C510")]
	public StickySymbol StickSymbol(OutcomeCell cell, bool replace = false)
	{
		return null;
	}

	[Token(Token = "0x60012D9")]
	[Address(RVA = "0xA3CFF4", Offset = "0xA3CFF4", VA = "0xA3CFF4")]
	public void UnstickSymbol(int reelIdx, int rowIdx)
	{
	}

	[Token(Token = "0x60012DA")]
	[Address(RVA = "0xA3D1B0", Offset = "0xA3D1B0", VA = "0xA3D1B0")]
	public void UnstickSymbol(StickySymbol stickySymbol)
	{
	}

	[Token(Token = "0x60012DB")]
	[Address(RVA = "0xA3D298", Offset = "0xA3D298", VA = "0xA3D298")]
	public bool HasSticky(int reelIdx, int rowIdx)
	{
		return default;
	}

	[Token(Token = "0x60012DC")]
	[Address(RVA = "0xA3D390", Offset = "0xA3D390", VA = "0xA3D390")]
	public void StampSymbol(int reelIdx, int rowIdx)
	{
	}

	[Token(Token = "0x60012DD")]
	[Address(RVA = "0xA3D54C", Offset = "0xA3D54C", VA = "0xA3D54C")]
	public void StampSymbol(StickySymbol stickySymbol)
	{
	}

	[Token(Token = "0x60012DE")]
	[Address(RVA = "0xA3D974", Offset = "0xA3D974", VA = "0xA3D974")]
	public List<StickySymbol> StickCells(CellPopulationOutcome cellOutcome, [Optional] List<StickySymbol> addedStickies, [Optional] List<string> symbolsToStickyOverride)
	{
		return null;
	}

	[Token(Token = "0x60012DF")]
	[Address(RVA = "0xA3DC58", Offset = "0xA3DC58", VA = "0xA3DC58", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x60012E0")]
	[Address(RVA = "0xA3C880", Offset = "0xA3C880", VA = "0xA3C880")]
	private Symbol SpawnStickyVisual(OutcomeCell cell)
	{
		return null;
	}

	[Token(Token = "0x60012E1")]
	[Address(RVA = "0xA3DCEC", Offset = "0xA3DCEC", VA = "0xA3DCEC")]
	public void ClearStickies()
	{
	}

	[Token(Token = "0x60012E2")]
	[Address(RVA = "0xA3DEBC", Offset = "0xA3DEBC", VA = "0xA3DEBC", Slot = "8")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x60012E3")]
	[Address(RVA = "0xA3DF9C", Offset = "0xA3DF9C", VA = "0xA3DF9C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
