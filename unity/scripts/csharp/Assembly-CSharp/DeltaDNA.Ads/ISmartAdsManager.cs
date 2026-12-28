using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA.Ads;

[Token(Token = "0x20007F7")]
internal interface ISmartAdsManager
{
	[Token(Token = "0x6002D7B")]
	void RegisterForAds(Dictionary<string, object> config, bool userConsent, bool ageRestricted);

	[Token(Token = "0x6002D7C")]
	bool IsInterstitialAdAllowed(Engagement engagement, bool checkTime);

	[Token(Token = "0x6002D7D")]
	bool IsRewardedAdAllowed(Engagement engagement, bool checkTime);

	[Token(Token = "0x6002D7E")]
	long TimeUntilRewardedAdAllowed(Engagement engagement);

	[Token(Token = "0x6002D7F")]
	bool HasLoadedInterstitialAd();

	[Token(Token = "0x6002D80")]
	bool HasLoadedRewardedAd();

	[Token(Token = "0x6002D81")]
	void ShowInterstitialAd(Engagement engagement);

	[Token(Token = "0x6002D82")]
	void ShowRewardedAd(Engagement engagement);

	[Token(Token = "0x6002D83")]
	DateTime? GetLastShown(string decisionPoint);

	[Token(Token = "0x6002D84")]
	long GetSessionCount(string decisionPoint);

	[Token(Token = "0x6002D85")]
	long GetDailyCount(string decisionPoint);

	[Token(Token = "0x6002D86")]
	void OnPause();

	[Token(Token = "0x6002D87")]
	void OnResume();

	[Token(Token = "0x6002D88")]
	void OnDestroy();

	[Token(Token = "0x6002D89")]
	void OnNewSession();
}
