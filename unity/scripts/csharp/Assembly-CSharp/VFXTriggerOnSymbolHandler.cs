using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000335")]
public class VFXTriggerOnSymbolHandler : MonoBehaviour, IEnterSectionHandler, IStartSpinHandler, ICellPopulationOutcomeHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x2000C87")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833138", Offset = "0x833138")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E65")]
		[FieldOffset(Offset = "0x10")]
		internal VFXTriggerOnSymbolHandler _0024this;

		[Token(Token = "0x4003E66")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003E67")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E68")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B97")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052C0")]
			[Address(RVA = "0x9D2450", Offset = "0x9D2450", VA = "0x9D2450", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B98")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052C1")]
			[Address(RVA = "0x9D2458", Offset = "0x9D2458", VA = "0x9D2458", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052BE")]
		[Address(RVA = "0x9D1DA4", Offset = "0x9D1DA4", VA = "0x9D1DA4")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60052BF")]
		[Address(RVA = "0x9D23D0", Offset = "0x9D23D0", VA = "0x9D23D0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052C2")]
		[Address(RVA = "0x9D2460", Offset = "0x9D2460", VA = "0x9D2460", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052C3")]
		[Address(RVA = "0x9D2464", Offset = "0x9D2464", VA = "0x9D2464", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C88")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833198", Offset = "0x833198")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E69")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x4003E6A")]
		[FieldOffset(Offset = "0x18")]
		internal VFXTriggerOnSymbolHandler _0024this;

		[Token(Token = "0x4003E6B")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003E6C")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E6D")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B99")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052C6")]
			[Address(RVA = "0x9D2358", Offset = "0x9D2358", VA = "0x9D2358", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B9A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052C7")]
			[Address(RVA = "0x9D2360", Offset = "0x9D2360", VA = "0x9D2360", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052C4")]
		[Address(RVA = "0x9D1E38", Offset = "0x9D1E38", VA = "0x9D1E38")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60052C5")]
		[Address(RVA = "0x9D1F64", Offset = "0x9D1F64", VA = "0x9D1F64", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052C8")]
		[Address(RVA = "0x9D2368", Offset = "0x9D2368", VA = "0x9D2368", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052C9")]
		[Address(RVA = "0x9D236C", Offset = "0x9D236C", VA = "0x9D236C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001322")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _symbol;

	[Token(Token = "0x4001323")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private bool _anticipation;

	[Token(Token = "0x4001324")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x8330AC", Offset = "0x8330AC")]
	[SerializeField]
	private List<int> _reelsTriggeringSymbol;

	[Token(Token = "0x4001325")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private SequencedVFXController _vfxController;

	[Token(Token = "0x4001326")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private SequencedVFXController.Mode _vfxMode;

	[Token(Token = "0x4001327")]
	[FieldOffset(Offset = "0x3C")]
	private bool _autoPlay;

	[Token(Token = "0x4001328")]
	[FieldOffset(Offset = "0x40")]
	private SpinController _spinController;

	[Token(Token = "0x4001329")]
	[FieldOffset(Offset = "0x48")]
	private List<int> _reelsWithSymbols;

	[Token(Token = "0x600142E")]
	[Address(RVA = "0x9D1A18", Offset = "0x9D1A18", VA = "0x9D1A18")]
	public VFXTriggerOnSymbolHandler()
	{
	}

	[Token(Token = "0x600142F")]
	[Address(RVA = "0x9D1A88", Offset = "0x9D1A88", VA = "0x9D1A88", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6001430")]
	[Address(RVA = "0x9D1C08", Offset = "0x9D1C08", VA = "0x9D1C08", Slot = "8")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6001431")]
	[Address(RVA = "0x9D1D38", Offset = "0x9D1D38", VA = "0x9D1D38", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001432")]
	[Address(RVA = "0x9D1DAC", Offset = "0x9D1DAC", VA = "0x9D1DAC", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001433")]
	[Address(RVA = "0x9D1E40", Offset = "0x9D1E40", VA = "0x9D1E40")]
	private void OnReelStop(int reelId)
	{
	}

	[Token(Token = "0x6001434")]
	[Address(RVA = "0x9D1F5C", Offset = "0x9D1F5C", VA = "0x9D1F5C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
