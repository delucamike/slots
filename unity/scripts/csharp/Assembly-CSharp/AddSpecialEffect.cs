using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000364")]
public class AddSpecialEffect : SpecialEventEffectBase
{
	[Token(Token = "0x2000365")]
	public enum Targets
	{
		[Token(Token = "0x40014E6")]
		WildBurst,
		[Token(Token = "0x40014E7")]
		WildReels
	}

	[Token(Token = "0x60015E5")]
	[Address(RVA = "0x1977814", Offset = "0x1977814", VA = "0x1977814")]
	public AddSpecialEffect()
	{
	}

	[Token(Token = "0x60015E6")]
	[Address(RVA = "0x197781C", Offset = "0x197781C", VA = "0x197781C", Slot = "4")]
	protected override void ActivateEffect(string effectId, string target, string value, DateTime startTime, Dictionary<string, string> customData)
	{
	}

	[Token(Token = "0x60015E7")]
	[Address(RVA = "0x19779D4", Offset = "0x19779D4", VA = "0x19779D4", Slot = "5")]
	protected override void DeactivateEffect(string effectId)
	{
	}
}
