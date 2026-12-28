using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003B3")]
public class TriggerTracker : SlotParentTracker
{
	[Token(Token = "0x20003B4")]
	public enum TriggerSpecifier
	{
		[Token(Token = "0x4001626")]
		BonusGames,
		[Token(Token = "0x4001627")]
		FreeSpins,
		[Token(Token = "0x4001628")]
		Wheel,
		[Token(Token = "0x4001629")]
		Jackpot,
		[Token(Token = "0x400162A")]
		Box
	}

	[Token(Token = "0x4001623")]
	[FieldOffset(Offset = "0x10")]
	private List<BonusGame> _bonusGames;

	[Token(Token = "0x4001624")]
	[FieldOffset(Offset = "0x18")]
	private List<MetaFeature> _metaFeatures;

	[Token(Token = "0x17000270")]
	protected override List<Dictionary<string, TrackerProgression>> TrackerProgressions
	{
		[Token(Token = "0x600178E")]
		[Address(RVA = "0x8D64F0", Offset = "0x8D64F0", VA = "0x8D64F0", Slot = "4")]
		get
		{
			return null;
		}
		[Token(Token = "0x600178F")]
		[Address(RVA = "0x8D6550", Offset = "0x8D6550", VA = "0x8D6550", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x600178D")]
	[Address(RVA = "0x8D28A8", Offset = "0x8D28A8", VA = "0x8D28A8")]
	public TriggerTracker()
	{
	}

	[Token(Token = "0x6001790")]
	[Address(RVA = "0x8D65B4", Offset = "0x8D65B4", VA = "0x8D65B4", Slot = "7")]
	protected override void SetDirty()
	{
	}

	[Token(Token = "0x6001791")]
	[Address(RVA = "0x8D6618", Offset = "0x8D6618", VA = "0x8D6618", Slot = "12")]
	protected override Type GetEnumType()
	{
		return null;
	}

	[Token(Token = "0x6001792")]
	[Address(RVA = "0x8D668C", Offset = "0x8D668C", VA = "0x8D668C", Slot = "13")]
	protected override void SetListeners(GameObject container)
	{
	}

	[Token(Token = "0x6001793")]
	[Address(RVA = "0x8D6978", Offset = "0x8D6978", VA = "0x8D6978", Slot = "9")]
	public override void DisableTracker()
	{
	}

	[Token(Token = "0x6001794")]
	[Address(RVA = "0x8D6B20", Offset = "0x8D6B20", VA = "0x8D6B20")]
	private void OnTriggerBonus(BonusGame bonusRef)
	{
	}

	[Token(Token = "0x6001795")]
	[Address(RVA = "0x8D6C78", Offset = "0x8D6C78", VA = "0x8D6C78")]
	private void OnTriggerMeta(MetaFeature metaFeature)
	{
	}
}
