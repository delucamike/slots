using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000570")]
public abstract class BaseRewardEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F9B")]
	[FieldOffset(Offset = "0x10")]
	public long BalanceCurrent;

	[Token(Token = "0x4001F9C")]
	[FieldOffset(Offset = "0x18")]
	public long BalancePremium;

	[Token(Token = "0x600206F")]
	[Address(RVA = "0x18CA3C0", Offset = "0x18CA3C0", VA = "0x18CA3C0")]
	protected BaseRewardEvent()
	{
	}

	[Token(Token = "0x6002070")]
	[Address(RVA = "0x18CA7B4", Offset = "0x18CA7B4", VA = "0x18CA7B4")]
	public void PrepareEvent(RewardsData.RewardDefinition reward)
	{
	}

	[Token(Token = "0x6002071")]
	public abstract void ParseReward(RewardsData.RewardDefinition reward);
}
