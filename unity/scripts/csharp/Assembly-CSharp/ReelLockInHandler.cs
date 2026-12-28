using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x20002C9")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x82E894", Offset = "0x82E894")]
public class ReelLockInHandler : MonoBehaviour, IStartSpinHandler, IStopSpinHandler, IEnterSectionHandler, IExitSectionHandler, ISpinHandler
{
	[Serializable]
	[Token(Token = "0x20002CA")]
	public class LockInEvent
	{
		[Token(Token = "0x40010A4")]
		[FieldOffset(Offset = "0x10")]
		public string Id;

		[Token(Token = "0x40010A5")]
		[FieldOffset(Offset = "0x18")]
		public UnityEvent OnLockInId;

		[Token(Token = "0x600112E")]
		[Address(RVA = "0xA18464", Offset = "0xA18464", VA = "0xA18464")]
		public LockInEvent()
		{
		}
	}

	[Token(Token = "0x2000BF9")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E918", Offset = "0x82E918")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C1B")]
		[FieldOffset(Offset = "0x10")]
		internal ReelLockInHandler _0024this;

		[Token(Token = "0x4003C1C")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003C1D")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C1E")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000AFD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600505B")]
			[Address(RVA = "0xA18278", Offset = "0xA18278", VA = "0xA18278", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AFE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600505C")]
			[Address(RVA = "0xA18280", Offset = "0xA18280", VA = "0xA18280", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005059")]
		[Address(RVA = "0xA181B8", Offset = "0xA181B8", VA = "0xA181B8")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600505A")]
		[Address(RVA = "0xA1823C", Offset = "0xA1823C", VA = "0xA1823C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600505D")]
		[Address(RVA = "0xA18288", Offset = "0xA18288", VA = "0xA18288", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600505E")]
		[Address(RVA = "0xA1828C", Offset = "0xA1828C", VA = "0xA1828C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BFA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E978", Offset = "0x82E978")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C1F")]
		[FieldOffset(Offset = "0x10")]
		internal ReelLockInHandler _0024this;

		[Token(Token = "0x4003C20")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003C21")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C22")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000AFF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005061")]
			[Address(RVA = "0xA183DC", Offset = "0xA183DC", VA = "0xA183DC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B00")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005062")]
			[Address(RVA = "0xA183E4", Offset = "0xA183E4", VA = "0xA183E4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600505F")]
		[Address(RVA = "0xA1822C", Offset = "0xA1822C", VA = "0xA1822C")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005060")]
		[Address(RVA = "0xA182F0", Offset = "0xA182F0", VA = "0xA182F0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005063")]
		[Address(RVA = "0xA183EC", Offset = "0xA183EC", VA = "0xA183EC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005064")]
		[Address(RVA = "0xA18400", Offset = "0xA18400", VA = "0xA18400", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400109A")]
	[FieldOffset(Offset = "0x18")]
	private Reel[] _reels;

	[Token(Token = "0x400109B")]
	[FieldOffset(Offset = "0x20")]
	private StickySymbolHandler _stickyHandler;

	[Token(Token = "0x400109C")]
	[FieldOffset(Offset = "0x28")]
	private SpinController _spinController;

	[Token(Token = "0x400109D")]
	[FieldOffset(Offset = "0x30")]
	public string LockInTriggerName;

	[Token(Token = "0x400109E")]
	[FieldOffset(Offset = "0x38")]
	public float StopSpinDelay;

	[Token(Token = "0x400109F")]
	[FieldOffset(Offset = "0x3C")]
	public bool LockInOnStop;

	[Token(Token = "0x40010A0")]
	[FieldOffset(Offset = "0x40")]
	public UnityEvent OnLockIn;

	[Token(Token = "0x40010A1")]
	[FieldOffset(Offset = "0x48")]
	public List<LockInEvent> LockInEvents;

	[Token(Token = "0x40010A2")]
	[FieldOffset(Offset = "0x50")]
	private RandomValueSymbolHandler _randomValueSymbolHandler;

	[Token(Token = "0x40010A3")]
	[FieldOffset(Offset = "0x58")]
	private bool _hasLockIn;

	[Token(Token = "0x6001126")]
	[Address(RVA = "0xA178DC", Offset = "0xA178DC", VA = "0xA178DC")]
	public ReelLockInHandler()
	{
	}

	[Token(Token = "0x6001127")]
	[Address(RVA = "0xA1793C", Offset = "0xA1793C", VA = "0xA1793C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001128")]
	[Address(RVA = "0xA179C4", Offset = "0xA179C4", VA = "0xA179C4", Slot = "7")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6001129")]
	[Address(RVA = "0xA17B7C", Offset = "0xA17B7C", VA = "0xA17B7C", Slot = "8")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x600112A")]
	[Address(RVA = "0xA17C88", Offset = "0xA17C88", VA = "0xA17C88")]
	public void LockIn(int reelId)
	{
	}

	[Token(Token = "0x600112B")]
	[Address(RVA = "0xA1814C", Offset = "0xA1814C", VA = "0xA1814C", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x600112C")]
	[Address(RVA = "0xA181C0", Offset = "0xA181C0", VA = "0xA181C0", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x600112D")]
	[Address(RVA = "0xA18234", Offset = "0xA18234", VA = "0xA18234", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
