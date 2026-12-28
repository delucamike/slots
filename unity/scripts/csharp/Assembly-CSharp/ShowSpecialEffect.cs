using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000373")]
public class ShowSpecialEffect : SpecialEventEffectBase
{
	[Token(Token = "0x2000374")]
	public enum Targets
	{
		[Token(Token = "0x400151A")]
		IAP
	}

	[Token(Token = "0x4001518")]
	[FieldOffset(Offset = "0x18")]
	public Dictionary<string, string> ActiveShowEffects;

	[Token(Token = "0x6001601")]
	[Address(RVA = "0x187FCB0", Offset = "0x187FCB0", VA = "0x187FCB0")]
	public ShowSpecialEffect()
	{
	}

	[Token(Token = "0x6001602")]
	[Address(RVA = "0x187FD20", Offset = "0x187FD20", VA = "0x187FD20")]
	public string GetEffectFromValue(string value)
	{
		return null;
	}

	[Token(Token = "0x6001603")]
	[Address(RVA = "0x187FDC0", Offset = "0x187FDC0", VA = "0x187FDC0", Slot = "4")]
	protected override void ActivateEffect(string effectId, string target, string value, DateTime startTime, Dictionary<string, string> customData)
	{
	}

	[Token(Token = "0x6001604")]
	[Address(RVA = "0x187FF78", Offset = "0x187FF78", VA = "0x187FF78", Slot = "5")]
	protected override void DeactivateEffect(string effectId)
	{
	}
}
