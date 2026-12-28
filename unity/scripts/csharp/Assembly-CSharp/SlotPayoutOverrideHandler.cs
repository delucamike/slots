using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200013E")]
public class SlotPayoutOverrideHandler : MonoBehaviour, IStartSpinHandler, IVirtualStopsHandler, ICellPopulationOutcomeHandler, ISpinHandler
{
	[Token(Token = "0x2000AA2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E5DC", Offset = "0x81E5DC")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40034CC")]
		[FieldOffset(Offset = "0x10")]
		internal SlotPayoutOverrideHandler _0024this;

		[Token(Token = "0x40034CD")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40034CE")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40034CF")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000929")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60049DF")]
			[Address(RVA = "0x189BE38", Offset = "0x189BE38", VA = "0x189BE38", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700092A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60049E0")]
			[Address(RVA = "0x189BE40", Offset = "0x189BE40", VA = "0x189BE40", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60049DD")]
		[Address(RVA = "0x189B870", Offset = "0x189B870", VA = "0x189B870")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60049DE")]
		[Address(RVA = "0x189BCDC", Offset = "0x189BCDC", VA = "0x189BCDC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60049E1")]
		[Address(RVA = "0x189BE48", Offset = "0x189BE48", VA = "0x189BE48", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60049E2")]
		[Address(RVA = "0x189BE5C", Offset = "0x189BE5C", VA = "0x189BE5C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AA3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E63C", Offset = "0x81E63C")]
	private sealed class _003CHandleVirtualStops_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40034D0")]
		[FieldOffset(Offset = "0x10")]
		internal List<int> stops;

		[Token(Token = "0x40034D1")]
		[FieldOffset(Offset = "0x18")]
		internal SlotPayoutOverrideHandler _0024this;

		[Token(Token = "0x40034D2")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40034D3")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40034D4")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x1700092B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60049E5")]
			[Address(RVA = "0x189C1FC", Offset = "0x189C1FC", VA = "0x189C1FC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700092C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60049E6")]
			[Address(RVA = "0x189C204", Offset = "0x189C204", VA = "0x189C204", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60049E3")]
		[Address(RVA = "0x189B904", Offset = "0x189B904", VA = "0x189B904")]
		[DebuggerHidden]
		public _003CHandleVirtualStops_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60049E4")]
		[Address(RVA = "0x189BEC0", Offset = "0x189BEC0", VA = "0x189BEC0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60049E7")]
		[Address(RVA = "0x189C20C", Offset = "0x189C20C", VA = "0x189C20C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60049E8")]
		[Address(RVA = "0x189C220", Offset = "0x189C220", VA = "0x189C220", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AA4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E69C", Offset = "0x81E69C")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40034D5")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x40034D6")]
		[FieldOffset(Offset = "0x18")]
		internal SlotPayoutOverrideHandler _0024this;

		[Token(Token = "0x40034D7")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40034D8")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40034D9")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x1700092D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60049EB")]
			[Address(RVA = "0x189BC54", Offset = "0x189BC54", VA = "0x189BC54", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700092E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60049EC")]
			[Address(RVA = "0x189BC5C", Offset = "0x189BC5C", VA = "0x189BC5C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60049E9")]
		[Address(RVA = "0x189B998", Offset = "0x189B998", VA = "0x189B998")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60049EA")]
		[Address(RVA = "0x189BA50", Offset = "0x189BA50", VA = "0x189BA50", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60049ED")]
		[Address(RVA = "0x189BC64", Offset = "0x189BC64", VA = "0x189BC64", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60049EE")]
		[Address(RVA = "0x189BC78", Offset = "0x189BC78", VA = "0x189BC78", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400057B")]
	[FieldOffset(Offset = "0x18")]
	private DynamicRTPProvider _paytableProvider;

	[Token(Token = "0x400057C")]
	[FieldOffset(Offset = "0x20")]
	private string _sceneId;

	[Token(Token = "0x400057D")]
	[FieldOffset(Offset = "0x28")]
	private SlotPayoutOverride _payoutOverride;

	[Token(Token = "0x400057E")]
	[FieldOffset(Offset = "0x30")]
	private bool _parametersInitiated;

	[Token(Token = "0x400057F")]
	[FieldOffset(Offset = "0x38")]
	private System.Random _random;

	[Token(Token = "0x4000580")]
	[FieldOffset(Offset = "0x40")]
	private SpinController _spinController;

	[Token(Token = "0x4000581")]
	[FieldOffset(Offset = "0x48")]
	private List<Strip> _tempStrips;

	[Token(Token = "0x6000626")]
	[Address(RVA = "0x189B780", Offset = "0x189B780", VA = "0x189B780")]
	public SlotPayoutOverrideHandler()
	{
	}

	[Token(Token = "0x6000627")]
	[Address(RVA = "0x189B7E8", Offset = "0x189B7E8", VA = "0x189B7E8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000628")]
	[Address(RVA = "0x189B804", Offset = "0x189B804", VA = "0x189B804", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6000629")]
	[Address(RVA = "0x189B878", Offset = "0x189B878", VA = "0x189B878", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleVirtualStops(List<int> stops)
	{
		return null;
	}

	[Token(Token = "0x600062A")]
	[Address(RVA = "0x189B90C", Offset = "0x189B90C", VA = "0x189B90C", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x600062B")]
	[Address(RVA = "0x189B9A0", Offset = "0x189B9A0", VA = "0x189B9A0")]
	private void PrepareParameters()
	{
	}

	[Token(Token = "0x600062C")]
	[Address(RVA = "0x189BA48", Offset = "0x189BA48", VA = "0x189BA48", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
