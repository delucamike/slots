using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000237")]
public class ArrowVFXHandler : MonoBehaviour, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000B56")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x827F10", Offset = "0x827F10")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003835")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003836")]
		[FieldOffset(Offset = "0x18")]
		internal ArrowVFXHandler _0024this;

		[Token(Token = "0x4003837")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003838")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003839")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x400383A")]
		[FieldOffset(Offset = "0x0")]
		private static Predicate<CellController> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000A0B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D25")]
			[Address(RVA = "0x18DADD0", Offset = "0x18DADD0", VA = "0x18DADD0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A0C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D26")]
			[Address(RVA = "0x18DADD8", Offset = "0x18DADD8", VA = "0x18DADD8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D23")]
		[Address(RVA = "0x18DAA34", Offset = "0x18DAA34", VA = "0x18DAA34")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004D24")]
		[Address(RVA = "0x18DAA44", Offset = "0x18DAA44", VA = "0x18DAA44", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D27")]
		[Address(RVA = "0x18DADE0", Offset = "0x18DADE0", VA = "0x18DADE0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D28")]
		[Address(RVA = "0x18DADE4", Offset = "0x18DADE4", VA = "0x18DADE4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004D29")]
		[Address(RVA = "0x18DAE48", Offset = "0x18DAE48", VA = "0x18DAE48")]
		private static bool _003C_003Em__0(CellController cell)
		{
			return default;
		}
	}

	[Token(Token = "0x4000C8A")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _continueArrowVFXId;

	[Token(Token = "0x4000C8B")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _endArrowVFXId;

	[Token(Token = "0x4000C8C")]
	[FieldOffset(Offset = "0x28")]
	private Reel[] _reels;

	[Token(Token = "0x4000C8D")]
	[FieldOffset(Offset = "0x30")]
	private bool _autoPlay;

	[Token(Token = "0x6000DFF")]
	[Address(RVA = "0x18DA890", Offset = "0x18DA890", VA = "0x18DA890")]
	public ArrowVFXHandler()
	{
	}

	[Token(Token = "0x6000E00")]
	[Address(RVA = "0x18DA8F8", Offset = "0x18DA8F8", VA = "0x18DA8F8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000E01")]
	[Address(RVA = "0x18DA9A8", Offset = "0x18DA9A8", VA = "0x18DA9A8", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000E02")]
	[Address(RVA = "0x18DAA3C", Offset = "0x18DAA3C", VA = "0x18DAA3C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
