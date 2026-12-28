using System;
using System.Collections.Generic;
using Analytics;
using Il2CppDummyDll;

[Token(Token = "0x20001B0")]
public class HelpShiftAnalyticsAdapter : BaseAnalyticsAdapter
{
	[Token(Token = "0x4000836")]
	[FieldOffset(Offset = "0x0")]
	private static List<string> _eventLogParameters;

	[Token(Token = "0x4000837")]
	[FieldOffset(Offset = "0x28")]
	protected HelpShiftManager _helpshiftManager;

	[Token(Token = "0x6000972")]
	[Address(RVA = "0x9B760C", Offset = "0x9B760C", VA = "0x9B760C")]
	public HelpShiftAnalyticsAdapter(HelpShiftManager helpshiftManager)
	{
	}

	[Token(Token = "0x6000973")]
	[Address(RVA = "0x9B7EF0", Offset = "0x9B7EF0", VA = "0x9B7EF0")]
	private HelpShiftAnalyticsAdapter()
	{
	}

	[Token(Token = "0x6000974")]
	[Address(RVA = "0x9B7F18", Offset = "0x9B7F18", VA = "0x9B7F18", Slot = "4")]
	public override void ForceSendQueuedAnalytics()
	{
	}

	[Token(Token = "0x6000975")]
	[Address(RVA = "0x9B7F1C", Offset = "0x9B7F1C", VA = "0x9B7F1C", Slot = "5")]
	protected override bool CanCreateEvent()
	{
		return default;
	}

	[Token(Token = "0x6000976")]
	[Address(RVA = "0x9B763C", Offset = "0x9B763C", VA = "0x9B763C")]
	private void MapEvents()
	{
	}

	[Token(Token = "0x6000977")]
	[Address(RVA = "0x9B8074", Offset = "0x9B8074", VA = "0x9B8074")]
	private void LogGameStartedEvent(GameStartedEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000978")]
	[Address(RVA = "0x9B886C", Offset = "0x9B886C", VA = "0x9B886C")]
	private void LogInstallEvent(InstallEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000979")]
	[Address(RVA = "0x9B8AD8", Offset = "0x9B8AD8", VA = "0x9B8AD8")]
	private void LogReturnBonusEvent(ReturnBonusEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600097A")]
	[Address(RVA = "0x9B8D0C", Offset = "0x9B8D0C", VA = "0x9B8D0C")]
	private void LogDownloadBeginEvent(DownloadBeginEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600097B")]
	[Address(RVA = "0x9B8E94", Offset = "0x9B8E94", VA = "0x9B8E94")]
	private void LogDownloadEndEvent(DownloadEndEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600097C")]
	[Address(RVA = "0x9B90B4", Offset = "0x9B90B4", VA = "0x9B90B4")]
	private void LogDownloadPendingEvent(DownloadPendingEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600097D")]
	[Address(RVA = "0x9B9174", Offset = "0x9B9174", VA = "0x9B9174")]
	private void LogChallengeEvent(ChallengeRewardEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600097E")]
	[Address(RVA = "0x9B9354", Offset = "0x9B9354", VA = "0x9B9354")]
	private void LogGrantRewardEvent(GrantRewardEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600097F")]
	[Address(RVA = "0x9B95AC", Offset = "0x9B95AC", VA = "0x9B95AC")]
	private void LogPlayerLevelEvent(PlayerLevelEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000980")]
	[Address(RVA = "0x9B98CC", Offset = "0x9B98CC", VA = "0x9B98CC")]
	private void LogToggleSoundEvent(ToggleSoundEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000981")]
	[Address(RVA = "0x9B99E4", Offset = "0x9B99E4", VA = "0x9B99E4")]
	private void LogSocialConnectEvent(SocialConnectEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000982")]
	[Address(RVA = "0x9B9B24", Offset = "0x9B9B24", VA = "0x9B9B24")]
	private void LogRateAppEvent(RateAppEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000983")]
	[Address(RVA = "0x9B9C3C", Offset = "0x9B9C3C", VA = "0x9B9C3C")]
	private void LogSocialGiftEvent(SocialGiftEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000984")]
	[Address(RVA = "0x9B9DDC", Offset = "0x9B9DDC", VA = "0x9B9DDC")]
	private void LogSocialInviteEvent(SocialInviteEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000985")]
	[Address(RVA = "0x9B9EE0", Offset = "0x9B9EE0", VA = "0x9B9EE0")]
	private void LogFacebookPermissionsEvent(FacebookPermissionsEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000986")]
	[Address(RVA = "0x9BA01C", Offset = "0x9BA01C", VA = "0x9BA01C")]
	private void LogPurchaseBeginEvent(PurchaseBeginEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000987")]
	[Address(RVA = "0x9BA1B8", Offset = "0x9BA1B8", VA = "0x9BA1B8")]
	private void LogPurchaseEndEvent(PurchaseEndEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000988")]
	[Address(RVA = "0x9BA404", Offset = "0x9BA404", VA = "0x9BA404")]
	private void LogPurchaseFailedEvent(PurchaseFailedEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000989")]
	[Address(RVA = "0x9BA60C", Offset = "0x9BA60C", VA = "0x9BA60C")]
	private void LogEllenPointsPurchaseEvent(EllenPointsPurchaseEndEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600098A")]
	[Address(RVA = "0x9BA84C", Offset = "0x9BA84C", VA = "0x9BA84C")]
	private void LogPiggyBankEvent(PiggyBankEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600098B")]
	[Address(RVA = "0x9BA9F8", Offset = "0x9BA9F8", VA = "0x9BA9F8")]
	private void LogCollectionsEvent(CollectionsEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600098C")]
	[Address(RVA = "0x9BACF4", Offset = "0x9BACF4", VA = "0x9BACF4")]
	private void LogSlotSessionStartEvent(SlotSessionStart e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600098D")]
	[Address(RVA = "0x9BAE34", Offset = "0x9BAE34", VA = "0x9BAE34")]
	private void LogSlotSessionEndEvent(SlotSessionEnd e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600098E")]
	[Address(RVA = "0x9BAF74", Offset = "0x9BAF74", VA = "0x9BAF74")]
	private void LogSpinOutcomeEvent(SpinOutcomeEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x600098F")]
	[Address(RVA = "0x9BB034", Offset = "0x9BB034", VA = "0x9BB034")]
	private void LogChangeSceneEvent(ChangeSceneEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000990")]
	[Address(RVA = "0x9BB198", Offset = "0x9BB198", VA = "0x9BB198")]
	private void LogNavigationOpenMenuEvent(NavigationOpenMenuEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000991")]
	[Address(RVA = "0x9BB324", Offset = "0x9BB324", VA = "0x9BB324")]
	private void LogExternalNavigationEvent(ExternalNavigationEvent e, DateTime timeStamp)
	{
	}

	[Token(Token = "0x6000992")]
	[Address(RVA = "0x9BB3E4", Offset = "0x9BB3E4", VA = "0x9BB3E4")]
	protected void AddUserParameters(Dictionary<string, string> parameters)
	{
	}

	[Token(Token = "0x6000993")]
	[Address(RVA = "0x9B82E8", Offset = "0x9B82E8", VA = "0x9B82E8")]
	private void SendEvent(string eventName, Dictionary<string, object> parameters, bool includeUserParameters = true)
	{
	}
}
