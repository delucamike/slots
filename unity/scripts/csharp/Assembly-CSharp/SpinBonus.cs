using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000243")]
public class SpinBonus : BonusGame, MinigameAnimSchedulerListener
{
	[Token(Token = "0x2000B66")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828950", Offset = "0x828950")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400387B")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x400387C")]
		[FieldOffset(Offset = "0x18")]
		internal bool _003Cautoplay_003E__0;

		[Token(Token = "0x400387D")]
		[FieldOffset(Offset = "0x1C")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x400387E")]
		[FieldOffset(Offset = "0x20")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x400387F")]
		[FieldOffset(Offset = "0x28")]
		internal ExtraSpinOutcome _003CextraSpinOutcome_003E__2;

		[Token(Token = "0x4003880")]
		[FieldOffset(Offset = "0x30")]
		internal SpinOutcome _003CsingleSpinOutcome_003E__2;

		[Token(Token = "0x4003881")]
		[FieldOffset(Offset = "0x38")]
		internal SpinBonus _0024this;

		[Token(Token = "0x4003882")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4003883")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4003884")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000A25")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D7A")]
			[Address(RVA = "0xA93164", Offset = "0xA93164", VA = "0xA93164", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A26")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D7B")]
			[Address(RVA = "0xA9316C", Offset = "0xA9316C", VA = "0xA9316C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D78")]
		[Address(RVA = "0xA928AC", Offset = "0xA928AC", VA = "0xA928AC")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004D79")]
		[Address(RVA = "0xA92C18", Offset = "0xA92C18", VA = "0xA92C18", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D7C")]
		[Address(RVA = "0xA93174", Offset = "0xA93174", VA = "0xA93174", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D7D")]
		[Address(RVA = "0xA93188", Offset = "0xA93188", VA = "0xA93188", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B67")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8289B0", Offset = "0x8289B0")]
	private sealed class _003CPlayAnimBeforeNextSpin_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003885")]
		[FieldOffset(Offset = "0x10")]
		internal bool autoPlay;

		[Token(Token = "0x4003886")]
		[FieldOffset(Offset = "0x18")]
		internal SpinBonus _0024this;

		[Token(Token = "0x4003887")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003888")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003889")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A27")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D80")]
			[Address(RVA = "0xA93308", Offset = "0xA93308", VA = "0xA93308", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A28")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D81")]
			[Address(RVA = "0xA93310", Offset = "0xA93310", VA = "0xA93310", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D7E")]
		[Address(RVA = "0xA92948", Offset = "0xA92948", VA = "0xA92948")]
		[DebuggerHidden]
		public _003CPlayAnimBeforeNextSpin_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004D7F")]
		[Address(RVA = "0xA931EC", Offset = "0xA931EC", VA = "0xA931EC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D82")]
		[Address(RVA = "0xA93318", Offset = "0xA93318", VA = "0xA93318", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D83")]
		[Address(RVA = "0xA9332C", Offset = "0xA9332C", VA = "0xA9332C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828A10", Offset = "0x828A10")]
	private sealed class _003CcheckForUpgrade_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400388A")]
		[FieldOffset(Offset = "0x10")]
		internal SpinController controller;

		[Token(Token = "0x400388B")]
		[FieldOffset(Offset = "0x18")]
		internal SlotUpgradeHandler _003CslotUpgrader_003E__1;

		[Token(Token = "0x400388C")]
		[FieldOffset(Offset = "0x20")]
		internal SpinBonus _0024this;

		[Token(Token = "0x400388D")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400388E")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400388F")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000A29")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D86")]
			[Address(RVA = "0xA92B90", Offset = "0xA92B90", VA = "0xA92B90", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A2A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D87")]
			[Address(RVA = "0xA92B98", Offset = "0xA92B98", VA = "0xA92B98", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D84")]
		[Address(RVA = "0xA929DC", Offset = "0xA929DC", VA = "0xA929DC")]
		[DebuggerHidden]
		public _003CcheckForUpgrade_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004D85")]
		[Address(RVA = "0xA929EC", Offset = "0xA929EC", VA = "0xA929EC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D88")]
		[Address(RVA = "0xA92BA0", Offset = "0xA92BA0", VA = "0xA92BA0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D89")]
		[Address(RVA = "0xA92BB4", Offset = "0xA92BB4", VA = "0xA92BB4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000CD0")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private SpinController _spinController;

	[Token(Token = "0x4000CD1")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private GRWTSpinStatusSerializer _statusSerializer;

	[Token(Token = "0x4000CD2")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private float _endGameDelay;

	[Token(Token = "0x4000CD3")]
	[FieldOffset(Offset = "0xA4")]
	[SerializeField]
	private int _spinAmount;

	[Token(Token = "0x4000CD4")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private string _selectorOutAnimEvent;

	[Token(Token = "0x4000CD5")]
	[FieldOffset(Offset = "0xB0")]
	private MinigameAnimScheduler _animScheduler;

	[Token(Token = "0x4000CD6")]
	[FieldOffset(Offset = "0xB8")]
	private int _remainingSpin;

	[Token(Token = "0x4000CD7")]
	[FieldOffset(Offset = "0xC0")]
	private GameObject _endGameNotification;

	[Token(Token = "0x6000E49")]
	[Address(RVA = "0xA9270C", Offset = "0xA9270C", VA = "0xA9270C")]
	public SpinBonus()
	{
	}

	[Token(Token = "0x6000E4A")]
	[Address(RVA = "0xA92770", Offset = "0xA92770", VA = "0xA92770")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000E4B")]
	[Address(RVA = "0xA9280C", Offset = "0xA9280C", VA = "0xA9280C", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000E4C")]
	[Address(RVA = "0xA928B4", Offset = "0xA928B4", VA = "0xA928B4")]
	[DebuggerHidden]
	private IEnumerator PlayAnimBeforeNextSpin(bool autoPlay)
	{
		return null;
	}

	[Token(Token = "0x6000E4D")]
	[Address(RVA = "0xA92950", Offset = "0xA92950", VA = "0xA92950")]
	[DebuggerHidden]
	private IEnumerator checkForUpgrade(SpinController controller)
	{
		return null;
	}

	[Token(Token = "0x6000E4E")]
	[Address(RVA = "0xA929E4", Offset = "0xA929E4", VA = "0xA929E4", Slot = "8")]
	public void ReceiveAnimationScheduler(MinigameAnimScheduler animScheduler)
	{
	}
}
