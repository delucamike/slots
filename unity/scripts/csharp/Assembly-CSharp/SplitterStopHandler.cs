using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200030A")]
public class SplitterStopHandler : MonoBehaviour, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000C2F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830794", Offset = "0x830794")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D1B")]
		[FieldOffset(Offset = "0x10")]
		internal SplitterStopHandler _0024this;

		[Token(Token = "0x4003D1C")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003D1D")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D1E")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B35")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005138")]
			[Address(RVA = "0xA98D98", Offset = "0xA98D98", VA = "0xA98D98", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B36")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005139")]
			[Address(RVA = "0xA98DA0", Offset = "0xA98DA0", VA = "0xA98DA0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005136")]
		[Address(RVA = "0xA98C6C", Offset = "0xA98C6C", VA = "0xA98C6C")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005137")]
		[Address(RVA = "0xA98C7C", Offset = "0xA98C7C", VA = "0xA98C7C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600513A")]
		[Address(RVA = "0xA98DA8", Offset = "0xA98DA8", VA = "0xA98DA8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600513B")]
		[Address(RVA = "0xA98DBC", Offset = "0xA98DBC", VA = "0xA98DBC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40011CD")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private ChainLinker _firstChainLinker;

	[Token(Token = "0x60012BE")]
	[Address(RVA = "0xA98BF8", Offset = "0xA98BF8", VA = "0xA98BF8")]
	public SplitterStopHandler()
	{
	}

	[Token(Token = "0x60012BF")]
	[Address(RVA = "0xA98C00", Offset = "0xA98C00", VA = "0xA98C00", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x60012C0")]
	[Address(RVA = "0xA98C74", Offset = "0xA98C74", VA = "0xA98C74", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
