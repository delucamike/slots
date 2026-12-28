using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000574")]
public class ReturnBonusEvent : BaseRewardEvent
{
	[Token(Token = "0x4001FA6")]
	[FieldOffset(Offset = "0x20")]
	public long CreditsReturnBonus;

	[Token(Token = "0x4001FA7")]
	[FieldOffset(Offset = "0x28")]
	public bool IsMaxStreak;

	[Token(Token = "0x4001FA8")]
	[FieldOffset(Offset = "0x2C")]
	public int ReturnBonusClaimed;

	[Token(Token = "0x4001FA9")]
	[FieldOffset(Offset = "0x30")]
	public bool Subscribed;

	[Token(Token = "0x4001FAA")]
	[FieldOffset(Offset = "0x31")]
	public bool IsDailyMaxStreak;

	[Token(Token = "0x4001FAB")]
	[FieldOffset(Offset = "0x34")]
	public int DailyStreak;

	[Token(Token = "0x6002078")]
	[Address(RVA = "0x18CCCE0", Offset = "0x18CCCE0", VA = "0x18CCCE0")]
	public ReturnBonusEvent(bool isSubscribed, int cooldowns)
	{
	}

	[Token(Token = "0x6002079")]
	[Address(RVA = "0x18CCD20", Offset = "0x18CCD20", VA = "0x18CCD20", Slot = "4")]
	public override void ParseReward(RewardsData.RewardDefinition reward)
	{
	}
}
