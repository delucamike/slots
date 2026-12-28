using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200036C")]
public class MultiplyValueSpecialEffect : SpecialEventEffectBase
{
	[Token(Token = "0x200036D")]
	public enum Targets
	{
		[Token(Token = "0x40014FF")]
		BonusGames,
		[Token(Token = "0x4001500")]
		BonusWheel,
		[Token(Token = "0x4001501")]
		CharmsFragment,
		[Token(Token = "0x4001502")]
		FreeSpins,
		[Token(Token = "0x4001503")]
		IAP,
		[Token(Token = "0x4001504")]
		Jackpots,
		[Token(Token = "0x4001505")]
		Loyalty,
		[Token(Token = "0x4001506")]
		Payout,
		[Token(Token = "0x4001507")]
		ReturnBonus,
		[Token(Token = "0x4001508")]
		WhatsInTheBox,
		[Token(Token = "0x4001509")]
		XP,
		[Token(Token = "0x400150A")]
		BigWin
	}

	[Token(Token = "0x40014FD")]
	[FieldOffset(Offset = "0x18")]
	private Dictionary<string, float> _activeEvents;

	[Token(Token = "0x60015F1")]
	[Address(RVA = "0xADCD64", Offset = "0xADCD64", VA = "0xADCD64")]
	public MultiplyValueSpecialEffect()
	{
	}

	[Token(Token = "0x60015F2")]
	[Address(RVA = "0xADCDD8", Offset = "0xADCDD8", VA = "0xADCDD8", Slot = "4")]
	protected override void ActivateEffect(string effectId, string target, string value, DateTime startTime, Dictionary<string, string> customData)
	{
	}

	[Token(Token = "0x60015F3")]
	[Address(RVA = "0xADD5A8", Offset = "0xADD5A8", VA = "0xADD5A8", Slot = "5")]
	protected override void DeactivateEffect(string effectId)
	{
	}
}
