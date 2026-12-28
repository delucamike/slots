using Il2CppDummyDll;

[Token(Token = "0x200012C")]
public class DPPromoCondition : DynamicPaytableCondition
{
	[Token(Token = "0x4000538")]
	[FieldOffset(Offset = "0x38")]
	private string _slotId;

	[Token(Token = "0x4000539")]
	[FieldOffset(Offset = "0x40")]
	private string _promotionEnumString;

	[Token(Token = "0x60005E2")]
	[Address(RVA = "0x930F48", Offset = "0x930F48", VA = "0x930F48")]
	public DPPromoCondition()
	{
	}

	[Token(Token = "0x60005E3")]
	[Address(RVA = "0x930FFC", Offset = "0x930FFC", VA = "0x930FFC", Slot = "7")]
	public override DynamicRTPInfos.Type GetConditionType()
	{
		return default;
	}

	[Token(Token = "0x60005E4")]
	[Address(RVA = "0x931004", Offset = "0x931004", VA = "0x931004", Slot = "8")]
	protected override void AfterSetConditions()
	{
	}

	[Token(Token = "0x60005E5")]
	[Address(RVA = "0x9310E0", Offset = "0x9310E0", VA = "0x9310E0", Slot = "9")]
	public override bool IsValid()
	{
		return default;
	}
}
