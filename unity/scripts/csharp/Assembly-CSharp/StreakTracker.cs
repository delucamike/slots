using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003A7")]
public class StreakTracker : SlotParentTracker
{
	[Token(Token = "0x20003A8")]
	public enum StreakSpecifier
	{
		[Token(Token = "0x40015F8")]
		HardLose,
		[Token(Token = "0x40015F9")]
		HardWin,
		[Token(Token = "0x40015FA")]
		Lose,
		[Token(Token = "0x40015FB")]
		Win
	}

	[Token(Token = "0x40015F4")]
	[FieldOffset(Offset = "0x10")]
	private long _initialBet;

	[Token(Token = "0x40015F5")]
	[FieldOffset(Offset = "0x18")]
	private long _currentWinnings;

	[Token(Token = "0x40015F6")]
	[FieldOffset(Offset = "0x20")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x17000266")]
	protected override List<Dictionary<string, TrackerProgression>> TrackerProgressions
	{
		[Token(Token = "0x6001744")]
		[Address(RVA = "0xA3E780", Offset = "0xA3E780", VA = "0xA3E780", Slot = "4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001745")]
		[Address(RVA = "0xA3E7E0", Offset = "0xA3E7E0", VA = "0xA3E7E0", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x6001743")]
	[Address(RVA = "0xA3E778", Offset = "0xA3E778", VA = "0xA3E778")]
	public StreakTracker()
	{
	}

	[Token(Token = "0x6001746")]
	[Address(RVA = "0xA3E844", Offset = "0xA3E844", VA = "0xA3E844", Slot = "7")]
	protected override void SetDirty()
	{
	}

	[Token(Token = "0x6001747")]
	[Address(RVA = "0xA3E8A8", Offset = "0xA3E8A8", VA = "0xA3E8A8", Slot = "12")]
	protected override Type GetEnumType()
	{
		return null;
	}

	[Token(Token = "0x6001748")]
	[Address(RVA = "0xA3E91C", Offset = "0xA3E91C", VA = "0xA3E91C", Slot = "13")]
	protected override void SetListeners(GameObject container)
	{
	}

	[Token(Token = "0x6001749")]
	[Address(RVA = "0xA3EA98", Offset = "0xA3EA98", VA = "0xA3EA98")]
	private void OnSlotGain(long amount)
	{
	}

	[Token(Token = "0x600174A")]
	[Address(RVA = "0xA3EAA8", Offset = "0xA3EAA8", VA = "0xA3EAA8")]
	private void OnSlotSpend(long amount)
	{
	}

	[Token(Token = "0x600174B")]
	[Address(RVA = "0xA3EAB0", Offset = "0xA3EAB0", VA = "0xA3EAB0")]
	private void OnSpinEnd(SpinSequenceOutcome outcome)
	{
	}

	[Token(Token = "0x600174C")]
	[Address(RVA = "0xA3EBF0", Offset = "0xA3EBF0", VA = "0xA3EBF0", Slot = "9")]
	public override void DisableTracker()
	{
	}
}
