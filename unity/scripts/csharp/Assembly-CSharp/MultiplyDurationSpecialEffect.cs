using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000368")]
public class MultiplyDurationSpecialEffect : SpecialEventEffectBase
{
	[Token(Token = "0x2000369")]
	public enum Targets
	{
		[Token(Token = "0x40014F6")]
		ReturnBonus
	}

	[Token(Token = "0x60015EB")]
	[Address(RVA = "0xADC3DC", Offset = "0xADC3DC", VA = "0xADC3DC")]
	public MultiplyDurationSpecialEffect()
	{
	}

	[Token(Token = "0x60015EC")]
	[Address(RVA = "0xADC3E4", Offset = "0xADC3E4", VA = "0xADC3E4", Slot = "4")]
	protected override void ActivateEffect(string effectId, string target, string value, DateTime startTime, Dictionary<string, string> customData)
	{
	}

	[Token(Token = "0x60015ED")]
	[Address(RVA = "0xADC4F4", Offset = "0xADC4F4", VA = "0xADC4F4", Slot = "5")]
	protected override void DeactivateEffect(string effectId)
	{
	}
}
