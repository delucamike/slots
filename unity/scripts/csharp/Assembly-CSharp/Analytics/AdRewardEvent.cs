using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000572")]
public class AdRewardEvent : BaseRewardEvent
{
	[Token(Token = "0x4001FA4")]
	[FieldOffset(Offset = "0x20")]
	public long CreditsAd;

	[Token(Token = "0x6002074")]
	[Address(RVA = "0x18CA3B8", Offset = "0x18CA3B8", VA = "0x18CA3B8")]
	public AdRewardEvent()
	{
	}

	[Token(Token = "0x6002075")]
	[Address(RVA = "0x18CA3C8", Offset = "0x18CA3C8", VA = "0x18CA3C8", Slot = "4")]
	public override void ParseReward(RewardsData.RewardDefinition reward)
	{
	}
}
