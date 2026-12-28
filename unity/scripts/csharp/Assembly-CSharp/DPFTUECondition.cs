using Il2CppDummyDll;

[Token(Token = "0x2000129")]
public class DPFTUECondition : DynamicPaytableCondition
{
	[Token(Token = "0x4000535")]
	[FieldOffset(Offset = "0x38")]
	private int _levelRequirement;

	[Token(Token = "0x60005D6")]
	[Address(RVA = "0x930BCC", Offset = "0x930BCC", VA = "0x930BCC")]
	public DPFTUECondition()
	{
	}

	[Token(Token = "0x60005D7")]
	[Address(RVA = "0x930BD4", Offset = "0x930BD4", VA = "0x930BD4", Slot = "7")]
	public override DynamicRTPInfos.Type GetConditionType()
	{
		return default;
	}

	[Token(Token = "0x60005D8")]
	[Address(RVA = "0x930BDC", Offset = "0x930BDC", VA = "0x930BDC", Slot = "8")]
	protected override void AfterSetConditions()
	{
	}

	[Token(Token = "0x60005D9")]
	[Address(RVA = "0x930D10", Offset = "0x930D10", VA = "0x930D10", Slot = "9")]
	public override bool IsValid()
	{
		return default;
	}
}
