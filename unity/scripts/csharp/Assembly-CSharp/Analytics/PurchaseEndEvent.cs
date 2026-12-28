using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000581")]
public class PurchaseEndEvent : BaseRewardEvent
{
	[Token(Token = "0x4001FF2")]
	[FieldOffset(Offset = "0x20")]
	public bool IsPaying;

	[Token(Token = "0x4001FF3")]
	[FieldOffset(Offset = "0x28")]
	public string ProductID;

	[Token(Token = "0x4001FF4")]
	[FieldOffset(Offset = "0x30")]
	public long CreditsPaid;

	[Token(Token = "0x4001FF5")]
	[FieldOffset(Offset = "0x38")]
	public long CreditsIAP;

	[Token(Token = "0x4001FF6")]
	[FieldOffset(Offset = "0x40")]
	public int RealCurrencyAmount;

	[Token(Token = "0x4001FF7")]
	[FieldOffset(Offset = "0x48")]
	public string RealCurrencyType;

	[Token(Token = "0x4001FF8")]
	[FieldOffset(Offset = "0x50")]
	public string TransactionID;

	[Token(Token = "0x600208B")]
	[Address(RVA = "0x18CCC64", Offset = "0x18CCC64", VA = "0x18CCC64")]
	public PurchaseEndEvent()
	{
	}

	[Token(Token = "0x600208C")]
	[Address(RVA = "0x18CCC6C", Offset = "0x18CCC6C", VA = "0x18CCC6C", Slot = "4")]
	public override void ParseReward(RewardsData.RewardDefinition reward)
	{
	}
}
