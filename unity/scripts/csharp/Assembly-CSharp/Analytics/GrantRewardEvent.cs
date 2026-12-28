using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000571")]
public class GrantRewardEvent : BaseRewardEvent
{
	[Token(Token = "0x4001F9D")]
	[FieldOffset(Offset = "0x20")]
	public long CreditsFree;

	[Token(Token = "0x4001F9E")]
	[FieldOffset(Offset = "0x28")]
	public long LoyaltyPoints;

	[Token(Token = "0x4001F9F")]
	[FieldOffset(Offset = "0x30")]
	public long EllenPointsReward;

	[Token(Token = "0x4001FA0")]
	[FieldOffset(Offset = "0x38")]
	public long EllenPointsBalance;

	[Token(Token = "0x4001FA1")]
	[FieldOffset(Offset = "0x40")]
	public long EllenPointsMax;

	[Token(Token = "0x4001FA2")]
	[FieldOffset(Offset = "0x48")]
	public long CreditsPaid;

	[Token(Token = "0x4001FA3")]
	[FieldOffset(Offset = "0x50")]
	public string RewardName;

	[Token(Token = "0x6002072")]
	[Address(RVA = "0x18CBDCC", Offset = "0x18CBDCC", VA = "0x18CBDCC")]
	public GrantRewardEvent(string rewardName = "")
	{
	}

	[Token(Token = "0x6002073")]
	[Address(RVA = "0x18CBDF8", Offset = "0x18CBDF8", VA = "0x18CBDF8", Slot = "4")]
	public override void ParseReward(RewardsData.RewardDefinition reward)
	{
	}
}
