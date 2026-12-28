using Il2CppDummyDll;

[Token(Token = "0x200012B")]
public class DPDecreasedCondition : DynamicPaytableCondition
{
	[Token(Token = "0x4000537")]
	[FieldOffset(Offset = "0x38")]
	private long _maxBankAccount;

	[Token(Token = "0x60005DE")]
	[Address(RVA = "0x93095C", Offset = "0x93095C", VA = "0x93095C")]
	public DPDecreasedCondition()
	{
	}

	[Token(Token = "0x60005DF")]
	[Address(RVA = "0x93096C", Offset = "0x93096C", VA = "0x93096C", Slot = "7")]
	public override DynamicRTPInfos.Type GetConditionType()
	{
		return default;
	}

	[Token(Token = "0x60005E0")]
	[Address(RVA = "0x930974", Offset = "0x930974", VA = "0x930974", Slot = "8")]
	protected override void AfterSetConditions()
	{
	}

	[Token(Token = "0x60005E1")]
	[Address(RVA = "0x930AA8", Offset = "0x930AA8", VA = "0x930AA8", Slot = "9")]
	public override bool IsValid()
	{
		return default;
	}
}
