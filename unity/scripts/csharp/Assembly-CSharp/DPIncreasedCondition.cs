using Il2CppDummyDll;

[Token(Token = "0x200012A")]
public class DPIncreasedCondition : DynamicPaytableCondition
{
	[Token(Token = "0x4000536")]
	[FieldOffset(Offset = "0x38")]
	private long _lostSpins;

	[Token(Token = "0x60005DA")]
	[Address(RVA = "0x930D90", Offset = "0x930D90", VA = "0x930D90")]
	public DPIncreasedCondition()
	{
	}

	[Token(Token = "0x60005DB")]
	[Address(RVA = "0x930D98", Offset = "0x930D98", VA = "0x930D98", Slot = "7")]
	public override DynamicRTPInfos.Type GetConditionType()
	{
		return default;
	}

	[Token(Token = "0x60005DC")]
	[Address(RVA = "0x930DA0", Offset = "0x930DA0", VA = "0x930DA0", Slot = "8")]
	protected override void AfterSetConditions()
	{
	}

	[Token(Token = "0x60005DD")]
	[Address(RVA = "0x930ED4", Offset = "0x930ED4", VA = "0x930ED4", Slot = "9")]
	public override bool IsValid()
	{
		return default;
	}
}
