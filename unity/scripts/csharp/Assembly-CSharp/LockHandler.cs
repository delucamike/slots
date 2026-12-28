using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200025A")]
public class LockHandler : MonoBehaviour, IStartSpinHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x200025B")]
	public enum SpinPhase
	{
		[Token(Token = "0x4000D63")]
		All,
		[Token(Token = "0x4000D64")]
		StartSpin,
		[Token(Token = "0x4000D65")]
		StopSpin
	}

	[Token(Token = "0x2000B7B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8294F4", Offset = "0x8294F4")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038F2")]
		[FieldOffset(Offset = "0x10")]
		internal LockHandler _0024this;

		[Token(Token = "0x40038F3")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40038F4")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40038F5")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000A47")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DEA")]
			[Address(RVA = "0x1933F0C", Offset = "0x1933F0C", VA = "0x1933F0C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A48")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DEB")]
			[Address(RVA = "0x1933F14", Offset = "0x1933F14", VA = "0x1933F14", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DE8")]
		[Address(RVA = "0x1933674", Offset = "0x1933674", VA = "0x1933674")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004DE9")]
		[Address(RVA = "0x1933E1C", Offset = "0x1933E1C", VA = "0x1933E1C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DEC")]
		[Address(RVA = "0x1933F1C", Offset = "0x1933F1C", VA = "0x1933F1C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DED")]
		[Address(RVA = "0x1933F30", Offset = "0x1933F30", VA = "0x1933F30", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B7C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829554", Offset = "0x829554")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038F6")]
		[FieldOffset(Offset = "0x10")]
		internal LockHandler _0024this;

		[Token(Token = "0x40038F7")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40038F8")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40038F9")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000A49")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DF0")]
			[Address(RVA = "0x1934084", Offset = "0x1934084", VA = "0x1934084", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A4A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DF1")]
			[Address(RVA = "0x193408C", Offset = "0x193408C", VA = "0x193408C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DEE")]
		[Address(RVA = "0x19336E8", Offset = "0x19336E8", VA = "0x19336E8")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004DEF")]
		[Address(RVA = "0x1933F94", Offset = "0x1933F94", VA = "0x1933F94", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DF2")]
		[Address(RVA = "0x1934094", Offset = "0x1934094", VA = "0x1934094", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DF3")]
		[Address(RVA = "0x19340A8", Offset = "0x19340A8", VA = "0x19340A8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000D61")]
	[FieldOffset(Offset = "0x18")]
	private Dictionary<SpinPhase, bool> _isPhaseLocked;

	[Token(Token = "0x6000EC3")]
	[Address(RVA = "0x1933598", Offset = "0x1933598", VA = "0x1933598")]
	public LockHandler()
	{
	}

	[Token(Token = "0x6000EC4")]
	[Address(RVA = "0x19335A0", Offset = "0x19335A0", VA = "0x19335A0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000EC5")]
	[Address(RVA = "0x1933608", Offset = "0x1933608", VA = "0x1933608", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6000EC6")]
	[Address(RVA = "0x193367C", Offset = "0x193367C", VA = "0x193367C", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000EC7")]
	[Address(RVA = "0x19336F0", Offset = "0x19336F0", VA = "0x19336F0")]
	public void Unlock(SpinPhase phase)
	{
	}

	[Token(Token = "0x6000EC8")]
	[Address(RVA = "0x1933A78", Offset = "0x1933A78", VA = "0x1933A78")]
	public void Lock(SpinPhase phase)
	{
	}

	[Token(Token = "0x6000EC9")]
	[Address(RVA = "0x1933E00", Offset = "0x1933E00", VA = "0x1933E00")]
	public void SetStopSpinLock(bool locked)
	{
	}

	[Token(Token = "0x6000ECA")]
	[Address(RVA = "0x1933E14", Offset = "0x1933E14", VA = "0x1933E14", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
