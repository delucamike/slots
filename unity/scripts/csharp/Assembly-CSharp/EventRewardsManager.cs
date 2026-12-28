using System;
using System.Collections.Generic;
using DeltaDNA;
using Il2CppDummyDll;

[Token(Token = "0x2000178")]
public class EventRewardsManager : IDeltaDNAListener, IDisposable
{
	[Token(Token = "0x2000179")]
	private enum RewardType
	{
		[Token(Token = "0x40006B7")]
		UNKNOWN,
		[Token(Token = "0x40006B8")]
		CREDITS,
		[Token(Token = "0x40006B9")]
		ELLEN_POINTS,
		[Token(Token = "0x40006BA")]
		LOYALTY_POINTS
	}

	[Token(Token = "0x200017A")]
	public enum RewardStatus
	{
		[Token(Token = "0x40006BC")]
		UNKNOWN,
		[Token(Token = "0x40006BD")]
		VALID,
		[Token(Token = "0x40006BE")]
		INVALID,
		[Token(Token = "0x40006BF")]
		VALID_NO_POPUP
	}

	[Token(Token = "0x40006AA")]
	[FieldOffset(Offset = "0x0")]
	private static EventRewardsManager _sInstance;

	[Token(Token = "0x40006AB")]
	private const string _kDDNAParameters = "parameters";

	[Token(Token = "0x40006AC")]
	private const string _kRewardTypeParameter = "rewardType";

	[Token(Token = "0x40006AD")]
	private const string _kRewardAmountParameter = "rewardAmount";

	[Token(Token = "0x40006AE")]
	private const string _kRewardStatusParameter = "rewardStatus";

	[Token(Token = "0x40006AF")]
	private const string _kRewardName = "rewardName";

	[Token(Token = "0x40006B0")]
	private const string _kMultipleRedeemsTitle = "Deeplink_multiple_redeem_title";

	[Token(Token = "0x40006B1")]
	private const string _kMultipleRedeemsDesc = "Deeplink_multiple_redeem_desc";

	[Token(Token = "0x40006B2")]
	private const string _kRewardTitle = "Reward_Deeplink_title";

	[Token(Token = "0x40006B3")]
	private const string _kRewardCreditsDesc = "Reward_Deeplink_Credits_desc";

	[Token(Token = "0x40006B4")]
	private const string _kRewardEllenPointsDesc = "Reward_Deeplink_EllenPoints_desc";

	[Token(Token = "0x40006B5")]
	private const string _kRewardLoyaltyPointsDesc = "Reward_Deeplink_Loyalty_desc";

	[Token(Token = "0x170000C3")]
	public static EventRewardsManager Instance
	{
		[Token(Token = "0x6000747")]
		[Address(RVA = "0x9F5F58", Offset = "0x9F5F58", VA = "0x9F5F58")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000746")]
	[Address(RVA = "0x9F5F50", Offset = "0x9F5F50", VA = "0x9F5F50")]
	public EventRewardsManager()
	{
	}

	[Token(Token = "0x6000748")]
	[Address(RVA = "0x9F601C", Offset = "0x9F601C", VA = "0x9F601C")]
	public void Initialize()
	{
	}

	[Token(Token = "0x6000749")]
	[Address(RVA = "0x9F60A8", Offset = "0x9F60A8", VA = "0x9F60A8", Slot = "6")]
	public void Dispose()
	{
	}

	[Token(Token = "0x600074A")]
	[Address(RVA = "0x9F6134", Offset = "0x9F6134", VA = "0x9F6134")]
	public bool HasValidReward(Dictionary<string, object> parameters)
	{
		return default;
	}

	[Token(Token = "0x600074B")]
	[Address(RVA = "0x9F61F0", Offset = "0x9F61F0", VA = "0x9F61F0", Slot = "4")]
	public void OnEngagementRequestSucceeded(Engagement response)
	{
	}

	[Token(Token = "0x600074C")]
	[Address(RVA = "0x9F62F0", Offset = "0x9F62F0", VA = "0x9F62F0")]
	public bool TryParseAndGrantReward(object json)
	{
		return default;
	}

	[Token(Token = "0x600074D")]
	[Address(RVA = "0x9F66B4", Offset = "0x9F66B4", VA = "0x9F66B4")]
	private void ShowMultipleRedeemsPopup()
	{
	}

	[Token(Token = "0x600074E")]
	[Address(RVA = "0x9F6A24", Offset = "0x9F6A24", VA = "0x9F6A24")]
	private void GrantReward(RewardType rewardType, long rewardAmount, string rewardName, bool showPopup)
	{
	}

	[Token(Token = "0x600074F")]
	[Address(RVA = "0x9F6B44", Offset = "0x9F6B44", VA = "0x9F6B44")]
	private void ShowRewardPopup(RewardType rewardType, long rewardAmount, RewardsData.RewardDefinition reward)
	{
	}

	[Token(Token = "0x6000750")]
	[Address(RVA = "0x9F71AC", Offset = "0x9F71AC", VA = "0x9F71AC", Slot = "5")]
	public void OnEngagementRequestFailed(Exception e)
	{
	}
}
