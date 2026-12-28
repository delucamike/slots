using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200057E")]
public class PiggyBankEvent : BaseRewardEvent
{
	[Token(Token = "0x4001FE2")]
	[FieldOffset(Offset = "0x20")]
	public float PiggyWaitTime;

	[Token(Token = "0x4001FE3")]
	[FieldOffset(Offset = "0x28")]
	public long CreditsPiggyBank;

	[Token(Token = "0x6002086")]
	[Address(RVA = "0x18CC9B0", Offset = "0x18CC9B0", VA = "0x18CC9B0")]
	public PiggyBankEvent(float waitTime)
	{
	}

	[Token(Token = "0x6002087")]
	[Address(RVA = "0x18CC9E4", Offset = "0x18CC9E4", VA = "0x18CC9E4", Slot = "4")]
	public override void ParseReward(RewardsData.RewardDefinition reward)
	{
	}
}
