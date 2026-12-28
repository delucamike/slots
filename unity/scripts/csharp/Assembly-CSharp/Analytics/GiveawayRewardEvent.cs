using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000573")]
public class GiveawayRewardEvent : BaseRewardEvent
{
	[Token(Token = "0x4001FA5")]
	[FieldOffset(Offset = "0x20")]
	public long CreditsGiveaway;

	[Token(Token = "0x6002076")]
	[Address(RVA = "0x18CBD94", Offset = "0x18CBD94", VA = "0x18CBD94")]
	public GiveawayRewardEvent()
	{
	}

	[Token(Token = "0x6002077")]
	[Address(RVA = "0x18CBD9C", Offset = "0x18CBD9C", VA = "0x18CBD9C", Slot = "4")]
	public override void ParseReward(RewardsData.RewardDefinition reward)
	{
	}
}
