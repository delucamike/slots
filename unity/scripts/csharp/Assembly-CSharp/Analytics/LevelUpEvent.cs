using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000577")]
public class LevelUpEvent : BaseRewardEvent
{
	[Token(Token = "0x4001FB7")]
	[FieldOffset(Offset = "0x20")]
	public int UserLevel;

	[Token(Token = "0x4001FB8")]
	[FieldOffset(Offset = "0x28")]
	public string Location;

	[Token(Token = "0x4001FB9")]
	[FieldOffset(Offset = "0x30")]
	public long LoyaltyPoints;

	[Token(Token = "0x4001FBA")]
	[FieldOffset(Offset = "0x38")]
	public long LoyaltyLevel;

	[Token(Token = "0x4001FBB")]
	[FieldOffset(Offset = "0x40")]
	public long CreditsLevelUp;

	[Token(Token = "0x4001FBC")]
	[FieldOffset(Offset = "0x48")]
	public long LoyaltyPointsLevel;

	[Token(Token = "0x600207E")]
	[Address(RVA = "0x18CC3D8", Offset = "0x18CC3D8", VA = "0x18CC3D8")]
	public LevelUpEvent()
	{
	}

	[Token(Token = "0x600207F")]
	[Address(RVA = "0x18CC550", Offset = "0x18CC550", VA = "0x18CC550", Slot = "4")]
	public override void ParseReward(RewardsData.RewardDefinition reward)
	{
	}
}
