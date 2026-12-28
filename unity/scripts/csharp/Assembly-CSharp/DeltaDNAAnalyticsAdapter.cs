using System;
using System.Collections.Generic;
using Analytics;
using Il2CppDummyDll;

[Token(Token = "0x20001AA")]
public class DeltaDNAAnalyticsAdapter : BaseAnalyticsAdapter
{
	[Token(Token = "0x40007F4")]
	[FieldOffset(Offset = "0x21")]
	private bool _started;

	[Token(Token = "0x60008EE")]
	[Address(RVA = "0x91D4F0", Offset = "0x91D4F0", VA = "0x91D4F0")]
	public DeltaDNAAnalyticsAdapter()
	{
	}

	[Token(Token = "0x60008EF")]
	[Address(RVA = "0x91E710", Offset = "0x91E710", VA = "0x91E710", Slot = "4")]
	public override void ForceSendQueuedAnalytics()
	{
	}

	[Token(Token = "0x60008F0")]
	[Address(RVA = "0x91E880", Offset = "0x91E880", VA = "0x91E880", Slot = "5")]
	protected override bool CanCreateEvent()
	{
		return default;
	}

	[Token(Token = "0x60008F1")]
	[Address(RVA = "0x91E9C0", Offset = "0x91E9C0", VA = "0x91E9C0")]
	private void SetOptionalParameter(string name, string value, Dictionary<string, object> parameters)
	{
	}

	[Token(Token = "0x60008F2")]
	[Address(RVA = "0x91EA78", Offset = "0x91EA78", VA = "0x91EA78")]
	private void SetOptionalParameter(string name, int? value, Dictionary<string, object> parameters)
	{
	}

