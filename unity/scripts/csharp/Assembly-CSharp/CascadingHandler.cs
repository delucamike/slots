using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200020E")]
public class CascadingHandler : MonoBehaviour, IEnterSectionHandler, IStopSpinHandler, IVirtualStopsHandler, ISpinHandler
{
	[Token(Token = "0x200020F")]
	private class CellState
	{
		[Token(Token = "0x4000B8C")]
		[FieldOffset(Offset = "0x10")]
		public string SymbolName;

		[Token(Token = "0x4000B8D")]
		[FieldOffset(Offset = "0x18")]
		public bool ToBeRemoved;

		[Token(Token = "0x6000D31")]
		[Address(RVA = "0xA60894", Offset = "0xA60894", VA = "0xA60894")]
		public CellState()
		{
		}
	}

	[Token(Token = "0x2000B29")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8264DC", Offset = "0x8264DC")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003736")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003737")]
		[FieldOffset(Offset = "0x18")]
		internal List<PopulationEntry>.Enumerator _0024locvar2;

		[Token(Token = "0x4003738")]
		[FieldOffset(Offset = "0x30")]
		internal List<WinOutcomeItem>.Enumerator _0024locvar4;

		[Token(Token = "0x4003739")]
		[FieldOffset(Offset = "0x48")]
		internal ExtraSpinOutcome _003CextraSpin_003E__1;

		[Token(Token = "0x400373A")]
		[FieldOffset(Offset = "0x50")]
		internal SpinOutcome _003Cresult_003E__1;

		[Token(Token = "0x400373B")]
		[FieldOffset(Offset = "0x58")]
		internal CascadingHandler _0024this;

		[Token(Token = "0x400373C")]
		[FieldOffset(Offset = "0x60")]
		internal object _0024current;

		[Token(Token = "0x400373D")]
		[FieldOffset(Offset = "0x68")]
		internal bool _0024disposing;

		[Token(Token = "0x400373E")]
		[FieldOffset(Offset = "0x6C")]
		internal int _0024PC;

		[Token(Token = "0x170009C1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C34")]
			[Address(RVA = "0xA61A18", Offset = "0xA61A18", VA = "0xA61A18", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009C2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C35")]
			[Address(RVA = "0xA61A20", Offset = "0xA61A20", VA = "0xA61A20", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C32")]
		[Address(RVA = "0xA60998", Offset = "0xA60998", VA = "0xA60998")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004C33")]
		[Address(RVA = "0xA60DC8", Offset = "0xA60DC8", VA = "0xA60DC8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C36")]
		[Address(RVA = "0xA61A28", Offset = "0xA61A28", VA = "0xA61A28", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C37")]
		[Address(RVA = "0xA61A3C", Offset = "0xA61A3C", VA = "0xA61A3C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000B86")]
	[FieldOffset(Offset = "0x18")]
	private SpinController _spinController;

	[Token(Token = "0x4000B87")]
	[FieldOffset(Offset = "0x20")]
	private List<int> _reelsStops;

	[Token(Token = "0x4000B88")]
	[FieldOffset(Offset = "0x28")]
	private List<List<CellState>> _resultWindow;

	[Token(Token = "0x4000B89")]
	[FieldOffset(Offset = "0x30")]
	private bool _hasBeenRespinned;

	[Token(Token = "0x4000B8A")]
	[FieldOffset(Offset = "0x38")]
	public UnityEvent OnCascade;

	[Token(Token = "0x4000B8B")]
	[FieldOffset(Offset = "0x40")]
	public UnityEvent OnEndCascade;

	[Token(Token = "0x17000191")]
	public bool HasBeenRespinned
	{
		[Token(Token = "0x6000D2A")]
		[Address(RVA = "0xA604BC", Offset = "0xA604BC", VA = "0xA604BC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000D29")]
	[Address(RVA = "0xA604B4", Offset = "0xA604B4", VA = "0xA604B4")]
	public CascadingHandler()
	{
	}

	[Token(Token = "0x6000D2B")]
	[Address(RVA = "0xA604C4", Offset = "0xA604C4", VA = "0xA604C4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000D2C")]
	[Address(RVA = "0xA6056C", Offset = "0xA6056C", VA = "0xA6056C", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000D2D")]
	[Address(RVA = "0xA6090C", Offset = "0xA6090C", VA = "0xA6090C", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000D2E")]
	[Address(RVA = "0xA609A0", Offset = "0xA609A0", VA = "0xA609A0", Slot = "7")]
	public IEnumerator HandleVirtualStops(List<int> stops)
	{
		return null;
	}

	[Token(Token = "0x6000D2F")]
	[Address(RVA = "0xA60B0C", Offset = "0xA60B0C", VA = "0xA60B0C")]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000D30")]
	[Address(RVA = "0xA60DC0", Offset = "0xA60DC0", VA = "0xA60DC0", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
