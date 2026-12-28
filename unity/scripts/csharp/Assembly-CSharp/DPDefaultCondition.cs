using Il2CppDummyDll;

[Token(Token = "0x2000127")]
public class DPDefaultCondition : DynamicPaytableCondition
{
	[Token(Token = "0x60005D0")]
	[Address(RVA = "0x930B40", Offset = "0x930B40", VA = "0x930B40")]
	public DPDefaultCondition()
	{
	}

	[Token(Token = "0x60005D1")]
	[Address(RVA = "0x930B48", Offset = "0x930B48", VA = "0x930B48", Slot = "7")]
	public override DynamicRTPInfos.Type GetConditionType()
	{
		return default;
	}

	[Token(Token = "0x60005D2")]
	[Address(RVA = "0x930B50", Offset = "0x930B50", VA = "0x930B50", Slot = "9")]
	public override bool IsValid()
	{
		return default;
	}
}
