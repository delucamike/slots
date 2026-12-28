using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA.Ads.Android;

[Token(Token = "0x20007F3")]
internal class AdService : ISmartAdsManager
{
	[Token(Token = "0x6002D4D")]
	[Address(RVA = "0x95EA08", Offset = "0x95EA08", VA = "0x95EA08")]
	internal AdService(SmartAds ads, string sdkVersion)
	{
	}

	[Token(Token = "0x6002D4E")]
	[Address(RVA = "0x95EA10", Offset = "0x95EA10", VA = "0x95EA10", Slot = "4")]
	public void RegisterForAds(Dictionary<string, object> config, bool userConsent, bool ageRestricted)
	{
	}

	[Token(Token = "0x6002D4F")]
	[Address(RVA = "0x95EA14", Offset = "0x95EA14", VA = "0x95EA14", Slot = "5")]
	public bool IsInterstitialAdAllowed(Engagement engagement, bool checkTime)
	{
		return default;
	}

	[Token(Token = "0x6002D50")]
	[Address(RVA = "0x95EA1C", Offset = "0x95EA1C", VA = "0x95EA1C", Slot = "6")]
	public bool IsRewardedAdAllowed(Engagement engagement, bool checkTime)
	{
		return default;
	}

	[Token(Token = "0x6002D51")]
	[Address(RVA = "0x95EA24", Offset = "0x95EA24", VA = "0x95EA24", Slot = "7")]
	public long TimeUntilRewardedAdAllowed(Engagement engagement)
	{
		return default;
	}

	[Token(Token = "0x6002D52")]
	[Address(RVA = "0x95EA2C", Offset = "0x95EA2C", VA = "0x95EA2C", Slot = "8")]
	public bool HasLoadedInterstitialAd()
	{
		return default;
	}

	[Token(Token = "0x6002D53")]
	[Address(RVA = "0x95EA34", Offset = "0x95EA34", VA = "0x95EA34", Slot = "9")]
	public bool HasLoadedRewardedAd()
	{
		return default;
	}

	[Token(Token = "0x6002D54")]
	[Address(RVA = "0x95EA3C", Offset = "0x95EA3C", VA = "0x95EA3C", Slot = "10")]
	public void ShowInterstitialAd(Engagement engagement)
	{
	}

	[Token(Token = "0x6002D55")]
	[Address(RVA = "0x95EA40", Offset = "0x95EA40", VA = "0x95EA40", Slot = "11")]
	public void ShowRewardedAd(Engagement engagement)
	{
	}

	[Token(Token = "0x6002D56")]
	[Address(RVA = "0x95EA44", Offset = "0x95EA44", VA = "0x95EA44", Slot = "12")]
	public DateTime? GetLastShown(string decisionPoint)
	{
		return null;
	}

	[Token(Token = "0x6002D57")]
	[Address(RVA = "0x95EA50", Offset = "0x95EA50", VA = "0x95EA50", Slot = "13")]
	public long GetSessionCount(string decisionPoint)
	{
		return default;
	}

	[Token(Token = "0x6002D58")]
	[Address(RVA = "0x95EA58", Offset = "0x95EA58", VA = "0x95EA58", Slot = "14")]
	public long GetDailyCount(string decisionPoint)
	{
		return default;
	}

	[Token(Token = "0x6002D59")]
	[Address(RVA = "0x95EA60", Offset = "0x95EA60", VA = "0x95EA60", Slot = "15")]
	public void OnPause()
	{
	}

	[Token(Token = "0x6002D5A")]
	[Address(RVA = "0x95EA64", Offset = "0x95EA64", VA = "0x95EA64", Slot = "16")]
	public void OnResume()
	{
	}

	[Token(Token = "0x6002D5B")]
	[Address(RVA = "0x95EA68", Offset = "0x95EA68", VA = "0x95EA68", Slot = "17")]
	public void OnDestroy()
	{
	}

	[Token(Token = "0x6002D5C")]
	[Address(RVA = "0x95EA6C", Offset = "0x95EA6C", VA = "0x95EA6C", Slot = "18")]
	public void OnNewSession()
	{
	}
}
