using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200030D")]
public class StackedSymbolNudgeHandler : MonoBehaviour, ICellPopulationOutcomeHandler, ISpinHandler
{
	[Token(Token = "0x2000C33")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830934", Offset = "0x830934")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000C34")]
		private sealed class _003CHandleCellPopulationOutcome_003Ec__AnonStorey1
		{
			[Token(Token = "0x4003D39")]
			[FieldOffset(Offset = "0x10")]
			internal CellPopulationOutcome nudgedOutcome;

			[Token(Token = "0x4003D3A")]
			[FieldOffset(Offset = "0x18")]
			internal _003CHandleCellPopulationOutcome_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6005151")]
			[Address(RVA = "0xA3C0DC", Offset = "0xA3C0DC", VA = "0xA3C0DC")]
			public _003CHandleCellPopulationOutcome_003Ec__AnonStorey1()
			{
			}

			[Token(Token = "0x6005152")]
			[Address(RVA = "0xA3C174", Offset = "0xA3C174", VA = "0xA3C174")]
			internal void _003C_003Em__0(CellPopulationOutcome cellPopulationOutcome)
			{
			}
		}

		[Token(Token = "0x4003D2B")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x4003D2C")]
		[FieldOffset(Offset = "0x18")]
		internal List<int> _003CvirtualStops_003E__0;

		[Token(Token = "0x4003D2D")]
		[FieldOffset(Offset = "0x20")]
		internal bool _003ChasNudge_003E__0;

		[Token(Token = "0x4003D2E")]
		[FieldOffset(Offset = "0x28")]
		internal int[] _003CnudgeAmounts_003E__0;

		[Token(Token = "0x4003D2F")]
		[FieldOffset(Offset = "0x30")]
		internal bool _003ChasReelNudge_003E__0;

		[Token(Token = "0x4003D30")]
		[FieldOffset(Offset = "0x34")]
		internal int _003CnudgeDirection_003E__0;

		[Token(Token = "0x4003D31")]
		[FieldOffset(Offset = "0x38")]
		internal int _003CnbNotNudgedSymbols_003E__1;

		[Token(Token = "0x4003D32")]
		[FieldOffset(Offset = "0x40")]
		internal List<Strip> _003Cstrips_003E__0;

		[Token(Token = "0x4003D33")]
		[FieldOffset(Offset = "0x48")]
		internal StackedSymbolNudgeHandler _0024this;

		[Token(Token = "0x4003D34")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4003D35")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D36")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x4003D37")]
		[FieldOffset(Offset = "0x60")]
		private _003CHandleCellPopulationOutcome_003Ec__AnonStorey1 _0024locvar0;

		[Token(Token = "0x4003D38")]
		[FieldOffset(Offset = "0x0")]
		private static Func<uint, int> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000B3B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600514C")]
			[Address(RVA = "0xA3C0E4", Offset = "0xA3C0E4", VA = "0xA3C0E4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B3C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600514D")]
			[Address(RVA = "0xA3C0EC", Offset = "0xA3C0EC", VA = "0xA3C0EC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600514A")]
		[Address(RVA = "0xA3B82C", Offset = "0xA3B82C", VA = "0xA3B82C")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600514B")]
		[Address(RVA = "0xA3B83C", Offset = "0xA3B83C", VA = "0xA3B83C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600514E")]
		[Address(RVA = "0xA3C0F4", Offset = "0xA3C0F4", VA = "0xA3C0F4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600514F")]
		[Address(RVA = "0xA3C108", Offset = "0xA3C108", VA = "0xA3C108", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005150")]
		[Address(RVA = "0xA3C16C", Offset = "0xA3C16C", VA = "0xA3C16C")]
		private static int _003C_003Em__0(uint i)
		{
			return default;
		}
	}

	[Token(Token = "0x40011D8")]
	[FieldOffset(Offset = "0x18")]
	public string IdToNudge;

	[Token(Token = "0x40011D9")]
	[FieldOffset(Offset = "0x20")]
	private Reel[] _reels;

	[Token(Token = "0x40011DA")]
	[FieldOffset(Offset = "0x28")]
	private SpinController _spinController;

	[Token(Token = "0x60012D0")]
	[Address(RVA = "0xA3B6E0", Offset = "0xA3B6E0", VA = "0xA3B6E0")]
	public StackedSymbolNudgeHandler()
	{
	}

	[Token(Token = "0x60012D1")]
	[Address(RVA = "0xA3B6E8", Offset = "0xA3B6E8", VA = "0xA3B6E8")]
	public void Start()
	{
	}

	[Token(Token = "0x60012D2")]
	[Address(RVA = "0xA3B7A0", Offset = "0xA3B7A0", VA = "0xA3B7A0", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60012D3")]
	[Address(RVA = "0xA3B834", Offset = "0xA3B834", VA = "0xA3B834", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
