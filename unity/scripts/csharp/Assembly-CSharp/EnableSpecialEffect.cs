using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000366")]
public class EnableSpecialEffect : SpecialEventEffectBase
{
	[Token(Token = "0x2000367")]
	public enum Targets
	{
		[Token(Token = "0x40014E9")]
		Feature,
		[Token(Token = "0x40014EA")]
		IAP,
		[Token(Token = "0x40014EB")]
		Loyalty,
		[Token(Token = "0x40014EC")]
		Slots,
		[Token(Token = "0x40014ED")]
		MilestonesEvent,
		[Token(Token = "0x40014EE")]
		Skin,
		[Token(Token = "0x40014EF")]
		TournamentEvent,
		[Token(Token = "0x40014F0")]
		ChallengeEvent,
		[Token(Token = "0x40014F1")]
		WatchAndWinEvent,
		[Token(Token = "0x40014F2")]
		MinigameEvent,
		[Token(Token = "0x40014F3")]
		SlotOutOfOrder,
		[Token(Token = "0x40014F4")]
		SweepstakeContestEvent
	}

	[Token(Token = "0x60015E8")]
	[Address(RVA = "0x9385CC", Offset = "0x9385CC", VA = "0x9385CC")]
	public EnableSpecialEffect()
	{
	}

	[Token(Token = "0x60015E9")]
	[Address(RVA = "0x9385D4", Offset = "0x9385D4", VA = "0x9385D4", Slot = "4")]
	protected override void ActivateEffect(string effectId, string target, string value, DateTime startTime, Dictionary<string, string> customData)
	{
	}

	[Token(Token = "0x60015EA")]
	[Address(RVA = "0x938C54", Offset = "0x938C54", VA = "0x938C54", Slot = "5")]
	protected override void DeactivateEffect(string effectId)
	{
	}
}
