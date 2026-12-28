using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200036E")]
public class OutOfOrderSpecialEffect : SpecialEventEffectBase
{
	[Token(Token = "0x200036F")]
	public enum Targets
	{
		[Token(Token = "0x400150D")]
		Slots
	}

	[Token(Token = "0x400150B")]
	private const string _kSlotIdParameter = "slotID";

	[Token(Token = "0x60015F4")]
	[Address(RVA = "0x18637EC", Offset = "0x18637EC", VA = "0x18637EC")]
	public OutOfOrderSpecialEffect()
	{
	}

	[Token(Token = "0x60015F5")]
	[Address(RVA = "0x18637F4", Offset = "0x18637F4", VA = "0x18637F4", Slot = "6")]
	public override void FillCustomValue(SpecialEvent specialEvent, Dictionary<string, string> customValue)
	{
	}

	[Token(Token = "0x60015F6")]
	[Address(RVA = "0x1863910", Offset = "0x1863910", VA = "0x1863910", Slot = "4")]
	protected override void ActivateEffect(string effectId, string target, string value, DateTime startTime, Dictionary<string, string> customData)
	{
	}

	[Token(Token = "0x60015F7")]
	[Address(RVA = "0x1863B4C", Offset = "0x1863B4C", VA = "0x1863B4C", Slot = "5")]
	protected override void DeactivateEffect(string effectId)
	{
	}
}
