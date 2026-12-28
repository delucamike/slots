using Il2CppDummyDll;

[Token(Token = "0x200012D")]
public class DPSinkCondition : DynamicPaytableCondition
{
	[Token(Token = "0x400053A")]
	[FieldOffset(Offset = "0x38")]
	private string _slotId;

	[Token(Token = "0x400053B")]
	[FieldOffset(Offset = "0x40")]
	private string _sinkEnumString;

	[Token(Token = "0x60005E6")]
	[Address(RVA = "0x9312D8", Offset = "0x9312D8", VA = "0x9312D8")]
	public DPSinkCondition()
	{
	}

	[Token(Token = "0x60005E7")]
	[Address(RVA = "0x93138C", Offset = "0x93138C", VA = "0x93138C", Slot = "7")]
	public override DynamicRTPInfos.Type GetConditionType()
	{
		return default;
	}

	[Token(Token = "0x60005E8")]
	[Address(RVA = "0x931394", Offset = "0x931394", VA = "0x931394", Slot = "8")]
	protected override void AfterSetConditions()
	{
	}

	[Token(Token = "0x60005E9")]
	[Address(RVA = "0x931470", Offset = "0x931470", VA = "0x931470", Slot = "9")]
	public override bool IsValid()
	{
		return default;
	}
}
