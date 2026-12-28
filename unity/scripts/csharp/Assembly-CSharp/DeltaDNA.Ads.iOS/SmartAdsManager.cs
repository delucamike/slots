using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA.Ads.iOS;

[Token(Token = "0x20007F6")]
internal class SmartAdsManager : ISmartAdsManager
{
	[Token(Token = "0x6002D6B")]
	[Address(RVA = "0x95EFDC", Offset = "0x95EFDC", VA = "0x95EFDC")]
	public SmartAdsManager()
	{
	}

	[Token(Token = "0x6002D6C")]
	[Address(RVA = "0x95EFE4", Offset = "0x95EFE4", VA = "0x95EFE4", Slot = "4")]
	public void RegisterForAds(Dictionary<string, object> config, bool userConsent, bool ageRestricted)
	{
	}

	[Token(Token = "0x6002D6D")]
	[Address(RVA = "0x95EFE8", Offset = "0x95EFE8", VA = "0x95EFE8", Slot = "5")]
	public bool IsInterstitialAdAllowed(Engagement engagement, bool checkTime)
	{
		return default;
	}

	[Token(Token = "0x6002D6E")]
	[Address(RVA = "0x95EFF0", Offset = "0x95EFF0", VA = "0x95EFF0", Slot = "8")]
	public bool HasLoadedInterstitialAd()
	{
		return default;
	}

	[Token(Token = "0x6002D6F")]
	[Address(RVA = "0x95EFF8", Offset = "0x95EFF8", VA = "0x95EFF8", Slot = "10")]
	public void ShowInterstitialAd(Engagement engagement)
	{
	}

	[Token(Token = "0x6002D70")]
	[Address(RVA = "0x95EFFC", Offset = "0x95EFFC", VA = "0x95EFFC", Slot = "6")]
	public bool IsRewardedAdAllowed(Engagement engagement, bool checkTime)
	{
		return default;
	}

	[Token(Token = "0x6002D71")]
	[Address(RVA = "0x95F004", Offset = "0x95F004", VA = "0x95F004", Slot = "7")]
	public long TimeUntilRewardedAdAllowed(Engagement engagement)
	{
		return default;
	}

	[Token(Token = "0x6002D72")]
	[Address(RVA = "0x95F00C", Offset = "0x95F00C", VA = "0x95F00C", Slot = "9")]
	public bool HasLoadedRewardedAd()
	{
		return default;
	}

	[Token(Token = "0x6002D73")]
	[Address(RVA = "0x95F014", Offset = "0x95F014", VA = "0x95F014", Slot = "11")]
	public void ShowRewardedAd(Engagement engagement)
	{
	}

	[Token(Token = "0x6002D74")]
	[Address(RVA = "0x95F018", Offset = "0x95F018", VA = "0x95F018", Slot = "12")]
	public DateTime? GetLastShown(string decisionPoint)
	{
		return null;
	}

	[Token(Token = "0x6002D75")]
	[Address(RVA = "0x95F024", Offset = "0x95F024", VA = "0x95F024", Slot = "13")]
	public long GetSessionCount(string decisionPoint)
	{
		return default;
	}

	[Token(Token = "0x6002D76")]
	[Address(RVA = "0x95F02C", Offset = "0x95F02C", VA = "0x95F02C", Slot = "14")]
	public long GetDailyCount(string decisionPoint)
	{
		return default;
	}

	[Token(Token = "0x6002D77")]
	[Address(RVA = "0x95F034", Offset = "0x95F034", VA = "0x95F034", Slot = "15")]
	public void OnPause()
	{
	}

	[Token(Token = "0x6002D78")]
	[Address(RVA = "0x95F038", Offset = "0x95F038", VA = "0x95F038", Slot = "16")]
	public void OnResume()
	{
	}

	[Token(Token = "0x6002D79")]
	[Address(RVA = "0x95F03C", Offset = "0x95F03C", VA = "0x95F03C", Slot = "17")]
	public void OnDestroy()
	{
	}

	[Token(Token = "0x6002D7A")]
	[Address(RVA = "0x95F040", Offset = "0x95F040", VA = "0x95F040", Slot = "18")]
	public void OnNewSession()
	{
	}
}
