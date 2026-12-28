using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200034A")]
public class LoopedWinPatternHandler : MonoBehaviour, IStartSpinHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000CB1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834D78", Offset = "0x834D78")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F45")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003F46")]
		[FieldOffset(Offset = "0x18")]
		internal LoopedWinPatternHandler _0024this;

		[Token(Token = "0x4003F47")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003F48")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F49")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000BD7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005396")]
			[Address(RVA = "0x1937934", Offset = "0x1937934", VA = "0x1937934", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BD8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005397")]
			[Address(RVA = "0x193793C", Offset = "0x193793C", VA = "0x193793C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005394")]
		[Address(RVA = "0x19376F4", Offset = "0x19376F4", VA = "0x19376F4")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005395")]
		[Address(RVA = "0x1937880", Offset = "0x1937880", VA = "0x1937880", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005398")]
		[Address(RVA = "0x1937944", Offset = "0x1937944", VA = "0x1937944", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005399")]
		[Address(RVA = "0x1937948", Offset = "0x1937948", VA = "0x1937948", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CB2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834DD8", Offset = "0x834DD8")]
	private sealed class _003CShowPatternLoop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F4A")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003F4B")]
		[FieldOffset(Offset = "0x18")]
		internal LoopedWinPatternHandler _0024this;

		[Token(Token = "0x4003F4C")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003F4D")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F4E")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000BD9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600539C")]
			[Address(RVA = "0x1937B90", Offset = "0x1937B90", VA = "0x1937B90", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BDA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600539D")]
			[Address(RVA = "0x1937B98", Offset = "0x1937B98", VA = "0x1937B98", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600539A")]
		[Address(RVA = "0x1937870", Offset = "0x1937870", VA = "0x1937870")]
		[DebuggerHidden]
		public _003CShowPatternLoop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600539B")]
		[Address(RVA = "0x19379AC", Offset = "0x19379AC", VA = "0x19379AC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600539E")]
		[Address(RVA = "0x1937BA0", Offset = "0x1937BA0", VA = "0x1937BA0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600539F")]
		[Address(RVA = "0x1937BB4", Offset = "0x1937BB4", VA = "0x1937BB4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40013FB")]
	[FieldOffset(Offset = "0x18")]
	public UnityEvent OnLoopFinished;

	[Token(Token = "0x40013FC")]
	[FieldOffset(Offset = "0x20")]
	public bool ShowLoopNow;

	[Token(Token = "0x40013FD")]
	[FieldOffset(Offset = "0x28")]
	private SpinController _spinController;

	[Token(Token = "0x40013FE")]
	[FieldOffset(Offset = "0x30")]
	private ReelsWinPattern _reelsWinLines;

	[Token(Token = "0x40013FF")]
	[FieldOffset(Offset = "0x38")]
	private bool _isShowingWinlineLoop;

	[Token(Token = "0x4001400")]
	[FieldOffset(Offset = "0x40")]
	private SpinOutcome _currentOutcome;

	[Token(Token = "0x60014EE")]
	[Address(RVA = "0x19374C0", Offset = "0x19374C0", VA = "0x19374C0")]
	public LoopedWinPatternHandler()
	{
	}

	[Token(Token = "0x60014EF")]
	[Address(RVA = "0x19374D0", Offset = "0x19374D0", VA = "0x19374D0")]
	private void Awake()
	{
	}

	[Token(Token = "0x60014F0")]
	[Address(RVA = "0x193758C", Offset = "0x193758C", VA = "0x193758C", Slot = "4")]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x60014F1")]
	[Address(RVA = "0x1937668", Offset = "0x1937668", VA = "0x1937668", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x60014F2")]
	[Address(RVA = "0x19376FC", Offset = "0x19376FC", VA = "0x19376FC")]
	public void ShowLoop()
	{
	}

	[Token(Token = "0x60014F3")]
	[Address(RVA = "0x19377E4", Offset = "0x19377E4", VA = "0x19377E4")]
	[DebuggerHidden]
	private IEnumerator ShowPatternLoop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x60014F4")]
	[Address(RVA = "0x1937878", Offset = "0x1937878", VA = "0x1937878", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
