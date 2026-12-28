using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000265")]
public class MegaSymbolNudgeHandler : MonoBehaviour, ICellPopulationOutcomeHandler, ISpinHandler
{
	[Token(Token = "0x2000B88")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829C38", Offset = "0x829C38")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000B89")]
		private sealed class _003CHandleCellPopulationOutcome_003Ec__AnonStorey1
		{
			[Token(Token = "0x4003958")]
			[FieldOffset(Offset = "0x10")]
			internal CellPopulationOutcome nudgedOutcome;

			[Token(Token = "0x4003959")]
			[FieldOffset(Offset = "0x18")]
			internal _003CHandleCellPopulationOutcome_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6004E3B")]
			[Address(RVA = "0x189E204", Offset = "0x189E204", VA = "0x189E204")]
			public _003CHandleCellPopulationOutcome_003Ec__AnonStorey1()
			{
			}

			[Token(Token = "0x6004E3C")]
			[Address(RVA = "0x189E368", Offset = "0x189E368", VA = "0x189E368")]
			internal void _003C_003Em__0(CellPopulationOutcome cellPopulationOutcome)
			{
			}
		}

		[Token(Token = "0x400394E")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x400394F")]
		[FieldOffset(Offset = "0x18")]
		internal List<int> _003CvirtualStops_003E__0;

		[Token(Token = "0x4003950")]
		[FieldOffset(Offset = "0x20")]
		internal int[] _003CnudgeAmounts_003E__0;

		[Token(Token = "0x4003951")]
		[FieldOffset(Offset = "0x28")]
		internal bool _003ChasNudge_003E__0;

		[Token(Token = "0x4003952")]
		[FieldOffset(Offset = "0x30")]
		internal MegaSymbolNudgeHandler _0024this;

		[Token(Token = "0x4003953")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003954")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003955")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x4003956")]
		[FieldOffset(Offset = "0x48")]
		private _003CHandleCellPopulationOutcome_003Ec__AnonStorey1 _0024locvar1;

		[Token(Token = "0x4003957")]
		[FieldOffset(Offset = "0x0")]
		private static Func<uint, int> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000A5F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E36")]
			[Address(RVA = "0x189E2D8", Offset = "0x189E2D8", VA = "0x189E2D8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A60")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E37")]
			[Address(RVA = "0x189E2E0", Offset = "0x189E2E0", VA = "0x189E2E0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E34")]
		[Address(RVA = "0x189D8B8", Offset = "0x189D8B8", VA = "0x189D8B8")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004E35")]
		[Address(RVA = "0x189D8C8", Offset = "0x189D8C8", VA = "0x189D8C8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E38")]
		[Address(RVA = "0x189E2E8", Offset = "0x189E2E8", VA = "0x189E2E8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E39")]
		[Address(RVA = "0x189E2FC", Offset = "0x189E2FC", VA = "0x189E2FC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004E3A")]
		[Address(RVA = "0x189E360", Offset = "0x189E360", VA = "0x189E360")]
		private static int _003C_003Em__0(uint i)
		{
			return default;
		}
	}

	[Token(Token = "0x4000D9C")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x829C14", Offset = "0x829C14")]
	public List<string> IdsToNudge;

	[Token(Token = "0x4000D9D")]
	[FieldOffset(Offset = "0x20")]
	private Reel[] _reels;

	[Token(Token = "0x4000D9E")]
	[FieldOffset(Offset = "0x28")]
	private SpinController _spinController;

	[Token(Token = "0x4000D9F")]
	[FieldOffset(Offset = "0x30")]
	private List<MegaSymbolMap.MegaSymbolDefinition> _megaSymbolDefinitions;

	[Token(Token = "0x6000EFF")]
	[Address(RVA = "0x189D6DC", Offset = "0x189D6DC", VA = "0x189D6DC")]
	public MegaSymbolNudgeHandler()
	{
	}

	[Token(Token = "0x6000F00")]
	[Address(RVA = "0x189D6E4", Offset = "0x189D6E4", VA = "0x189D6E4")]
	public void Start()
	{
	}

	[Token(Token = "0x6000F01")]
	[Address(RVA = "0x189D82C", Offset = "0x189D82C", VA = "0x189D82C", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000F02")]
	[Address(RVA = "0x189D8C0", Offset = "0x189D8C0", VA = "0x189D8C0", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
