using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200036A")]
public class MultiplyOddsSpecialEffect : SpecialEventEffectBase
{
	[Token(Token = "0x200036B")]
	public enum Targets
	{
		[Token(Token = "0x40014F8")]
		BonusGames,
		[Token(Token = "0x40014F9")]
		BonusWheel,
		[Token(Token = "0x40014FA")]
		FreeSpins,
		[Token(Token = "0x40014FB")]
		Jackpots,
		[Token(Token = "0x40014FC")]
		WhatsInTheBox
	}

	[Token(Token = "0x60015EE")]
	[Address(RVA = "0xADC64C", Offset = "0xADC64C", VA = "0xADC64C")]
	public MultiplyOddsSpecialEffect()
	{
	}

	[Token(Token = "0x60015EF")]
	[Address(RVA = "0xADC654", Offset = "0xADC654", VA = "0xADC654", Slot = "4")]
	protected override void ActivateEffect(string effectId, string target, string value, DateTime startTime, Dictionary<string, string> customData)
	{
	}

	[Token(Token = "0x60015F0")]
	[Address(RVA = "0xADC9B8", Offset = "0xADC9B8", VA = "0xADC9B8", Slot = "5")]
	protected override void DeactivateEffect(string effectId)
	{
	}
}
