using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000375")]
public class SinkSpecialEffect : SpecialEventEffectBase
{
	[Token(Token = "0x2000376")]
	public enum Targets
	{
		[Token(Token = "0x400151D")]
		MetaFeatures,
		[Token(Token = "0x400151E")]
		Slots
	}

	[Token(Token = "0x2000377")]
	public enum SinkMetaFeatures
	{
		[Token(Token = "0x4001520")]
		WheelOfRiches,
		[Token(Token = "0x4001521")]
		MultiJackpot,
		[Token(Token = "0x4001522")]
		WhatsInTheBox
	}

	[Token(Token = "0x400151B")]
	[FieldOffset(Offset = "0x18")]
	private List<Dictionary<string, int>> _activeEvents;

	[Token(Token = "0x6001605")]
	[Address(RVA = "0x1880574", Offset = "0x1880574", VA = "0x1880574")]
	public SinkSpecialEffect()
	{
	}

	[Token(Token = "0x6001606")]
	[Address(RVA = "0x18806E4", Offset = "0x18806E4", VA = "0x18806E4")]
	public bool IsSlotSunk(string slotId)
	{
		return default;
	}

	[Token(Token = "0x6001607")]
	[Address(RVA = "0x1880774", Offset = "0x1880774", VA = "0x1880774")]
	public bool IsMegaFeatureSunk(string feature)
	{
		return default;
	}

	[Token(Token = "0x6001608")]
	[Address(RVA = "0x1880804", Offset = "0x1880804", VA = "0x1880804", Slot = "4")]
	protected override void ActivateEffect(string effectId, string target, string value, DateTime startTime, Dictionary<string, string> customData)
	{
	}

	[Token(Token = "0x6001609")]
	[Address(RVA = "0x1880978", Offset = "0x1880978", VA = "0x1880978", Slot = "5")]
	protected override void DeactivateEffect(string effectId)
	{
	}
}