	[Token(Token = "0x60008F3")]
	[Address(RVA = "0x91EB2C", Offset = "0x91EB2C", VA = "0x91EB2C")]
	private void LogGameStartedEvent(GameStartedEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60008F4")]
	[Address(RVA = "0x91F490", Offset = "0x91F490", VA = "0x91F490")]
	private void LogTestGroupEvent(TestGroupEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60008F5")]
	[Address(RVA = "0x91F570", Offset = "0x91F570", VA = "0x91F570")]
	private void LogClientDeviceEvent(ClientDeviceEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60008F6")]
	[Address(RVA = "0x91F7EC", Offset = "0x91F7EC", VA = "0x91F7EC")]
	private void LogInstallEvent(InstallEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60008F7")]
	[Address(RVA = "0x91FA64", Offset = "0x91FA64", VA = "0x91FA64")]
	private void LogAdRewardEvent(AdRewardEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60008F8")]
	[Address(RVA = "0x91FBD8", Offset = "0x91FBD8", VA = "0x91FBD8")]
	private void LogGiveawayRewardEvent(GiveawayRewardEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60008F9")]
	[Address(RVA = "0x91FD4C", Offset = "0x91FD4C", VA = "0x91FD4C")]
	private void LogReturnBonusEvent(ReturnBonusEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60008FA")]
	[Address(RVA = "0x92003C", Offset = "0x92003C", VA = "0x92003C")]
	private void LogDownloadBeginEvent(DownloadBeginEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60008FB")]
	[Address(RVA = "0x9201C8", Offset = "0x9201C8", VA = "0x9201C8")]
	private void LogDownloadEndEvent(DownloadEndEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60008FC")]
	[Address(RVA = "0x9203F4", Offset = "0x9203F4", VA = "0x9203F4")]
	private void LogDownloadPendingEvent(DownloadPendingEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60008FD")]
	[Address(RVA = "0x9204B8", Offset = "0x9204B8", VA = "0x9204B8")]
	private void LogChallengeEvent(ChallengeRewardEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60008FE")]
	[Address(RVA = "0x9206A4", Offset = "0x9206A4", VA = "0x9206A4")]
	private void LogGrantRewardEvent(GrantRewardEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x60008FF")]
	[Address(RVA = "0x92096C", Offset = "0x92096C", VA = "0x92096C")]
	private void LogToggleSoundEvent(ToggleSoundEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000900")]
	[Address(RVA = "0x920A88", Offset = "0x920A88", VA = "0x920A88")]
	private void LogRateAppEvent(RateAppEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000901")]
	[Address(RVA = "0x920BA4", Offset = "0x920BA4", VA = "0x920BA4")]
	private void LogSocialConnectEvent(SocialConnectEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000902")]
	[Address(RVA = "0x920CC8", Offset = "0x920CC8", VA = "0x920CC8")]
	private void LogSocialGiftEvent(SocialGiftEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000903")]
	[Address(RVA = "0x920E6C", Offset = "0x920E6C", VA = "0x920E6C")]
	private void LogSocialInviteEvent(SocialInviteEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000904")]
	[Address(RVA = "0x920F7C", Offset = "0x920F7C", VA = "0x920F7C")]
	private void LogFacebookPermissionsEvent(FacebookPermissionsEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000905")]
	[Address(RVA = "0x9210BC", Offset = "0x9210BC", VA = "0x9210BC")]
	private void LogPurchaseBeginEvent(PurchaseBeginEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000906")]
	[Address(RVA = "0x9212E4", Offset = "0x9212E4", VA = "0x9212E4")]
	private void LogPurchaseEndEvent(PurchaseEndEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000907")]
	[Address(RVA = "0x921534", Offset = "0x921534", VA = "0x921534")]
	private void LogPurchaseFailedEvent(PurchaseFailedEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000908")]
	[Address(RVA = "0x921748", Offset = "0x921748", VA = "0x921748")]
	private void LogEllenPointsPurchaseEvent(EllenPointsPurchaseEndEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000909")]
	[Address(RVA = "0x921994", Offset = "0x921994", VA = "0x921994")]
	private void LogPlayerLevelEvent(PlayerLevelEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600090A")]
	[Address(RVA = "0x921CE0", Offset = "0x921CE0", VA = "0x921CE0")]
	private void LogPiggyBankEvent(PiggyBankEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600090B")]
	[Address(RVA = "0x921E98", Offset = "0x921E98", VA = "0x921E98")]
	private void LogCollectionsEvent(CollectionsEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600090C")]
	[Address(RVA = "0x922198", Offset = "0x922198", VA = "0x922198")]
	private void LogSlotSessionStartEvent(SlotSessionStart e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600090D")]
	[Address(RVA = "0x922304", Offset = "0x922304", VA = "0x922304")]
	private void LogSlotSessionEndEvent(SlotSessionEnd e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600090E")]
	[Address(RVA = "0x922470", Offset = "0x922470", VA = "0x922470")]
	private void LogBetSessionStartEvent(BetSessionStart e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600090F")]
	[Address(RVA = "0x9227A4", Offset = "0x9227A4", VA = "0x9227A4")]
	private void LogBetSessionEndEvent(BetSessionEnd e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000910")]
	[Address(RVA = "0x922D30", Offset = "0x922D30", VA = "0x922D30")]
	private void LogBigWinEvent(BigWinEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000911")]
	[Address(RVA = "0x923058", Offset = "0x923058", VA = "0x923058")]
	private void LogFreeSpinsEvent(FreeSpinsEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000912")]
	[Address(RVA = "0x923378", Offset = "0x923378", VA = "0x923378")]
	private void LogBonusGameEvent(BonusGameEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000913")]
	[Address(RVA = "0x9235E4", Offset = "0x9235E4", VA = "0x9235E4")]
	private void LogJackpotEvent(JackpotEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000914")]
	[Address(RVA = "0x923950", Offset = "0x923950", VA = "0x923950")]
	private void LogWheelsOfRichesEvent(WheelsOfRichesEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000915")]
	[Address(RVA = "0x923BF8", Offset = "0x923BF8", VA = "0x923BF8")]
	private void LogWhatsInTheBoxEvent(WhatsInTheBoxEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000916")]
	[Address(RVA = "0x923EA0", Offset = "0x923EA0", VA = "0x923EA0")]
	private void LogChangeSceneEvent(ChangeSceneEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000917")]
	[Address(RVA = "0x924010", Offset = "0x924010", VA = "0x924010")]
	private void LogNavigationOpenMenuEvent(NavigationOpenMenuEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000918")]
	[Address(RVA = "0x92421C", Offset = "0x92421C", VA = "0x92421C")]
	private void LogExternalNavigationEvent(ExternalNavigationEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000919")]
	[Address(RVA = "0x9242E0", Offset = "0x9242E0", VA = "0x9242E0")]
	private void LogKochavaAttributionDataEvent(KochavaAttributionDataEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600091A")]
	[Address(RVA = "0x9244CC", Offset = "0x9244CC", VA = "0x9244CC")]
	private void LogSpecialEventStartedEvent(SpecialEventStartedEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600091B")]
	[Address(RVA = "0x9246FC", Offset = "0x9246FC", VA = "0x9246FC")]
	private void LogLeaderboardStartedEvent(TournamentLeaderboardStartedEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600091C")]
	[Address(RVA = "0x924984", Offset = "0x924984", VA = "0x924984")]
	private void LogLeaderboardEndedEvent(TournamentLeaderboardEndedEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600091D")]
	[Address(RVA = "0x924DAC", Offset = "0x924DAC", VA = "0x924DAC")]
	private void LogOutOfCreditsEvent(OutOfCreditsEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600091E")]
	[Address(RVA = "0x924FA0", Offset = "0x924FA0", VA = "0x924FA0")]
	private void LogLevelUpEvent(LevelUpEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600091F")]
	[Address(RVA = "0x925234", Offset = "0x925234", VA = "0x925234")]
	private void LogAbandonPurchaseEvent(AbandonPurchaseEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000920")]
	[Address(RVA = "0x925478", Offset = "0x925478", VA = "0x925478")]
	private void LogCompletePurchaseEvent(CompletePurchaseEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000921")]
	[Address(RVA = "0x9256BC", Offset = "0x9256BC", VA = "0x9256BC")]
	private void LogFacebookConnectEvent(FacebookConnectEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000922")]
	[Address(RVA = "0x9258D8", Offset = "0x9258D8", VA = "0x9258D8")]
	private void LogFacebookDisconnectEvent(FacebookDisconnectEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000923")]
	[Address(RVA = "0x925AF4", Offset = "0x925AF4", VA = "0x925AF4")]
	private void LogAnyBigWinEvent(AnyBigWinEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000924")]
	[Address(RVA = "0x925D10", Offset = "0x925D10", VA = "0x925D10")]
	private void LogOnSpinXTimesEvent(SpinXTimesEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000925")]
	[Address(RVA = "0x925F7C", Offset = "0x925F7C", VA = "0x925F7C")]
	private void LogLoyaltyLevelUpEvent(LoyaltyLevelUpEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000926")]
	[Address(RVA = "0x926154", Offset = "0x926154", VA = "0x926154")]
	private void LogMarketingInfoEvent(MarketingInfoEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000927")]
	[Address(RVA = "0x926284", Offset = "0x926284", VA = "0x926284")]
	private void LogGDPRConsentEvent(GDPRConsentEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000928")]
	[Address(RVA = "0x926458", Offset = "0x926458", VA = "0x926458")]
	private void LogCrossPromoAdClicked(CrossPromoAdClickedEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000929")]
	[Address(RVA = "0x926574", Offset = "0x926574", VA = "0x926574")]
	private void LogSweepstakeEnterEvent(SweepstakeEnterEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600092A")]
	[Address(RVA = "0x9265FC", Offset = "0x9265FC", VA = "0x9265FC")]
	private void LogSimpleMessageEvent(SimpleMessageEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600092B")]
	[Address(RVA = "0x926784", Offset = "0x926784", VA = "0x926784")]
	private void LogDeeplinkReceivedEvent(DeeplinkReceivedEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600092C")]
	[Address(RVA = "0x91EE64", Offset = "0x91EE64", VA = "0x91EE64")]
	private void SendEvent(string eventName, Dictionary<string, object> parameters, DateTime timeStamp)
	{
	}
}
