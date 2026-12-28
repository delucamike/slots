using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000576")]
public class PlayerLevelEvent : BaseRewardEvent
{
	[Token(Token = "0x4001FB0")]
	[FieldOffset(Offset = "0x20")]
	public int UserLevel;

	[Token(Token = "0x4001FB1")]
	[FieldOffset(Offset = "0x28")]
	public string BetSessionID;

	[Token(Token = "0x4001FB2")]
	[FieldOffset(Offset = "0x30")]
	public string Location;

	[Token(Token = "0x4001FB3")]
	[FieldOffset(Offset = "0x38")]
	public long CreditsLevelUp;

	[Token(Token = "0x4001FB4")]
	[FieldOffset(Offset = "0x40")]
	public long LoyaltyPoints;

	[Token(Token = "0x4001FB5")]
	[FieldOffset(Offset = "0x48")]
	public long LoyaltyLevel;

	[Token(Token = "0x4001FB6")]
	[FieldOffset(Offset = "0x50")]
	public long LoyaltyPointsLevel;

	[Token(Token = "0x600207C")]
	[Address(RVA = "0x18CCA14", Offset = "0x18CCA14", VA = "0x18CCA14")]
	public PlayerLevelEvent(int level)
	{
	}

	[Token(Token = "0x600207D")]
	[Address(RVA = "0x18CCB6C", Offset = "0x18CCB6C", VA = "0x18CCB6C", Slot = "4")]
	public override void ParseReward(RewardsData.RewardDefinition reward)
	{
	}
}
