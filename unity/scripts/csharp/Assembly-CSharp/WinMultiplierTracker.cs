using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003B6")]
public class WinMultiplierTracker : SlotParentTracker
{
	[Token(Token = "0x20003B7")]
	public enum WinMultiplierSpecifier
	{
		[Token(Token = "0x4001632")]
		FreeSpins,
		[Token(Token = "0x4001633")]
		BonusGames,
		[Token(Token = "0x4001634")]
		Slots
	}

	[Token(Token = "0x400162B")]
	[FieldOffset(Offset = "0x10")]
	private MetaFeature[] _metaFeatures;

	[Token(Token = "0x400162C")]
	[FieldOffset(Offset = "0x18")]
	private BonusGame[] _bonusGames;

	[Token(Token = "0x400162D")]
	[FieldOffset(Offset = "0x20")]
	private BigWinController[] _bigWinCont;

	[Token(Token = "0x400162E")]
	[FieldOffset(Offset = "0x28")]
	private WinMultiplierSpecifier _currentSection;

	[Token(Token = "0x400162F")]
	[FieldOffset(Offset = "0x30")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4001630")]
	[FieldOffset(Offset = "0x38")]
	private string _currentSlot;

	[Token(Token = "0x17000271")]
	protected override List<Dictionary<string, TrackerProgression>> TrackerProgressions
	{
		[Token(Token = "0x6001798")]
		[Address(RVA = "0x9EA198", Offset = "0x9EA198", VA = "0x9EA198", Slot = "4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001799")]
		[Address(RVA = "0x9EA1F8", Offset = "0x9EA1F8", VA = "0x9EA1F8", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x6001797")]
	[Address(RVA = "0x9EA190", Offset = "0x9EA190", VA = "0x9EA190")]
	public WinMultiplierTracker()
	{
	}

	[Token(Token = "0x600179A")]
	[Address(RVA = "0x9EA25C", Offset = "0x9EA25C", VA = "0x9EA25C", Slot = "7")]
	protected override void SetDirty()
	{
	}

	[Token(Token = "0x600179B")]
	[Address(RVA = "0x9EA2C0", Offset = "0x9EA2C0", VA = "0x9EA2C0", Slot = "12")]
	protected override Type GetEnumType()
	{
		return null;
	}

	[Token(Token = "0x600179C")]
	[Address(RVA = "0x9EA334", Offset = "0x9EA334", VA = "0x9EA334", Slot = "13")]
	protected override void SetListeners(GameObject container)
	{
	}

	[Token(Token = "0x600179D")]
	[Address(RVA = "0x9EA7C0", Offset = "0x9EA7C0", VA = "0x9EA7C0", Slot = "9")]
	public override void DisableTracker()
	{
	}

	[Token(Token = "0x600179E")]
	[Address(RVA = "0x9EAC60", Offset = "0x9EAC60", VA = "0x9EAC60")]
	private void OnBonusOutcome(BonusGameOutcome bonusOutcome)
	{
	}

	[Token(Token = "0x600179F")]
	[Address(RVA = "0x9EADA4", Offset = "0x9EADA4", VA = "0x9EADA4")]
	private void OnMetaOutcome(MetaFeature.MetaFeatureOutcome metaOutcome)
	{
	}

	[Token(Token = "0x60017A0")]
	[Address(RVA = "0x9EAD40", Offset = "0x9EAD40", VA = "0x9EAD40")]
	private void OnResultMultiple(int multiplier)
	{
	}

	[Token(Token = "0x60017A1")]
	[Address(RVA = "0x9EAE84", Offset = "0x9EAE84", VA = "0x9EAE84")]
	private void OnTriggerBonus(BonusGame bonusRef)
	{
	}

	[Token(Token = "0x60017A2")]
	[Address(RVA = "0x9EAF1C", Offset = "0x9EAF1C", VA = "0x9EAF1C")]
	private void OnSpinStart(string currentSlot)
	{
	}
}
