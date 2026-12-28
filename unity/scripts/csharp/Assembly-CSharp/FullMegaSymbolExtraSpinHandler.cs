using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000234")]
public class FullMegaSymbolExtraSpinHandler : MonoBehaviour, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000B53")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x827DE0", Offset = "0x827DE0")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400381D")]
		[FieldOffset(Offset = "0x10")]
		internal List<int> _003CoccupiedReels_003E__0;

		[Token(Token = "0x400381E")]
		[FieldOffset(Offset = "0x18")]
		internal bool _003CisSymbolValid_003E__0;

		[Token(Token = "0x400381F")]
		[FieldOffset(Offset = "0x19")]
		internal bool _003CisPartValid_003E__0;

		[Token(Token = "0x4003820")]
		[FieldOffset(Offset = "0x20")]
		internal List<MegaSymbolMap.MegaSymbolDefinition> _003CmegaSymbolDefs_003E__0;

		[Token(Token = "0x4003821")]
		[FieldOffset(Offset = "0x28")]
		internal List<MegaSymbolMap.MegaSymbolDefinition>.Enumerator _0024locvar0;

		[Token(Token = "0x4003822")]
		[FieldOffset(Offset = "0x40")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003823")]
		[FieldOffset(Offset = "0x48")]
		internal List<int>.Enumerator _0024locvar3;

		[Token(Token = "0x4003824")]
		[FieldOffset(Offset = "0x60")]
		internal ExtraSpinOutcome _003CextraSpin_003E__0;

		[Token(Token = "0x4003825")]
		[FieldOffset(Offset = "0x68")]
		internal SpinOutcome _003CextraSpinResults_003E__0;

		[Token(Token = "0x4003826")]
		[FieldOffset(Offset = "0x70")]
		internal List<int>.Enumerator _0024locvar4;

		[Token(Token = "0x4003827")]
		[FieldOffset(Offset = "0x88")]
		internal FullMegaSymbolExtraSpinHandler _0024this;

		[Token(Token = "0x4003828")]
		[FieldOffset(Offset = "0x90")]
		internal object _0024current;

		[Token(Token = "0x4003829")]
		[FieldOffset(Offset = "0x98")]
		internal bool _0024disposing;

		[Token(Token = "0x400382A")]
		[FieldOffset(Offset = "0x9C")]
		internal int _0024PC;

		[Token(Token = "0x17000A07")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D17")]
			[Address(RVA = "0x18F9718", Offset = "0x18F9718", VA = "0x18F9718", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A08")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D18")]
			[Address(RVA = "0x18F9720", Offset = "0x18F9720", VA = "0x18F9720", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D15")]
		[Address(RVA = "0x18F8C18", Offset = "0x18F8C18", VA = "0x18F8C18")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004D16")]
		[Address(RVA = "0x18F8C28", Offset = "0x18F8C28", VA = "0x18F8C28", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D19")]
		[Address(RVA = "0x18F9728", Offset = "0x18F9728", VA = "0x18F9728", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D1A")]
		[Address(RVA = "0x18F973C", Offset = "0x18F973C", VA = "0x18F973C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000C7E")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x827DAC", Offset = "0x827DAC")]
	public List<string> ValidMegaSymbolIds;

	[Token(Token = "0x4000C7F")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private float _delayBetweenSpins;

	[Token(Token = "0x4000C80")]
	[FieldOffset(Offset = "0x28")]
	private MegaSymbolController _megaSymbolController;

	[Token(Token = "0x4000C81")]
	[FieldOffset(Offset = "0x30")]
	private MoreFreeSpinsPanel _freeSpinsPanel;

	[Token(Token = "0x4000C82")]
	[FieldOffset(Offset = "0x38")]
	private SpinController _spinController;

	[Token(Token = "0x4000C83")]
	[FieldOffset(Offset = "0x40")]
	private LockedReelsHandler _lockedReelsHandler;

	[Token(Token = "0x17000196")]
	private MegaSymbolController MegaSymbolCtrl
	{
		[Token(Token = "0x6000DF5")]
		[Address(RVA = "0x18F8984", Offset = "0x18F8984", VA = "0x18F8984")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000197")]
	private MoreFreeSpinsPanel FreeSpinsPanel
	{
		[Token(Token = "0x6000DF6")]
		[Address(RVA = "0x18F8A3C", Offset = "0x18F8A3C", VA = "0x18F8A3C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000DF4")]
	[Address(RVA = "0x18F8974", Offset = "0x18F8974", VA = "0x18F8974")]
	public FullMegaSymbolExtraSpinHandler()
	{
	}

	[Token(Token = "0x6000DF7")]
	[Address(RVA = "0x18F8B1C", Offset = "0x18F8B1C", VA = "0x18F8B1C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000DF8")]
	[Address(RVA = "0x18F8B8C", Offset = "0x18F8B8C", VA = "0x18F8B8C", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000DF9")]
	[Address(RVA = "0x18F8C20", Offset = "0x18F8C20", VA = "0x18F8C20", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
