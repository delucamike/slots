using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Bhvr;
using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x2000055")]
public class MirrorsSdk
{
	[Token(Token = "0x2000056")]
	private class CasCustomRequest : BaseRequest<CasCustomRequest>
	{
		[Token(Token = "0x2000057")]
		public enum CasRequestState
		{
			[Token(Token = "0x400021F")]
			New,
			[Token(Token = "0x4000220")]
			Login,
			[Token(Token = "0x4000221")]
			Redirecting,
			[Token(Token = "0x4000222")]
			Done
		}

		[Token(Token = "0x4000211")]
		private const string kLoginTokenKey = "execution";

		[Token(Token = "0x4000212")]
		private const string kLocationKey = "Location";

		[Token(Token = "0x4000213")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
		private CasRequestState _currentCasState;

		[Token(Token = "0x4000214")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
		private RequestMode _requestMode;

		[Token(Token = "0x4000215")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
		private string _username;

		[Token(Token = "0x4000216")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
		private string _password;

		[Token(Token = "0x4000217")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
		private string _requestUrl;

		[Token(Token = "0x4000218")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
		private string _redirectUrl;

		[Token(Token = "0x4000219")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
		private string _token;

		[Token(Token = "0x400021A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
		private object _requestBody;

		[Token(Token = "0x400021B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
		private string _cookie;

		[Token(Token = "0x400021C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x100")]
		private string _cachedCookie;

		[Token(Token = "0x400021D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		private static Dictionary<string, string> _sCookieCache;

		[Token(Token = "0x1700003A")]
		private string AdminApiUrl
		{
			[Token(Token = "0x6000326")]
			[Address(RVA = "0xAC0940", Offset = "0xAC0940", VA = "0xAC0940")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700003B")]
		private string ServiceUrl
		{
			[Token(Token = "0x6000327")]
			[Address(RVA = "0xAC0988", Offset = "0xAC0988", VA = "0xAC0988")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700003C")]
		private string CookieKey
		{
			[Token(Token = "0x6000328")]
			[Address(RVA = "0xAC0AD8", Offset = "0xAC0AD8", VA = "0xAC0AD8")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000325")]
		[Address(RVA = "0xAADBA4", Offset = "0xAADBA4", VA = "0xAADBA4")]
		public CasCustomRequest()
		{
		}

		[Token(Token = "0x6000329")]
		[Address(RVA = "0xAADC84", Offset = "0xAADC84", VA = "0xAADC84")]
		public void SetupRequest(RequestMode requestMode, string requestUrl, object requestBody, string username, string password)
		{
		}

		[Token(Token = "0x600032A")]
		[Address(RVA = "0xAC12F0", Offset = "0xAC12F0", VA = "0xAC12F0", Slot = "26")]
		public override bool IsReady()
		{
			return default;
		}

		[Token(Token = "0x600032B")]
		[Address(RVA = "0xAC12F8", Offset = "0xAC12F8", VA = "0xAC12F8", Slot = "38")]
		protected override void SetCurrentState(RequestState state)
		{
		}

		[Token(Token = "0x600032C")]
		[Address(RVA = "0xAC1564", Offset = "0xAC1564", VA = "0xAC1564", Slot = "23")]
		protected override RequestResult OnSucceeded()
		{
			return default;
		}

		[Token(Token = "0x600032D")]
		[Address(RVA = "0xAC179C", Offset = "0xAC179C", VA = "0xAC179C", Slot = "24")]
		protected override RequestResult OnFailed()
		{
			return default;
		}

		[Token(Token = "0x600032E")]
		[Address(RVA = "0xAC17F8", Offset = "0xAC17F8", VA = "0xAC17F8", Slot = "40")]
		protected override Dictionary<string, object> GetResponseBody()
		{
			return null;
		}

		[Token(Token = "0x600032F")]
		[Address(RVA = "0xAC0BAC", Offset = "0xAC0BAC", VA = "0xAC0BAC")]
		private bool TryReuseCookie()
		{
			return default;
		}

		[Token(Token = "0x6000330")]
		[Address(RVA = "0xAC0CC8", Offset = "0xAC0CC8", VA = "0xAC0CC8")]
		private void SetCasRequestState(CasRequestState state)
		{
		}
	}

	[Token(Token = "0x2000058")]
	private class CognitoCustomRequest : BaseRequest<CognitoCustomRequest>
	{
		[Token(Token = "0x6000332")]
		[Address(RVA = "0xAAD704", Offset = "0xAAD704", VA = "0xAAD704")]
		public CognitoCustomRequest()
		{
		}

		[Token(Token = "0x6000333")]
		[Address(RVA = "0xAAD754", Offset = "0xAAD754", VA = "0xAAD754")]
		public void SetupRequest(RequestMode requestMode, string requestURL, object requestBody, string token)
		{
		}

		[Token(Token = "0x6000334")]
		[Address(RVA = "0xAC1AEC", Offset = "0xAC1AEC", VA = "0xAC1AEC", Slot = "26")]
		public override bool IsReady()
		{
			return default;
		}

		[Token(Token = "0x6000335")]
		[Address(RVA = "0xAC1AF4", Offset = "0xAC1AF4", VA = "0xAC1AF4", Slot = "23")]
		protected override RequestResult OnSucceeded()
		{
			return default;
		}
	}

	[Token(Token = "0x2000059")]
	private class LocalCustomRequest : BaseRequest<LocalCustomRequest>
	{
		[Token(Token = "0x4000223")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
		private object _requestBody;

		[Token(Token = "0x6000336")]
		[Address(RVA = "0xAAD834", Offset = "0xAAD834", VA = "0xAAD834")]
		public LocalCustomRequest()
		{
		}

		[Token(Token = "0x6000337")]
		[Address(RVA = "0xAAD884", Offset = "0xAAD884", VA = "0xAAD884")]
		public void SetupRequest(RequestMode requestMode, string requestUrl, object requestBody)
		{
		}

		[Token(Token = "0x6000338")]
		[Address(RVA = "0xAC1AFC", Offset = "0xAC1AFC", VA = "0xAC1AFC", Slot = "38")]
		protected override void SetCurrentState(RequestState state)
		{
		}
	}

	[Token(Token = "0x20001C8")]
	public delegate void OnLeaderboardScorePostedToExtensionsCallback(bool success, Dictionary<string, object> leaderboardScorePostedResponseObject, RequestErrorCode errorCode);

	[Token(Token = "0x20001C9")]
	public delegate void OnLeaderboardClaimsListCallback(bool success, Dictionary<string, object> leaderboardClaims, RequestErrorCode errorCode);

	[Token(Token = "0x20006F9")]
	public delegate void OnBasicCallback(bool success, RequestErrorCode errorCode);

	[Token(Token = "0x20006FA")]
	public delegate void OnVersionConfigCallback(bool success, string currentVersion, string minimumVersion, RequestErrorCode errorCode);

	[Token(Token = "0x20006FB")]
	public delegate void OnLeaderboardCallback(bool success, int ID, Leaderboard leaderboard, RequestErrorCode errorCode);

	[Token(Token = "0x20006FC")]
	public delegate void OnSingleLeaderboardCallback(bool success, Dictionary<string, object> leaderboard, RequestErrorCode errorCode);

	[Token(Token = "0x20006FD")]
	public delegate void OnLeaderboardsListCallback(bool success, Dictionary<string, object> leaderboards, RequestErrorCode errorCode);

	[Token(Token = "0x20006FE")]
	public delegate void OnFriendsListCallback(bool success, List<Friend> friendList, RequestErrorCode errorCode);

	[Token(Token = "0x20006FF")]
	public delegate void OnMessagesListCallback(bool success, string tag, List<MessageData> messagesList, RequestErrorCode errorCode);

	[Token(Token = "0x2000700")]
	public delegate void OnPostMessageCallback(bool success, RequestErrorCode errorCode);

	[Token(Token = "0x2000701")]
	public delegate void OnFetchAllPLayerAchievementsCallback(bool success, List<PlayerAchievement> achievementList, RequestErrorCode errorCode);

	[Token(Token = "0x2000702")]
	public delegate void OnAchievementStepCallback(bool success, PlayerAchievement achievement, PlayerAchievementStep achievementStep, RequestErrorCode errorCode);

	[Token(Token = "0x2000703")]
	public delegate void OnRevealAchievementCallback(bool success, PlayerAchievement achievement, string state, RequestErrorCode errorCode);

	[Token(Token = "0x2000704")]
	public delegate void OnPurchaseValidatedCallback(bool success, object purchaseItem, RequestErrorCode errorCode);

	[Token(Token = "0x2000705")]
	public delegate void OnPurchaseInvalidatedCallback(bool success, object purchaseItem, RequestErrorCode errorCode);

	[Token(Token = "0x2000706")]
	public delegate void OnSubscriptionRefreshedCallback(object purchaseItem, DateTime newExpirationDate);

	[Token(Token = "0x2000707")]
	public delegate void OnStateCallback(bool success, State state, RequestErrorCode errorCode);

	[Token(Token = "0x2000708")]
	public delegate void OnStatesCallback(bool success, List<State> state, RequestErrorCode errorCode);

	[Token(Token = "0x2000709")]
	public delegate void OnSplinteredStateCallback(bool success, SplinteredState state, RequestErrorCode errorCode);

	[Token(Token = "0x200070A")]
	public delegate void OnSplinteredStatesCallback(bool success, List<SplinteredState> state, RequestErrorCode errorCode);

	[Token(Token = "0x200070B")]
	public delegate void OnLoginInvalidatedCallback(RequestErrorCode errorCode);

	[Token(Token = "0x200070C")]
	public delegate void OnExtensionCallback(bool success, Dictionary<string, object> response, RequestErrorCode errorCode);

	[Token(Token = "0x200070D")]
	public delegate void OnFetchWalletCallback(bool success, WalletList wallet, RequestErrorCode errorCode);

	[Token(Token = "0x200070E")]
	public delegate void OnWithdrawCurrencyCallback(bool success, WalletBalance newBalance, RequestErrorCode errorCode);

	[Token(Token = "0x200070F")]
	public delegate void OnConvertWalletCurrencyCallback(bool success, WalletConvert newBalance, RequestErrorCode errorCode);

	[Token(Token = "0x2000710")]
	public delegate void OnTransferWalletCurrencyCallback(bool success, WalletBalance newBalance, RequestErrorCode errorCode);

	[Token(Token = "0x2000711")]
	public delegate void OnFetchGuildCallback(bool success, FetchedGuild guild, RequestErrorCode errorCode);

	[Token(Token = "0x2000712")]
	public delegate void OnFetchGuildListCallback(bool success, FetchedGuildList guildList, RequestErrorCode errorCode);

	[Token(Token = "0x2000713")]
	public delegate void OnFetchedGuildMembersCallback(bool success, FetchedGuildMembers guildMembers, RequestErrorCode errorCode);

	[Token(Token = "0x2000714")]
	public delegate void OnFetchGuildApprenticesCallback(bool success, FetchedGuildOtherMembers guildApprentices, RequestErrorCode errorCode);

	[Token(Token = "0x2000715")]
	public delegate void OnFetchGuildBanishedCallback(bool success, FetchedGuildOtherMembers guildBanished, RequestErrorCode errorCode);

	[Token(Token = "0x2000716")]
	public delegate void OnCreateGuildCallback(bool success, GuildId guildId, RequestErrorCode errorCode);

	[Token(Token = "0x2000717")]
	public delegate void OnRequestMembershipCallback(bool success, RequestErrorCode errorCode);

	[Token(Token = "0x2000718")]
	public delegate void OnPromoteMemberCallback(bool success, RequestErrorCode errorCode);

	[Token(Token = "0x2000719")]
	public delegate void OnBanishMemberCallback(bool success, RequestErrorCode errorCode);

	[Token(Token = "0x200071A")]
	public delegate void OnDisbandGuildCallback(bool success, RequestErrorCode errorCode);

	[Token(Token = "0x200071B")]
	public delegate void OnQuitRemoveMemberCallback(bool success, RequestErrorCode errorCode);

	[Token(Token = "0x200071C")]
	public delegate void OnGetInventoryCallback(bool success, GetInventoryData inventoryData, RequestErrorCode errorCode);

	[Token(Token = "0x200071D")]
	public delegate void OnConsumeInventoryItemCallback(bool success, ConsumeResponse response, RequestErrorCode errorCode);

	[Token(Token = "0x200071E")]
	public delegate void OnDropInventoryItemCallback(bool success, InventoryData droppedInventoryData, RequestErrorCode errorCode);

	[Token(Token = "0x200071F")]
	public delegate void OnGiftInventoryItemCallback(bool success, RequestErrorCode errorCode);

	[Token(Token = "0x2000720")]
	public delegate void OnRedeemedCouponCallback(bool success, InventoryEntry redeemedItem, RequestErrorCode errorCode);

	[Token(Token = "0x2000721")]
	public delegate void OnRedeemedCodeCallback(bool success, Dictionary<string, object> content, RequestErrorCode errorCode);

	[Token(Token = "0x2000722")]
	public delegate void OnPurchaseItemCallback(bool success, PurchaseResponse response, RequestErrorCode errorCode);

	[Token(Token = "0x2000723")]
	public delegate void OnPremiumPurchaseItemCallback(bool success, PurchaseResponse response, RequestErrorCode errorCode);

	[Token(Token = "0x2000724")]
	public delegate void OnRegisterAnalyticIdCallback(bool success, RequestErrorCode errorCode);

	[Token(Token = "0x2000725")]
	public delegate void OnCustomRequestCallback(bool success, Dictionary<string, object> response, RequestErrorCode errorCode);

	[Token(Token = "0x4000188")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819C40", Offset = "0x819C40")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819C40", Offset = "0x819C40")]
	private OnLeaderboardScorePostedToExtensionsCallback m_OnUploadSingleScoreToExtensionsEvent;

	[Token(Token = "0x4000189")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819C7C", Offset = "0x819C7C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819C7C", Offset = "0x819C7C")]
	private OnLeaderboardClaimsListCallback m_OnLeaderboardClaimsListEvent;

	[Token(Token = "0x400018A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private Dictionary<string, object> _postScoreToLeaderboardResponseObject;

	[Token(Token = "0x400018B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private Dictionary<string, object> _leaderboardClaimsList;

	[Token(Token = "0x400018C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static Debug.ToggleLogStyle KrakenDebug;

	[Token(Token = "0x400018D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819CB8", Offset = "0x819CB8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819CB8", Offset = "0x819CB8")]
	private OnBasicCallback m_OnGuestLoginEvent;

	[Token(Token = "0x400018E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819CF4", Offset = "0x819CF4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819CF4", Offset = "0x819CF4")]
	private OnBasicCallback m_OnFetchPlayerInfoEvent;

	[Token(Token = "0x400018F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819D30", Offset = "0x819D30")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819D30", Offset = "0x819D30")]
	private OnLoginInvalidatedCallback m_OnLoginInvalidatedEvent;

	[Token(Token = "0x4000190")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819D6C", Offset = "0x819D6C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819D6C", Offset = "0x819D6C")]
	private OnVersionConfigCallback m_OnVersionConfigEvent;

	[Token(Token = "0x4000191")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819DA8", Offset = "0x819DA8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819DA8", Offset = "0x819DA8")]
	private OnLeaderboardCallback m_OnLeaderboardEvent;

	[Token(Token = "0x4000192")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819DE4", Offset = "0x819DE4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819DE4", Offset = "0x819DE4")]
	private OnSingleLeaderboardCallback m_OnSingleLeaderboardEvent;

	[Token(Token = "0x4000193")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819E20", Offset = "0x819E20")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819E20", Offset = "0x819E20")]
	private OnLeaderboardsListCallback m_OnLeaderboardsListEvent;

	[Token(Token = "0x4000194")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819E5C", Offset = "0x819E5C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819E5C", Offset = "0x819E5C")]
	private OnFriendsListCallback m_OnFriendsListEvent;

	[Token(Token = "0x4000195")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819E98", Offset = "0x819E98")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819E98", Offset = "0x819E98")]
	private OnMessagesListCallback m_OnMessagesListEvent;

	[Token(Token = "0x4000196")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819ED4", Offset = "0x819ED4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819ED4", Offset = "0x819ED4")]
	private OnBasicCallback m_OnPostMessageEvent;

	[Token(Token = "0x4000197")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819F10", Offset = "0x819F10")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819F10", Offset = "0x819F10")]
	private OnBasicCallback m_OnUploadSingleScoreEvent;

	[Token(Token = "0x4000198")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819F4C", Offset = "0x819F4C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819F4C", Offset = "0x819F4C")]
	private OnBasicCallback m_OnUploadMultipleScoresEvent;

	[Token(Token = "0x4000199")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819F88", Offset = "0x819F88")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819F88", Offset = "0x819F88")]
	private OnBasicCallback m_OnPushDirectNotificationEvent;

	[Token(Token = "0x400019A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819FC4", Offset = "0x819FC4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819FC4", Offset = "0x819FC4")]
	private OnBasicCallback m_OnPushEventNotificationEvent;

	[Token(Token = "0x400019B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A000", Offset = "0x81A000")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A000", Offset = "0x81A000")]
	private OnBasicCallback m_OnRegisterSubscriberEvent;

	[Token(Token = "0x400019C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A03C", Offset = "0x81A03C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A03C", Offset = "0x81A03C")]
	private OnBasicCallback m_OnUpdateSubscriberEvent;

	[Token(Token = "0x400019D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A078", Offset = "0x81A078")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A078", Offset = "0x81A078")]
	private OnPurchaseValidatedCallback m_OnPurchaseValidatedEvent;

	[Token(Token = "0x400019E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A0B4", Offset = "0x81A0B4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A0B4", Offset = "0x81A0B4")]
	private OnPurchaseInvalidatedCallback m_OnPurchaseInvalidatedEvent;

	[Token(Token = "0x400019F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A0F0", Offset = "0x81A0F0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A0F0", Offset = "0x81A0F0")]
	private OnSubscriptionRefreshedCallback m_OnSubscriptionRefreshed;

	[Token(Token = "0x40001A0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A12C", Offset = "0x81A12C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A12C", Offset = "0x81A12C")]
	private OnFetchAllPLayerAchievementsCallback m_OnFetchAllPlayerAchievementsEvent;

	[Token(Token = "0x40001A1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A168", Offset = "0x81A168")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A168", Offset = "0x81A168")]
	private OnAchievementStepCallback m_OnIncrementAchievementEvent;

	[Token(Token = "0x40001A2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A1A4", Offset = "0x81A1A4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A1A4", Offset = "0x81A1A4")]
	private OnAchievementStepCallback m_OnSetAchievementStepsEvent;

	[Token(Token = "0x40001A3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A1E0", Offset = "0x81A1E0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A1E0", Offset = "0x81A1E0")]
	private OnRevealAchievementCallback m_OnRevealAchievementEvent;

	[Token(Token = "0x40001A4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A21C", Offset = "0x81A21C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A21C", Offset = "0x81A21C")]
	private OnStateCallback m_OnSaveStateEvent;

	[Token(Token = "0x40001A5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A258", Offset = "0x81A258")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A258", Offset = "0x81A258")]
	private OnStateCallback m_OnLoadStateEvent;

	[Token(Token = "0x40001A6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A294", Offset = "0x81A294")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A294", Offset = "0x81A294")]
	private OnStatesCallback m_OnSaveMultipleStatesEvent;

	[Token(Token = "0x40001A7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x100")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A2D0", Offset = "0x81A2D0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A2D0", Offset = "0x81A2D0")]
	private OnStatesCallback m_OnLoadAllStatesEvent;

	[Token(Token = "0x40001A8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x108")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A30C", Offset = "0x81A30C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A30C", Offset = "0x81A30C")]
	private OnSplinteredStateCallback m_OnSaveSplinteredStateEvent;

	[Token(Token = "0x40001A9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x110")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A348", Offset = "0x81A348")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A348", Offset = "0x81A348")]
	private OnSplinteredStateCallback m_OnLoadSplinteredStateEvent;

	[Token(Token = "0x40001AA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x118")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A384", Offset = "0x81A384")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A384", Offset = "0x81A384")]
	private OnSplinteredStatesCallback m_OnSaveSplinteredStatesEvent;

	[Token(Token = "0x40001AB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x120")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A3C0", Offset = "0x81A3C0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A3C0", Offset = "0x81A3C0")]
	private OnSplinteredStatesCallback m_OnLoadSplinteredStatesEvent;

	[Token(Token = "0x40001AC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x128")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A3FC", Offset = "0x81A3FC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A3FC", Offset = "0x81A3FC")]
	private OnExtensionCallback m_OnExtensionEvent;

	[Token(Token = "0x40001AD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x130")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A438", Offset = "0x81A438")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A438", Offset = "0x81A438")]
	private OnFetchWalletCallback m_OnFetchWalletEvent;

	[Token(Token = "0x40001AE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x138")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A474", Offset = "0x81A474")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A474", Offset = "0x81A474")]
	private OnWithdrawCurrencyCallback m_OnWithdrawCurrencyEvent;

	[Token(Token = "0x40001AF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x140")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A4B0", Offset = "0x81A4B0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A4B0", Offset = "0x81A4B0")]
	private OnConvertWalletCurrencyCallback m_OnConvertWalletCurrencyEvent;

	[Token(Token = "0x40001B0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x148")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A4EC", Offset = "0x81A4EC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A4EC", Offset = "0x81A4EC")]
	private OnTransferWalletCurrencyCallback m_OnTransferWalletCurrencyEvent;

	[Token(Token = "0x40001B1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x150")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A528", Offset = "0x81A528")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A528", Offset = "0x81A528")]
	private OnFetchGuildCallback m_OnFetchGuildEvent;

	[Token(Token = "0x40001B2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x158")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A564", Offset = "0x81A564")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A564", Offset = "0x81A564")]
	private OnFetchGuildListCallback m_OnFetchGuildListEvent;

	[Token(Token = "0x40001B3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x160")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A5A0", Offset = "0x81A5A0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A5A0", Offset = "0x81A5A0")]
	private OnFetchedGuildMembersCallback m_OnFetchGuildMembersEvent;

	[Token(Token = "0x40001B4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x168")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A5DC", Offset = "0x81A5DC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A5DC", Offset = "0x81A5DC")]
	private OnFetchGuildApprenticesCallback m_OnFetchGuildApprenticesEvent;

	[Token(Token = "0x40001B5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x170")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A618", Offset = "0x81A618")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A618", Offset = "0x81A618")]
	private OnFetchGuildBanishedCallback m_OnFetchGuildBanishedEvent;

	[Token(Token = "0x40001B6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x178")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A654", Offset = "0x81A654")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A654", Offset = "0x81A654")]
	private OnCreateGuildCallback m_OnCreateGuildEvent;

	[Token(Token = "0x40001B7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x180")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A690", Offset = "0x81A690")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A690", Offset = "0x81A690")]
	private OnRequestMembershipCallback m_OnRequestMembershipEvent;

	[Token(Token = "0x40001B8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x188")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A6CC", Offset = "0x81A6CC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A6CC", Offset = "0x81A6CC")]
	private OnPromoteMemberCallback m_OnPromoteMemberEvent;

	[Token(Token = "0x40001B9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x190")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A708", Offset = "0x81A708")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A708", Offset = "0x81A708")]
	private OnBanishMemberCallback m_OnBanishMemberEvent;

	[Token(Token = "0x40001BA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x198")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A744", Offset = "0x81A744")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A744", Offset = "0x81A744")]
	private OnDisbandGuildCallback m_OnDisbandGuildEvent;

	[Token(Token = "0x40001BB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A780", Offset = "0x81A780")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A780", Offset = "0x81A780")]
	private OnQuitRemoveMemberCallback m_OnQuitRemoveMemberEvent;

	[Token(Token = "0x40001BC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A7BC", Offset = "0x81A7BC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A7BC", Offset = "0x81A7BC")]
	private OnGetInventoryCallback m_OnGetInventoryEvent;

	[Token(Token = "0x40001BD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A7F8", Offset = "0x81A7F8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A7F8", Offset = "0x81A7F8")]
	private OnConsumeInventoryItemCallback m_OnConsumeInventoryItemEvent;

	[Token(Token = "0x40001BE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A834", Offset = "0x81A834")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A834", Offset = "0x81A834")]
	private OnDropInventoryItemCallback m_OnDropInventoryItemEvent;

	[Token(Token = "0x40001BF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A870", Offset = "0x81A870")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A870", Offset = "0x81A870")]
	private OnGiftInventoryItemCallback m_OnGiftInventoryItemEvent;

	[Token(Token = "0x40001C0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A8AC", Offset = "0x81A8AC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A8AC", Offset = "0x81A8AC")]
	private OnRedeemedCouponCallback m_OnRedeemedCouponEvent;

	[Token(Token = "0x40001C1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A8E8", Offset = "0x81A8E8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A8E8", Offset = "0x81A8E8")]
	private OnRedeemedCodeCallback m_OnRedeemedCodeEvent;

	[Token(Token = "0x40001C2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A924", Offset = "0x81A924")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A924", Offset = "0x81A924")]
	private OnPurchaseItemCallback m_OnPurchaseItemEvent;

	[Token(Token = "0x40001C3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A960", Offset = "0x81A960")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A960", Offset = "0x81A960")]
	private OnPremiumPurchaseItemCallback m_OnPremiumPurchaseItemEvent;

	[Token(Token = "0x40001C4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A99C", Offset = "0x81A99C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A99C", Offset = "0x81A99C")]
	private OnCustomRequestCallback m_OnCustomRequestEvent;

	[Token(Token = "0x40001C5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81A9D8", Offset = "0x81A9D8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81A9D8", Offset = "0x81A9D8")]
	private OnRegisterAnalyticIdCallback m_OnRegisterAnalyticIdEvent;

	[Token(Token = "0x40001C6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
	private TimeSpan _serverTimeOffset;

	[Token(Token = "0x40001C7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x200")]
	private DateTime _lastResponseTime;

	[Token(Token = "0x40001C8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static MirrorsSdk _instance;

	[Token(Token = "0x40001C9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x210")]
	private bool _currentlyLoggingInFB;

	[Token(Token = "0x40001CA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x211")]
	private bool _currentlyLoggingOutFB;

	[Token(Token = "0x40001CB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x212")]
	private bool _isUploadingMultipleScores;

	[Token(Token = "0x40001CC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x213")]
	private bool _isRequestingVersionConfig;

	[Token(Token = "0x40001CD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x218")]
	private List<Friend> _friendList;

	[Token(Token = "0x40001CE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x220")]
	private List<MessageData> _messagesList;

	[Token(Token = "0x40001CF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x228")]
	private Dictionary<string, object> _leaderboardsList;

	[Token(Token = "0x40001D0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x230")]
	private Dictionary<string, object> _leaderboard;

	[Token(Token = "0x40001D1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x238")]
	private List<PlayerAchievement> _playerAchievementList;

	[Token(Token = "0x40001D2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x240")]
	private int _leaderboardIDRequestCounter;

	[Token(Token = "0x40001D3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x244")]
	private int _leaderboardIDRequestCurrent;

	[Token(Token = "0x40001D4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x248")]
	private LeaderboardEntry _beatenPlayerScore;

	[Token(Token = "0x40001D5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x250")]
	private Subscriber _subscriber;

	[Token(Token = "0x40001D6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AA14", Offset = "0x81AA14")]
	private static OnLeaderboardScorePostedToExtensionsCallback _003C_003Ef__am_0024cache0;

	[Token(Token = "0x40001D7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AA24", Offset = "0x81AA24")]
	private static OnLeaderboardClaimsListCallback _003C_003Ef__am_0024cache1;

	[Token(Token = "0x40001D8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AA34", Offset = "0x81AA34")]
	private static OnBasicCallback _003C_003Ef__am_0024cache2;

	[Token(Token = "0x40001D9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AA44", Offset = "0x81AA44")]
	private static OnBasicCallback _003C_003Ef__am_0024cache3;

	[Token(Token = "0x40001DA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AA54", Offset = "0x81AA54")]
	private static OnLoginInvalidatedCallback _003C_003Ef__am_0024cache4;

	[Token(Token = "0x40001DB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AA64", Offset = "0x81AA64")]
	private static OnVersionConfigCallback _003C_003Ef__am_0024cache5;

	[Token(Token = "0x40001DC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AA74", Offset = "0x81AA74")]
	private static OnLeaderboardCallback _003C_003Ef__am_0024cache6;

	[Token(Token = "0x40001DD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AA84", Offset = "0x81AA84")]
	private static OnSingleLeaderboardCallback _003C_003Ef__am_0024cache7;

	[Token(Token = "0x40001DE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AA94", Offset = "0x81AA94")]
	private static OnLeaderboardsListCallback _003C_003Ef__am_0024cache8;

	[Token(Token = "0x40001DF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AAA4", Offset = "0x81AAA4")]
	private static OnFriendsListCallback _003C_003Ef__am_0024cache9;

	[Token(Token = "0x40001E0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AAB4", Offset = "0x81AAB4")]
	private static OnMessagesListCallback _003C_003Ef__am_0024cacheA;

	[Token(Token = "0x40001E1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AAC4", Offset = "0x81AAC4")]
	private static OnBasicCallback _003C_003Ef__am_0024cacheB;

	[Token(Token = "0x40001E2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AAD4", Offset = "0x81AAD4")]
	private static OnBasicCallback _003C_003Ef__am_0024cacheC;

	[Token(Token = "0x40001E3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AAE4", Offset = "0x81AAE4")]
	private static OnBasicCallback _003C_003Ef__am_0024cacheD;

	[Token(Token = "0x40001E4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AAF4", Offset = "0x81AAF4")]
	private static OnBasicCallback _003C_003Ef__am_0024cacheE;

	[Token(Token = "0x40001E5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AB04", Offset = "0x81AB04")]
	private static OnBasicCallback _003C_003Ef__am_0024cacheF;

	[Token(Token = "0x40001E6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AB14", Offset = "0x81AB14")]
	private static OnBasicCallback _003C_003Ef__am_0024cache10;

	[Token(Token = "0x40001E7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AB24", Offset = "0x81AB24")]
	private static OnBasicCallback _003C_003Ef__am_0024cache11;

	[Token(Token = "0x40001E8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AB34", Offset = "0x81AB34")]
	private static OnPurchaseValidatedCallback _003C_003Ef__am_0024cache12;

	[Token(Token = "0x40001E9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AB44", Offset = "0x81AB44")]
	private static OnPurchaseInvalidatedCallback _003C_003Ef__am_0024cache13;

	[Token(Token = "0x40001EA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AB54", Offset = "0x81AB54")]
	private static OnSubscriptionRefreshedCallback _003C_003Ef__am_0024cache14;

	[Token(Token = "0x40001EB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AB64", Offset = "0x81AB64")]
	private static OnFetchAllPLayerAchievementsCallback _003C_003Ef__am_0024cache15;

	[Token(Token = "0x40001EC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AB74", Offset = "0x81AB74")]
	private static OnAchievementStepCallback _003C_003Ef__am_0024cache16;

	[Token(Token = "0x40001ED")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AB84", Offset = "0x81AB84")]
	private static OnAchievementStepCallback _003C_003Ef__am_0024cache17;

	[Token(Token = "0x40001EE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AB94", Offset = "0x81AB94")]
	private static OnRevealAchievementCallback _003C_003Ef__am_0024cache18;

	[Token(Token = "0x40001EF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ABA4", Offset = "0x81ABA4")]
	private static OnStateCallback _003C_003Ef__am_0024cache19;

	[Token(Token = "0x40001F0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ABB4", Offset = "0x81ABB4")]
	private static OnStateCallback _003C_003Ef__am_0024cache1A;

	[Token(Token = "0x40001F1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ABC4", Offset = "0x81ABC4")]
	private static OnStatesCallback _003C_003Ef__am_0024cache1B;

	[Token(Token = "0x40001F2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ABD4", Offset = "0x81ABD4")]
	private static OnStatesCallback _003C_003Ef__am_0024cache1C;

	[Token(Token = "0x40001F3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ABE4", Offset = "0x81ABE4")]
	private static OnSplinteredStateCallback _003C_003Ef__am_0024cache1D;

	[Token(Token = "0x40001F4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x100")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ABF4", Offset = "0x81ABF4")]
	private static OnSplinteredStateCallback _003C_003Ef__am_0024cache1E;

	[Token(Token = "0x40001F5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x108")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AC04", Offset = "0x81AC04")]
	private static OnSplinteredStatesCallback _003C_003Ef__am_0024cache1F;

	[Token(Token = "0x40001F6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x110")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AC14", Offset = "0x81AC14")]
	private static OnSplinteredStatesCallback _003C_003Ef__am_0024cache20;

	[Token(Token = "0x40001F7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x118")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AC24", Offset = "0x81AC24")]
	private static OnExtensionCallback _003C_003Ef__am_0024cache21;

	[Token(Token = "0x40001F8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x120")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AC34", Offset = "0x81AC34")]
	private static OnFetchWalletCallback _003C_003Ef__am_0024cache22;

	[Token(Token = "0x40001F9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x128")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AC44", Offset = "0x81AC44")]
	private static OnWithdrawCurrencyCallback _003C_003Ef__am_0024cache23;

	[Token(Token = "0x40001FA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x130")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AC54", Offset = "0x81AC54")]
	private static OnConvertWalletCurrencyCallback _003C_003Ef__am_0024cache24;

	[Token(Token = "0x40001FB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x138")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AC64", Offset = "0x81AC64")]
	private static OnTransferWalletCurrencyCallback _003C_003Ef__am_0024cache25;

	[Token(Token = "0x40001FC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x140")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AC74", Offset = "0x81AC74")]
	private static OnFetchGuildCallback _003C_003Ef__am_0024cache26;

	[Token(Token = "0x40001FD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x148")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AC84", Offset = "0x81AC84")]
	private static OnFetchGuildListCallback _003C_003Ef__am_0024cache27;

	[Token(Token = "0x40001FE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x150")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AC94", Offset = "0x81AC94")]
	private static OnFetchedGuildMembersCallback _003C_003Ef__am_0024cache28;

	[Token(Token = "0x40001FF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x158")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ACA4", Offset = "0x81ACA4")]
	private static OnFetchGuildApprenticesCallback _003C_003Ef__am_0024cache29;

	[Token(Token = "0x4000200")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x160")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ACB4", Offset = "0x81ACB4")]
	private static OnFetchGuildBanishedCallback _003C_003Ef__am_0024cache2A;

	[Token(Token = "0x4000201")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x168")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ACC4", Offset = "0x81ACC4")]
	private static OnCreateGuildCallback _003C_003Ef__am_0024cache2B;

	[Token(Token = "0x4000202")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x170")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ACD4", Offset = "0x81ACD4")]
	private static OnRequestMembershipCallback _003C_003Ef__am_0024cache2C;

	[Token(Token = "0x4000203")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x178")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ACE4", Offset = "0x81ACE4")]
	private static OnPromoteMemberCallback _003C_003Ef__am_0024cache2D;

	[Token(Token = "0x4000204")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x180")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ACF4", Offset = "0x81ACF4")]
	private static OnBanishMemberCallback _003C_003Ef__am_0024cache2E;

	[Token(Token = "0x4000205")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x188")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AD04", Offset = "0x81AD04")]
	private static OnDisbandGuildCallback _003C_003Ef__am_0024cache2F;

	[Token(Token = "0x4000206")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x190")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AD14", Offset = "0x81AD14")]
	private static OnQuitRemoveMemberCallback _003C_003Ef__am_0024cache30;

	[Token(Token = "0x4000207")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x198")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AD24", Offset = "0x81AD24")]
	private static OnGetInventoryCallback _003C_003Ef__am_0024cache31;

	[Token(Token = "0x4000208")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AD34", Offset = "0x81AD34")]
	private static OnConsumeInventoryItemCallback _003C_003Ef__am_0024cache32;

	[Token(Token = "0x4000209")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AD44", Offset = "0x81AD44")]
	private static OnDropInventoryItemCallback _003C_003Ef__am_0024cache33;

	[Token(Token = "0x400020A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AD54", Offset = "0x81AD54")]
	private static OnGiftInventoryItemCallback _003C_003Ef__am_0024cache34;

	[Token(Token = "0x400020B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AD64", Offset = "0x81AD64")]
	private static OnRedeemedCouponCallback _003C_003Ef__am_0024cache35;

	[Token(Token = "0x400020C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AD74", Offset = "0x81AD74")]
	private static OnRedeemedCodeCallback _003C_003Ef__am_0024cache36;

	[Token(Token = "0x400020D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AD84", Offset = "0x81AD84")]
	private static OnPurchaseItemCallback _003C_003Ef__am_0024cache37;

	[Token(Token = "0x400020E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AD94", Offset = "0x81AD94")]
	private static OnPremiumPurchaseItemCallback _003C_003Ef__am_0024cache38;

	[Token(Token = "0x400020F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ADA4", Offset = "0x81ADA4")]
	private static OnCustomRequestCallback _003C_003Ef__am_0024cache39;

	[Token(Token = "0x4000210")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ADB4", Offset = "0x81ADB4")]
	private static OnRegisterAnalyticIdCallback _003C_003Ef__am_0024cache3A;

	[Token(Token = "0x1700002E")]
	public Dictionary<string, object> PostScoreToLeaderboardResponseObject
	{
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0xAAE088", Offset = "0xAAE088", VA = "0xAAE088")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700002F")]
	public Dictionary<string, object> LeaderboardClaimsList
	{
		[Token(Token = "0x60001DE")]
		[Address(RVA = "0xAAE090", Offset = "0xAAE090", VA = "0xAAE090")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000030")]
	public static MirrorsSdk Instance
	{
		[Token(Token = "0x600025A")]
		[Address(RVA = "0xAA2380", Offset = "0xAA2380", VA = "0xAA2380")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000031")]
	public List<Friend> FriendList
	{
		[Token(Token = "0x600025D")]
		[Address(RVA = "0xAA245C", Offset = "0xAA245C", VA = "0xAA245C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000032")]
	public List<PlayerAchievement> PlayerAchievementList
	{
		[Token(Token = "0x600025E")]
		[Address(RVA = "0xAB5778", Offset = "0xAB5778", VA = "0xAB5778")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000033")]
	public List<MessageData> MessagesList
	{
		[Token(Token = "0x600025F")]
		[Address(RVA = "0xAB5780", Offset = "0xAB5780", VA = "0xAB5780")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000034")]
	public Dictionary<string, object> LeaderboardsList
	{
		[Token(Token = "0x6000260")]
		[Address(RVA = "0xAB5788", Offset = "0xAB5788", VA = "0xAB5788")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000035")]
	public Dictionary<string, object> Leaderboard
	{
		[Token(Token = "0x6000261")]
		[Address(RVA = "0xAB5790", Offset = "0xAB5790", VA = "0xAB5790")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000036")]
	public DateTime LatestResponseDate
	{
		[Token(Token = "0x6000262")]
		[Address(RVA = "0xAB5798", Offset = "0xAB5798", VA = "0xAB5798")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000263")]
		[Address(RVA = "0xAB57A8", Offset = "0xAB57A8", VA = "0xAB57A8")]
		set
		{
		}
	}

	[Token(Token = "0x17000037")]
	public DateTime ServerBasedTime
	{
		[Token(Token = "0x6000264")]
		[Address(RVA = "0xAB584C", Offset = "0xAB584C", VA = "0xAB584C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000038")]
	public DateTime ServerBasedLocalTime
	{
		[Token(Token = "0x6000265")]
		[Address(RVA = "0xAB58D4", Offset = "0xAB58D4", VA = "0xAB58D4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000039")]
	public Subscriber Subscriber
	{
		[Token(Token = "0x6000266")]
		[Address(RVA = "0xAB595C", Offset = "0xAB595C", VA = "0xAB595C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x14000006")]
	public event OnLeaderboardScorePostedToExtensionsCallback OnUploadSingleScoreToExtensionsEvent
	{
		[Token(Token = "0x60001D9")]
		[Address(RVA = "0xAADCE8", Offset = "0xAADCE8", VA = "0xAADCE8")]
		add
		{
		}
		[Token(Token = "0x60001DA")]
		[Address(RVA = "0xAADDD0", Offset = "0xAADDD0", VA = "0xAADDD0")]
		remove
		{
		}
	}

	[Token(Token = "0x14000007")]
	public event OnLeaderboardClaimsListCallback OnLeaderboardClaimsListEvent
	{
		[Token(Token = "0x60001DB")]
		[Address(RVA = "0xAADEB8", Offset = "0xAADEB8", VA = "0xAADEB8")]
		add
		{
		}
		[Token(Token = "0x60001DC")]
		[Address(RVA = "0xAADFA0", Offset = "0xAADFA0", VA = "0xAADFA0")]
		remove
		{
		}
	}

	[Token(Token = "0x14000008")]
	public event OnBasicCallback OnGuestLoginEvent
	{
		[Token(Token = "0x60001E8")]
		[Address(RVA = "0xAAEE00", Offset = "0xAAEE00", VA = "0xAAEE00")]
		add
		{
		}
		[Token(Token = "0x60001E9")]
		[Address(RVA = "0xAAEEE8", Offset = "0xAAEEE8", VA = "0xAAEEE8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000009")]
	public event OnBasicCallback OnFetchPlayerInfoEvent
	{
		[Token(Token = "0x60001EA")]
		[Address(RVA = "0xAAEFD0", Offset = "0xAAEFD0", VA = "0xAAEFD0")]
		add
		{
		}
		[Token(Token = "0x60001EB")]
		[Address(RVA = "0xAAF0B8", Offset = "0xAAF0B8", VA = "0xAAF0B8")]
		remove
		{
		}
	}

	[Token(Token = "0x1400000A")]
	public event OnLoginInvalidatedCallback OnLoginInvalidatedEvent
	{
		[Token(Token = "0x60001EC")]
		[Address(RVA = "0xAAF1A0", Offset = "0xAAF1A0", VA = "0xAAF1A0")]
		add
		{
		}
		[Token(Token = "0x60001ED")]
		[Address(RVA = "0xAAF288", Offset = "0xAAF288", VA = "0xAAF288")]
		remove
		{
		}
	}

	[Token(Token = "0x1400000B")]
	public event OnVersionConfigCallback OnVersionConfigEvent
	{
		[Token(Token = "0x60001EE")]
		[Address(RVA = "0xAAF370", Offset = "0xAAF370", VA = "0xAAF370")]
		add
		{
		}
		[Token(Token = "0x60001EF")]
		[Address(RVA = "0xAAF458", Offset = "0xAAF458", VA = "0xAAF458")]
		remove
		{
		}
	}

	[Token(Token = "0x1400000C")]
	public event OnLeaderboardCallback OnLeaderboardEvent
	{
		[Token(Token = "0x60001F0")]
		[Address(RVA = "0xAAF540", Offset = "0xAAF540", VA = "0xAAF540")]
		add
		{
		}
		[Token(Token = "0x60001F1")]
		[Address(RVA = "0xAAF628", Offset = "0xAAF628", VA = "0xAAF628")]
		remove
		{
		}
	}

	[Token(Token = "0x1400000D")]
	public event OnSingleLeaderboardCallback OnSingleLeaderboardEvent
	{
		[Token(Token = "0x60001F2")]
		[Address(RVA = "0xAAF710", Offset = "0xAAF710", VA = "0xAAF710")]
		add
		{
		}
		[Token(Token = "0x60001F3")]
		[Address(RVA = "0xAAF7F8", Offset = "0xAAF7F8", VA = "0xAAF7F8")]
		remove
		{
		}
	}

	[Token(Token = "0x1400000E")]
	public event OnLeaderboardsListCallback OnLeaderboardsListEvent
	{
		[Token(Token = "0x60001F4")]
		[Address(RVA = "0xAAF8E0", Offset = "0xAAF8E0", VA = "0xAAF8E0")]
		add
		{
		}
		[Token(Token = "0x60001F5")]
		[Address(RVA = "0xAAF9C8", Offset = "0xAAF9C8", VA = "0xAAF9C8")]
		remove
		{
		}
	}

	[Token(Token = "0x1400000F")]
	public event OnFriendsListCallback OnFriendsListEvent
	{
		[Token(Token = "0x60001F6")]
		[Address(RVA = "0xAAFAB0", Offset = "0xAAFAB0", VA = "0xAAFAB0")]
		add
		{
		}
		[Token(Token = "0x60001F7")]
		[Address(RVA = "0xAAFB98", Offset = "0xAAFB98", VA = "0xAAFB98")]
		remove
		{
		}
	}

	[Token(Token = "0x14000010")]
	public event OnMessagesListCallback OnMessagesListEvent
	{
		[Token(Token = "0x60001F8")]
		[Address(RVA = "0xAAFC80", Offset = "0xAAFC80", VA = "0xAAFC80")]
		add
		{
		}
		[Token(Token = "0x60001F9")]
		[Address(RVA = "0xAAFD68", Offset = "0xAAFD68", VA = "0xAAFD68")]
		remove
		{
		}
	}

	[Token(Token = "0x14000011")]
	public event OnBasicCallback OnPostMessageEvent
	{
		[Token(Token = "0x60001FA")]
		[Address(RVA = "0xAAFE50", Offset = "0xAAFE50", VA = "0xAAFE50")]
		add
		{
		}
		[Token(Token = "0x60001FB")]
		[Address(RVA = "0xAAFF38", Offset = "0xAAFF38", VA = "0xAAFF38")]
		remove
		{
		}
	}

	[Token(Token = "0x14000012")]
	public event OnBasicCallback OnUploadSingleScoreEvent
	{
		[Token(Token = "0x60001FC")]
		[Address(RVA = "0xAB0020", Offset = "0xAB0020", VA = "0xAB0020")]
		add
		{
		}
		[Token(Token = "0x60001FD")]
		[Address(RVA = "0xAB0108", Offset = "0xAB0108", VA = "0xAB0108")]
		remove
		{
		}
	}

	[Token(Token = "0x14000013")]
	public event OnBasicCallback OnUploadMultipleScoresEvent
	{
		[Token(Token = "0x60001FE")]
		[Address(RVA = "0xAB01F0", Offset = "0xAB01F0", VA = "0xAB01F0")]
		add
		{
		}
		[Token(Token = "0x60001FF")]
		[Address(RVA = "0xAB02D8", Offset = "0xAB02D8", VA = "0xAB02D8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000014")]
	public event OnBasicCallback OnPushDirectNotificationEvent
	{
		[Token(Token = "0x6000200")]
		[Address(RVA = "0xAB03C0", Offset = "0xAB03C0", VA = "0xAB03C0")]
		add
		{
		}
		[Token(Token = "0x6000201")]
		[Address(RVA = "0xAB04A8", Offset = "0xAB04A8", VA = "0xAB04A8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000015")]
	public event OnBasicCallback OnPushEventNotificationEvent
	{
		[Token(Token = "0x6000202")]
		[Address(RVA = "0xAB0590", Offset = "0xAB0590", VA = "0xAB0590")]
		add
		{
		}
		[Token(Token = "0x6000203")]
		[Address(RVA = "0xAB0678", Offset = "0xAB0678", VA = "0xAB0678")]
		remove
		{
		}
	}

	[Token(Token = "0x14000016")]
	public event OnBasicCallback OnRegisterSubscriberEvent
	{
		[Token(Token = "0x6000204")]
		[Address(RVA = "0xAB0760", Offset = "0xAB0760", VA = "0xAB0760")]
		add
		{
		}
		[Token(Token = "0x6000205")]
		[Address(RVA = "0xAB0848", Offset = "0xAB0848", VA = "0xAB0848")]
		remove
		{
		}
	}

	[Token(Token = "0x14000017")]
	public event OnBasicCallback OnUpdateSubscriberEvent
	{
		[Token(Token = "0x6000206")]
		[Address(RVA = "0xAB0930", Offset = "0xAB0930", VA = "0xAB0930")]
		add
		{
		}
		[Token(Token = "0x6000207")]
		[Address(RVA = "0xAB0A18", Offset = "0xAB0A18", VA = "0xAB0A18")]
		remove
		{
		}
	}

	[Token(Token = "0x14000018")]
	public event OnPurchaseValidatedCallback OnPurchaseValidatedEvent
	{
		[Token(Token = "0x6000208")]
		[Address(RVA = "0xAB0B00", Offset = "0xAB0B00", VA = "0xAB0B00")]
		add
		{
		}
		[Token(Token = "0x6000209")]
		[Address(RVA = "0xAB0BE8", Offset = "0xAB0BE8", VA = "0xAB0BE8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000019")]
	public event OnPurchaseInvalidatedCallback OnPurchaseInvalidatedEvent
	{
		[Token(Token = "0x600020A")]
		[Address(RVA = "0xAB0CD0", Offset = "0xAB0CD0", VA = "0xAB0CD0")]
		add
		{
		}
		[Token(Token = "0x600020B")]
		[Address(RVA = "0xAB0DB8", Offset = "0xAB0DB8", VA = "0xAB0DB8")]
		remove
		{
		}
	}

	[Token(Token = "0x1400001A")]
	public event OnSubscriptionRefreshedCallback OnSubscriptionRefreshed
	{
		[Token(Token = "0x600020C")]
		[Address(RVA = "0xAB0EA0", Offset = "0xAB0EA0", VA = "0xAB0EA0")]
		add
		{
		}
		[Token(Token = "0x600020D")]
		[Address(RVA = "0xAB0F88", Offset = "0xAB0F88", VA = "0xAB0F88")]
		remove
		{
		}
	}

	[Token(Token = "0x1400001B")]
	public event OnFetchAllPLayerAchievementsCallback OnFetchAllPlayerAchievementsEvent
	{
		[Token(Token = "0x600020E")]
		[Address(RVA = "0xAB1070", Offset = "0xAB1070", VA = "0xAB1070")]
		add
		{
		}
		[Token(Token = "0x600020F")]
		[Address(RVA = "0xAB1158", Offset = "0xAB1158", VA = "0xAB1158")]
		remove
		{
		}
	}

	[Token(Token = "0x1400001C")]
	public event OnAchievementStepCallback OnIncrementAchievementEvent
	{
		[Token(Token = "0x6000210")]
		[Address(RVA = "0xAB1240", Offset = "0xAB1240", VA = "0xAB1240")]
		add
		{
		}
		[Token(Token = "0x6000211")]
		[Address(RVA = "0xAB1328", Offset = "0xAB1328", VA = "0xAB1328")]
		remove
		{
		}
	}

	[Token(Token = "0x1400001D")]
	public event OnAchievementStepCallback OnSetAchievementStepsEvent
	{
		[Token(Token = "0x6000212")]
		[Address(RVA = "0xAB1410", Offset = "0xAB1410", VA = "0xAB1410")]
		add
		{
		}
		[Token(Token = "0x6000213")]
		[Address(RVA = "0xAB14F8", Offset = "0xAB14F8", VA = "0xAB14F8")]
		remove
		{
		}
	}

	[Token(Token = "0x1400001E")]
	public event OnRevealAchievementCallback OnRevealAchievementEvent
	{
		[Token(Token = "0x6000214")]
		[Address(RVA = "0xAB15E0", Offset = "0xAB15E0", VA = "0xAB15E0")]
		add
		{
		}
		[Token(Token = "0x6000215")]
		[Address(RVA = "0xAB16C8", Offset = "0xAB16C8", VA = "0xAB16C8")]
		remove
		{
		}
	}

	[Token(Token = "0x1400001F")]
	public event OnStateCallback OnSaveStateEvent
	{
		[Token(Token = "0x6000216")]
		[Address(RVA = "0xAB17B0", Offset = "0xAB17B0", VA = "0xAB17B0")]
		add
		{
		}
		[Token(Token = "0x6000217")]
		[Address(RVA = "0xAB1898", Offset = "0xAB1898", VA = "0xAB1898")]
		remove
		{
		}
	}

	[Token(Token = "0x14000020")]
	public event OnStateCallback OnLoadStateEvent
	{
		[Token(Token = "0x6000218")]
		[Address(RVA = "0xAB1980", Offset = "0xAB1980", VA = "0xAB1980")]
		add
		{
		}
		[Token(Token = "0x6000219")]
		[Address(RVA = "0xAB1A68", Offset = "0xAB1A68", VA = "0xAB1A68")]
		remove
		{
		}
	}

	[Token(Token = "0x14000021")]
	public event OnStatesCallback OnSaveMultipleStatesEvent
	{
		[Token(Token = "0x600021A")]
		[Address(RVA = "0xAB1B50", Offset = "0xAB1B50", VA = "0xAB1B50")]
		add
		{
		}
		[Token(Token = "0x600021B")]
		[Address(RVA = "0xAB1C38", Offset = "0xAB1C38", VA = "0xAB1C38")]
		remove
		{
		}
	}

	[Token(Token = "0x14000022")]
	public event OnStatesCallback OnLoadAllStatesEvent
	{
		[Token(Token = "0x600021C")]
		[Address(RVA = "0xAB1D20", Offset = "0xAB1D20", VA = "0xAB1D20")]
		add
		{
		}
		[Token(Token = "0x600021D")]
		[Address(RVA = "0xAB1E0C", Offset = "0xAB1E0C", VA = "0xAB1E0C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000023")]
	public event OnSplinteredStateCallback OnSaveSplinteredStateEvent
	{
		[Token(Token = "0x600021E")]
		[Address(RVA = "0xAB1EF8", Offset = "0xAB1EF8", VA = "0xAB1EF8")]
		add
		{
		}
		[Token(Token = "0x600021F")]
		[Address(RVA = "0xAB1FE4", Offset = "0xAB1FE4", VA = "0xAB1FE4")]
		remove
		{
		}
	}

	[Token(Token = "0x14000024")]
	public event OnSplinteredStateCallback OnLoadSplinteredStateEvent
	{
		[Token(Token = "0x6000220")]
		[Address(RVA = "0xAB20D0", Offset = "0xAB20D0", VA = "0xAB20D0")]
		add
		{
		}
		[Token(Token = "0x6000221")]
		[Address(RVA = "0xAB21BC", Offset = "0xAB21BC", VA = "0xAB21BC")]
		remove
		{
		}
	}

	[Token(Token = "0x14000025")]
	public event OnSplinteredStatesCallback OnSaveSplinteredStatesEvent
	{
		[Token(Token = "0x6000222")]
		[Address(RVA = "0xAB22A8", Offset = "0xAB22A8", VA = "0xAB22A8")]
		add
		{
		}
		[Token(Token = "0x6000223")]
		[Address(RVA = "0xAB2394", Offset = "0xAB2394", VA = "0xAB2394")]
		remove
		{
		}
	}

	[Token(Token = "0x14000026")]
	public event OnSplinteredStatesCallback OnLoadSplinteredStatesEvent
	{
		[Token(Token = "0x6000224")]
		[Address(RVA = "0xAB2480", Offset = "0xAB2480", VA = "0xAB2480")]
		add
		{
		}
		[Token(Token = "0x6000225")]
		[Address(RVA = "0xAB256C", Offset = "0xAB256C", VA = "0xAB256C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000027")]
	public event OnExtensionCallback OnExtensionEvent
	{
		[Token(Token = "0x6000226")]
		[Address(RVA = "0xAB2658", Offset = "0xAB2658", VA = "0xAB2658")]
		add
		{
		}
		[Token(Token = "0x6000227")]
		[Address(RVA = "0xAB2744", Offset = "0xAB2744", VA = "0xAB2744")]
		remove
		{
		}
	}

	[Token(Token = "0x14000028")]
	public event OnFetchWalletCallback OnFetchWalletEvent
	{
		[Token(Token = "0x6000228")]
		[Address(RVA = "0xAB2830", Offset = "0xAB2830", VA = "0xAB2830")]
		add
		{
		}
		[Token(Token = "0x6000229")]
		[Address(RVA = "0xAB291C", Offset = "0xAB291C", VA = "0xAB291C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000029")]
	public event OnWithdrawCurrencyCallback OnWithdrawCurrencyEvent
	{
		[Token(Token = "0x600022A")]
		[Address(RVA = "0xAB2A08", Offset = "0xAB2A08", VA = "0xAB2A08")]
		add
		{
		}
		[Token(Token = "0x600022B")]
		[Address(RVA = "0xAB2AF4", Offset = "0xAB2AF4", VA = "0xAB2AF4")]
		remove
		{
		}
	}

	[Token(Token = "0x1400002A")]
	public event OnConvertWalletCurrencyCallback OnConvertWalletCurrencyEvent
	{
		[Token(Token = "0x600022C")]
		[Address(RVA = "0xAB2BE0", Offset = "0xAB2BE0", VA = "0xAB2BE0")]
		add
		{
		}
		[Token(Token = "0x600022D")]
		[Address(RVA = "0xAB2CCC", Offset = "0xAB2CCC", VA = "0xAB2CCC")]
		remove
		{
		}
	}

	[Token(Token = "0x1400002B")]
	public event OnTransferWalletCurrencyCallback OnTransferWalletCurrencyEvent
	{
		[Token(Token = "0x600022E")]
		[Address(RVA = "0xAB2DB8", Offset = "0xAB2DB8", VA = "0xAB2DB8")]
		add
		{
		}
		[Token(Token = "0x600022F")]
		[Address(RVA = "0xAB2EA4", Offset = "0xAB2EA4", VA = "0xAB2EA4")]
		remove
		{
		}
	}

	[Token(Token = "0x1400002C")]
	public event OnFetchGuildCallback OnFetchGuildEvent
	{
		[Token(Token = "0x6000230")]
		[Address(RVA = "0xAB2F90", Offset = "0xAB2F90", VA = "0xAB2F90")]
		add
		{
		}
		[Token(Token = "0x6000231")]
		[Address(RVA = "0xAB307C", Offset = "0xAB307C", VA = "0xAB307C")]
		remove
		{
		}
	}

	[Token(Token = "0x1400002D")]
	public event OnFetchGuildListCallback OnFetchGuildListEvent
	{
		[Token(Token = "0x6000232")]
		[Address(RVA = "0xAB3168", Offset = "0xAB3168", VA = "0xAB3168")]
		add
		{
		}
		[Token(Token = "0x6000233")]
		[Address(RVA = "0xAB3254", Offset = "0xAB3254", VA = "0xAB3254")]
		remove
		{
		}
	}

	[Token(Token = "0x1400002E")]
	public event OnFetchedGuildMembersCallback OnFetchGuildMembersEvent
	{
		[Token(Token = "0x6000234")]
		[Address(RVA = "0xAB3340", Offset = "0xAB3340", VA = "0xAB3340")]
		add
		{
		}
		[Token(Token = "0x6000235")]
		[Address(RVA = "0xAB342C", Offset = "0xAB342C", VA = "0xAB342C")]
		remove
		{
		}
	}

	[Token(Token = "0x1400002F")]
	public event OnFetchGuildApprenticesCallback OnFetchGuildApprenticesEvent
	{
		[Token(Token = "0x6000236")]
		[Address(RVA = "0xAB3518", Offset = "0xAB3518", VA = "0xAB3518")]
		add
		{
		}
		[Token(Token = "0x6000237")]
		[Address(RVA = "0xAB3604", Offset = "0xAB3604", VA = "0xAB3604")]
		remove
		{
		}
	}

	[Token(Token = "0x14000030")]
	public event OnFetchGuildBanishedCallback OnFetchGuildBanishedEvent
	{
		[Token(Token = "0x6000238")]
		[Address(RVA = "0xAB36F0", Offset = "0xAB36F0", VA = "0xAB36F0")]
		add
		{
		}
		[Token(Token = "0x6000239")]
		[Address(RVA = "0xAB37DC", Offset = "0xAB37DC", VA = "0xAB37DC")]
		remove
		{
		}
	}

	[Token(Token = "0x14000031")]
	public event OnCreateGuildCallback OnCreateGuildEvent
	{
		[Token(Token = "0x600023A")]
		[Address(RVA = "0xAB38C8", Offset = "0xAB38C8", VA = "0xAB38C8")]
		add
		{
		}
		[Token(Token = "0x600023B")]
		[Address(RVA = "0xAB39B4", Offset = "0xAB39B4", VA = "0xAB39B4")]
		remove
		{
		}
	}

	[Token(Token = "0x14000032")]
	public event OnRequestMembershipCallback OnRequestMembershipEvent
	{
		[Token(Token = "0x600023C")]
		[Address(RVA = "0xAB3AA0", Offset = "0xAB3AA0", VA = "0xAB3AA0")]
		add
		{
		}
		[Token(Token = "0x600023D")]
		[Address(RVA = "0xAB3B8C", Offset = "0xAB3B8C", VA = "0xAB3B8C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000033")]
	public event OnPromoteMemberCallback OnPromoteMemberEvent
	{
		[Token(Token = "0x600023E")]
		[Address(RVA = "0xAB3C78", Offset = "0xAB3C78", VA = "0xAB3C78")]
		add
		{
		}
		[Token(Token = "0x600023F")]
		[Address(RVA = "0xAB3D64", Offset = "0xAB3D64", VA = "0xAB3D64")]
		remove
		{
		}
	}

	[Token(Token = "0x14000034")]
	public event OnBanishMemberCallback OnBanishMemberEvent
	{
		[Token(Token = "0x6000240")]
		[Address(RVA = "0xAB3E50", Offset = "0xAB3E50", VA = "0xAB3E50")]
		add
		{
		}
		[Token(Token = "0x6000241")]
		[Address(RVA = "0xAB3F3C", Offset = "0xAB3F3C", VA = "0xAB3F3C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000035")]
	public event OnDisbandGuildCallback OnDisbandGuildEvent
	{
		[Token(Token = "0x6000242")]
		[Address(RVA = "0xAB4028", Offset = "0xAB4028", VA = "0xAB4028")]
		add
		{
		}
		[Token(Token = "0x6000243")]
		[Address(RVA = "0xAB4114", Offset = "0xAB4114", VA = "0xAB4114")]
		remove
		{
		}
	}

	[Token(Token = "0x14000036")]
	public event OnQuitRemoveMemberCallback OnQuitRemoveMemberEvent
	{
		[Token(Token = "0x6000244")]
		[Address(RVA = "0xAB4200", Offset = "0xAB4200", VA = "0xAB4200")]
		add
		{
		}
		[Token(Token = "0x6000245")]
		[Address(RVA = "0xAB42EC", Offset = "0xAB42EC", VA = "0xAB42EC")]
		remove
		{
		}
	}

	[Token(Token = "0x14000037")]
	public event OnGetInventoryCallback OnGetInventoryEvent
	{
		[Token(Token = "0x6000246")]
		[Address(RVA = "0xAB43D8", Offset = "0xAB43D8", VA = "0xAB43D8")]
		add
		{
		}
		[Token(Token = "0x6000247")]
		[Address(RVA = "0xAB44C4", Offset = "0xAB44C4", VA = "0xAB44C4")]
		remove
		{
		}
	}

	[Token(Token = "0x14000038")]
	public event OnConsumeInventoryItemCallback OnConsumeInventoryItemEvent
	{
		[Token(Token = "0x6000248")]
		[Address(RVA = "0xAB45B0", Offset = "0xAB45B0", VA = "0xAB45B0")]
		add
		{
		}
		[Token(Token = "0x6000249")]
		[Address(RVA = "0xAB469C", Offset = "0xAB469C", VA = "0xAB469C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000039")]
	public event OnDropInventoryItemCallback OnDropInventoryItemEvent
	{
		[Token(Token = "0x600024A")]
		[Address(RVA = "0xAB4788", Offset = "0xAB4788", VA = "0xAB4788")]
		add
		{
		}
		[Token(Token = "0x600024B")]
		[Address(RVA = "0xAB4874", Offset = "0xAB4874", VA = "0xAB4874")]
		remove
		{
		}
	}

	[Token(Token = "0x1400003A")]
	public event OnGiftInventoryItemCallback OnGiftInventoryItemEvent
	{
		[Token(Token = "0x600024C")]
		[Address(RVA = "0xAB4960", Offset = "0xAB4960", VA = "0xAB4960")]
		add
		{
		}
		[Token(Token = "0x600024D")]
		[Address(RVA = "0xAB4A4C", Offset = "0xAB4A4C", VA = "0xAB4A4C")]
		remove
		{
		}
	}

	[Token(Token = "0x1400003B")]
	public event OnRedeemedCouponCallback OnRedeemedCouponEvent
	{
		[Token(Token = "0x600024E")]
		[Address(RVA = "0xAB4B38", Offset = "0xAB4B38", VA = "0xAB4B38")]
		add
		{
		}
		[Token(Token = "0x600024F")]
		[Address(RVA = "0xAB4C24", Offset = "0xAB4C24", VA = "0xAB4C24")]
		remove
		{
		}
	}

	[Token(Token = "0x1400003C")]
	public event OnRedeemedCodeCallback OnRedeemedCodeEvent
	{
		[Token(Token = "0x6000250")]
		[Address(RVA = "0xAB4D10", Offset = "0xAB4D10", VA = "0xAB4D10")]
		add
		{
		}
		[Token(Token = "0x6000251")]
		[Address(RVA = "0xAB4DFC", Offset = "0xAB4DFC", VA = "0xAB4DFC")]
		remove
		{
		}
	}

	[Token(Token = "0x1400003D")]
	public event OnPurchaseItemCallback OnPurchaseItemEvent
	{
		[Token(Token = "0x6000252")]
		[Address(RVA = "0xAB4EE8", Offset = "0xAB4EE8", VA = "0xAB4EE8")]
		add
		{
		}
		[Token(Token = "0x6000253")]
		[Address(RVA = "0xAB4FD4", Offset = "0xAB4FD4", VA = "0xAB4FD4")]
		remove
		{
		}
	}

	[Token(Token = "0x1400003E")]
	public event OnPremiumPurchaseItemCallback OnPremiumPurchaseItemEvent
	{
		[Token(Token = "0x6000254")]
		[Address(RVA = "0xAB50C0", Offset = "0xAB50C0", VA = "0xAB50C0")]
		add
		{
		}
		[Token(Token = "0x6000255")]
		[Address(RVA = "0xAB51AC", Offset = "0xAB51AC", VA = "0xAB51AC")]
		remove
		{
		}
	}

	[Token(Token = "0x1400003F")]
	public event OnCustomRequestCallback OnCustomRequestEvent
	{
		[Token(Token = "0x6000256")]
		[Address(RVA = "0xAB5298", Offset = "0xAB5298", VA = "0xAB5298")]
		add
		{
		}
		[Token(Token = "0x6000257")]
		[Address(RVA = "0xAB5384", Offset = "0xAB5384", VA = "0xAB5384")]
		remove
		{
		}
	}

	[Token(Token = "0x14000040")]
	public event OnRegisterAnalyticIdCallback OnRegisterAnalyticIdEvent
	{
		[Token(Token = "0x6000258")]
		[Address(RVA = "0xAB5470", Offset = "0xAB5470", VA = "0xAB5470")]
		add
		{
		}
		[Token(Token = "0x6000259")]
		[Address(RVA = "0xAB555C", Offset = "0xAB555C", VA = "0xAB555C")]
		remove
		{
		}
	}

	[Token(Token = "0x60001D6")]
	[Address(RVA = "0xAAB070", Offset = "0xAAB070", VA = "0xAAB070")]
	public MirrorsSdk()
	{
	}

	[Token(Token = "0x60001D7")]
	[Address(RVA = "0xAAD52C", Offset = "0xAAD52C", VA = "0xAAD52C")]
	public void Custom(RequestMode requestMode, string requestUrl, object requestBody, [Optional] Action<bool, Dictionary<string, object>, RequestErrorCode> callback, bool useCognito = false, string cognitoToken = "")
	{
	}

	[Token(Token = "0x60001D8")]
	[Address(RVA = "0xAAD9A8", Offset = "0xAAD9A8", VA = "0xAAD9A8")]
	public void CustomCAS(RequestMode requestMode, string requestUrl, object requestBody, [Optional] Action<bool, Dictionary<string, object>, RequestErrorCode> callback, bool useCas = false)
	{
	}

	[Token(Token = "0x60001DF")]
	[Address(RVA = "0xAAE098", Offset = "0xAAE098", VA = "0xAAE098")]
	public void SubmitSweepstakesParticipation(string email, Action<bool> onComplete)
	{
	}

	[Token(Token = "0x60001E0")]
	[Address(RVA = "0xAAE1C8", Offset = "0xAAE1C8", VA = "0xAAE1C8")]
	public void GetQuantityLeft(string id, Action<RequestResult, LimitedQuantityRequests.GetQuantityLeftRequest> onComplete)
	{
	}

	[Token(Token = "0x60001E1")]
	[Address(RVA = "0xAAE2F8", Offset = "0xAAE2F8", VA = "0xAAE2F8")]
	public void DecreaseLimitedQuantity(string id, [Optional] Action<RequestResult, LimitedQuantityRequests.DecreaseQuantityLeftRequest> onComplete)
	{
	}

	[Token(Token = "0x60001E2")]
	[Address(RVA = "0xAAE428", Offset = "0xAAE428", VA = "0xAAE428")]
	public bool UploadSingleScoreToExtensions(string leaderboardName, long score, long spent)
	{
		return default;
	}

	[Token(Token = "0x60001E3")]
	[Address(RVA = "0xAAE588", Offset = "0xAAE588", VA = "0xAAE588")]
	public bool ClaimRewardsForLeaderboards()
	{
		return default;
	}

	[Token(Token = "0x60001E4")]
	[Address(RVA = "0xAAE688", Offset = "0xAAE688", VA = "0xAAE688")]
	private void OnUploadSingleScoreToExtensionsCompleted(RequestResult result, PostScoreToExtensionsRequest request)
	{
	}

	[Token(Token = "0x60001E5")]
	[Address(RVA = "0xAAEA44", Offset = "0xAAEA44", VA = "0xAAEA44")]
	private void OnClaimRewardsCompleted(RequestResult result, ClaimRewardForLeaderboardsOnExtensionsRequest request)
	{
	}

	[Token(Token = "0x60001E6")]
	public void ValidateFacebookPurchase<T>(string receipt, string analyticsUserId, float localPrice, string localCurrency, T purchaseItem, [Optional] Dictionary<string, object> customPerAnalyticsData) where T : class
	{
	}

	[Token(Token = "0x60001E7")]
	public void ValidateFacebookSubscription<T>(string receipt, string analyticsUserId, float localPrice, string localCurrency, T purchaseItem, string transactionId, [Optional] Dictionary<string, object> customPerAnalyticsData) where T : class
	{
	}

	[Token(Token = "0x600025B")]
	[Address(RVA = "0xAB5708", Offset = "0xAB5708", VA = "0xAB5708")]
	public static bool Exists()
	{
		return default;
	}

	[Token(Token = "0x600025C")]
	[Address(RVA = "0xAA317C", Offset = "0xAA317C", VA = "0xAA317C")]
	public static void Teardown()
	{
	}

	[Token(Token = "0x6000267")]
	[Address(RVA = "0xAB5648", Offset = "0xAB5648", VA = "0xAB5648")]
	private void Initialize()
	{
	}

	[Token(Token = "0x6000268")]
	[Address(RVA = "0xAB5964", Offset = "0xAB5964", VA = "0xAB5964")]
	public void LoginAsGuest()
	{
	}

	[Token(Token = "0x6000269")]
	[Address(RVA = "0xAB5A60", Offset = "0xAB5A60", VA = "0xAB5A60")]
	private void OnGuestLoginCompleted(RequestResult result, GuestLoginRequest request)
	{
	}

	[Token(Token = "0x600026A")]
	[Address(RVA = "0xAB5D04", Offset = "0xAB5D04", VA = "0xAB5D04")]
	public void FetchPlayerInfo()
	{
	}

	[Token(Token = "0x600026B")]
	[Address(RVA = "0xAB5DFC", Offset = "0xAB5DFC", VA = "0xAB5DFC")]
	private void OnFetchPlayerInforCompleted(RequestResult result, FetchPlayerInfoRequest request)
	{
	}

	[Token(Token = "0x600026C")]
	[Address(RVA = "0xAB5E64", Offset = "0xAB5E64", VA = "0xAB5E64")]
	public bool IsInLoggingInFBProcess()
	{
		return default;
	}

	[Token(Token = "0x600026D")]
	[Address(RVA = "0xAB5E80", Offset = "0xAB5E80", VA = "0xAB5E80")]
	private void OnLoginInvalidated()
	{
	}

	[Token(Token = "0x600026E")]
	[Address(RVA = "0xAB60C0", Offset = "0xAB60C0", VA = "0xAB60C0")]
	public void UpdateFriendList(string[] playersIdToAdd)
	{
	}

	[Token(Token = "0x600026F")]
	[Address(RVA = "0xAB61C0", Offset = "0xAB61C0", VA = "0xAB61C0")]
	private void OnUpdateFriendListCompleted(RequestResult result, AddNewFriendRequest request)
	{
	}

	[Token(Token = "0x6000270")]
	[Address(RVA = "0xAB64CC", Offset = "0xAB64CC", VA = "0xAB64CC")]
	public void DownloadFriendList(bool includePublicStates = true, string providers = "facebook")
	{
	}

	[Token(Token = "0x6000271")]
	[Address(RVA = "0xAB65D4", Offset = "0xAB65D4", VA = "0xAB65D4")]
	private void OnDownloadFriendListCompleted(RequestResult result, GetFriendsRequest request)
	{
	}

	[Token(Token = "0x6000272")]
	[Address(RVA = "0xAB66D0", Offset = "0xAB66D0", VA = "0xAB66D0")]
	public void GetMessagesList(int limit, string tag = "", bool includeRead = true, bool useNextPage = false)
	{
	}

	[Token(Token = "0x6000273")]
	[Address(RVA = "0xAB67F0", Offset = "0xAB67F0", VA = "0xAB67F0")]
	private void OnGetMessagesListCompleted(RequestResult result, GetMessagesRequest request)
	{
	}

	[Token(Token = "0x6000274")]
	[Address(RVA = "0xAB6C04", Offset = "0xAB6C04", VA = "0xAB6C04")]
	public void PostMessage(List<string> recipients, string tag, Dictionary<string, object> message, bool social = false)
	{
	}

	[Token(Token = "0x6000275")]
	[Address(RVA = "0xAB6D24", Offset = "0xAB6D24", VA = "0xAB6D24")]
	private void OnPostMessageCompleted(RequestResult result, PostMessageRequest request)
	{
	}

	[Token(Token = "0x6000276")]
	[Address(RVA = "0xAB6E14", Offset = "0xAB6E14", VA = "0xAB6E14")]
	public bool UploadMultipleScores(string[] leaderboardNames, int[] scores)
	{
		return default;
	}

	[Token(Token = "0x6000277")]
	[Address(RVA = "0xAB6F3C", Offset = "0xAB6F3C", VA = "0xAB6F3C")]
	private void OnUploadMultipleScoresCompleted(RequestResult result, PostMassScoreRequest request)
	{
	}

	[Token(Token = "0x6000278")]
	[Address(RVA = "0xAB6FB0", Offset = "0xAB6FB0", VA = "0xAB6FB0")]
	public bool UploadSingleScore(string leaderboardName, int score)
	{
		return default;
	}

	[Token(Token = "0x6000279")]
	[Address(RVA = "0xAB7104", Offset = "0xAB7104", VA = "0xAB7104")]
	private void OnUploadSingleScoreCompleted(RequestResult result, PostScoreRequest request)
	{
	}

	[Token(Token = "0x600027A")]
	[Address(RVA = "0xAB716C", Offset = "0xAB716C", VA = "0xAB716C")]
	public void RequestSingleLeaderboard(string leaderboardId)
	{
	}

	[Token(Token = "0x600027B")]
	[Address(RVA = "0xAB726C", Offset = "0xAB726C", VA = "0xAB726C")]
	private void OnGetSingleLeaderboardRequestCompleted(RequestResult result, FetchSingleLeaderboardRequest request)
	{
	}

	[Token(Token = "0x600027C")]
	[Address(RVA = "0xAB73DC", Offset = "0xAB73DC", VA = "0xAB73DC")]
	public void RequestAllLeaderboards()
	{
	}

	[Token(Token = "0x600027D")]
	[Address(RVA = "0xAB74D4", Offset = "0xAB74D4", VA = "0xAB74D4")]
	private void OnGetAllLeaderboardsCompleted(RequestResult result, FetchAllLeaderboardsRequest request)
	{
	}

	[Token(Token = "0x600027E")]
	[Address(RVA = "0xAB7890", Offset = "0xAB7890", VA = "0xAB7890")]
	public void RequestLeaderboard(string leaderboard, out int currentID, int maxEntries = 10, bool includeCurrentPlayer = true, bool sortAndRank = true, int playerBestScore = 0)
	{
	}

	[Token(Token = "0x600027F")]
	[Address(RVA = "0xAB7A40", Offset = "0xAB7A40", VA = "0xAB7A40")]
	private void OnRequestLeaderboard(RequestResult result, FetchLeaderboardRequest request)
	{
	}

	[Token(Token = "0x6000280")]
	[Address(RVA = "0xAB857C", Offset = "0xAB857C", VA = "0xAB857C")]
	public void RequestVersionConfig(MirrorsConst.GamePlatforms platformId)
	{
	}

	[Token(Token = "0x6000281")]
	[Address(RVA = "0xAB869C", Offset = "0xAB869C", VA = "0xAB869C")]
	private void OnVersionConfigRequested(RequestResult result, VersionConfigRequest request)
	{
	}

	[Token(Token = "0x6000282")]
	[Address(RVA = "0xAB87D4", Offset = "0xAB87D4", VA = "0xAB87D4")]
	public void CallExtensionAction(string extNamespace, string extAction, [Optional] Dictionary<string, object> extBody)
	{
	}

	[Token(Token = "0x6000283")]
	[Address(RVA = "0xAB88EC", Offset = "0xAB88EC", VA = "0xAB88EC")]
	private void OnExtensionRequested(RequestResult result, ExtensionRequest request)
	{
	}

	[Token(Token = "0x6000284")]
	[Address(RVA = "0xAB8C0C", Offset = "0xAB8C0C", VA = "0xAB8C0C")]
	public void CallFetchWallet(string currency = "")
	{
	}

	[Token(Token = "0x6000285")]
	[Address(RVA = "0xAB8D0C", Offset = "0xAB8D0C", VA = "0xAB8D0C")]
	private void OnFetchWalletRequested(RequestResult result, FetchWalletRequest request)
	{
	}

	[Token(Token = "0x6000286")]
	[Address(RVA = "0xAB8FF4", Offset = "0xAB8FF4", VA = "0xAB8FF4")]
	public void WithdrawCurrencyFromWallet(string currency, uint amount, string reason)
	{
	}

	[Token(Token = "0x6000287")]
	[Address(RVA = "0xAB910C", Offset = "0xAB910C", VA = "0xAB910C")]
	private void OnWithdrawCurrencyRequested(RequestResult result, WithdrawCurrencyRequest request)
	{
	}

	[Token(Token = "0x6000288")]
	[Address(RVA = "0xAB91A0", Offset = "0xAB91A0", VA = "0xAB91A0")]
	public void ConvertWalletCurrency(string sourceCurrency, string targetCurrency, uint amount)
	{
	}

	[Token(Token = "0x6000289")]
	[Address(RVA = "0xAB92B8", Offset = "0xAB92B8", VA = "0xAB92B8")]
	private void OnConvertWalletCurrencyRequested(RequestResult result, ConvertCurrencyRequest request)
	{
	}

	[Token(Token = "0x600028A")]
	[Address(RVA = "0xAB95A0", Offset = "0xAB95A0", VA = "0xAB95A0")]
	public void TransferWalletCurrency(string currency, uint amount, string userId)
	{
	}

	[Token(Token = "0x600028B")]
	[Address(RVA = "0xAB96B8", Offset = "0xAB96B8", VA = "0xAB96B8")]
	private void OnTransferWalletCurrencyRequested(RequestResult result, TransferWalletCurrencyRequest request)
	{
	}

	[Token(Token = "0x600028C")]
	[Address(RVA = "0xAB974C", Offset = "0xAB974C", VA = "0xAB974C")]
	public void FetchGuild(string guildId = "")
	{
	}

	[Token(Token = "0x600028D")]
	[Address(RVA = "0xAB984C", Offset = "0xAB984C", VA = "0xAB984C")]
	private void OnFetchGuildRequested(RequestResult result, FetchGuildRequest request)
	{
	}

	[Token(Token = "0x600028E")]
	[Address(RVA = "0xAB9B34", Offset = "0xAB9B34", VA = "0xAB9B34")]
	public void FetchGuildList()
	{
	}

	[Token(Token = "0x600028F")]
	[Address(RVA = "0xAB9C2C", Offset = "0xAB9C2C", VA = "0xAB9C2C")]
	private void OnFetchGuildListRequested(RequestResult result, FetchGuildListRequest request)
	{
	}

	[Token(Token = "0x6000290")]
	[Address(RVA = "0xAB9F14", Offset = "0xAB9F14", VA = "0xAB9F14")]
	public void FetchGuildMembers(string guildId)
	{
	}

	[Token(Token = "0x6000291")]
	[Address(RVA = "0xABA014", Offset = "0xABA014", VA = "0xABA014")]
	private void OnFetchGuildMembersRequested(RequestResult result, FetchGuildMembersRequest request)
	{
	}

	[Token(Token = "0x6000292")]
	[Address(RVA = "0xABA2FC", Offset = "0xABA2FC", VA = "0xABA2FC")]
	public void FetchGuildApprentices(string guildId)
	{
	}

	[Token(Token = "0x6000293")]
	[Address(RVA = "0xABA3FC", Offset = "0xABA3FC", VA = "0xABA3FC")]
	private void OnFetchGuildApprenticesRequested(RequestResult result, FetchGuildApprenticesRequest request)
	{
	}

	[Token(Token = "0x6000294")]
	[Address(RVA = "0xABA6E4", Offset = "0xABA6E4", VA = "0xABA6E4")]
	public void FetchGuildBanished(string guildId)
	{
	}

	[Token(Token = "0x6000295")]
	[Address(RVA = "0xABA7E4", Offset = "0xABA7E4", VA = "0xABA7E4")]
	private void OnFetchGuildBanishedRequested(RequestResult result, FetchGuildBanishedRequest request)
	{
	}

	[Token(Token = "0x6000296")]
	[Address(RVA = "0xABAACC", Offset = "0xABAACC", VA = "0xABAACC")]
	public void CreateGuildRequest(string customData = "")
	{
	}

	[Token(Token = "0x6000297")]
	[Address(RVA = "0xABABCC", Offset = "0xABABCC", VA = "0xABABCC")]
	private void OnCreateGuildRequested(RequestResult result, CreateGuildRequest request)
	{
	}

	[Token(Token = "0x6000298")]
	[Address(RVA = "0xABAEB4", Offset = "0xABAEB4", VA = "0xABAEB4")]
	public void RequestMembershipRequest(string guildId)
	{
	}

	[Token(Token = "0x6000299")]
	[Address(RVA = "0xABAFB4", Offset = "0xABAFB4", VA = "0xABAFB4")]
	private void OnRequestMembershipRequested(RequestResult result, RequestMembershipRequest request)
	{
	}

	[Token(Token = "0x600029A")]
	[Address(RVA = "0xABB01C", Offset = "0xABB01C", VA = "0xABB01C")]
	public void PromoteMemberRequest(string userId, MirrorsConst.GuildRoles role)
	{
	}

	[Token(Token = "0x600029B")]
	[Address(RVA = "0xABB124", Offset = "0xABB124", VA = "0xABB124")]
	private void OnPromoteMemberRequested(RequestResult result, PromoteMemberRequest request)
	{
	}

	[Token(Token = "0x600029C")]
	[Address(RVA = "0xABB18C", Offset = "0xABB18C", VA = "0xABB18C")]
	public void BanishMemberRequest(string userId)
	{
	}

	[Token(Token = "0x600029D")]
	[Address(RVA = "0xABB28C", Offset = "0xABB28C", VA = "0xABB28C")]
	private void OnBanishMemberRequested(RequestResult result, BanishMemberRequest request)
	{
	}

	[Token(Token = "0x600029E")]
	[Address(RVA = "0xABB530", Offset = "0xABB530", VA = "0xABB530")]
	public void DisbandGuildRequest()
	{
	}

	[Token(Token = "0x600029F")]
	[Address(RVA = "0xABB628", Offset = "0xABB628", VA = "0xABB628")]
	private void OnDisbandGuildRequested(RequestResult result, DisbandGuildRequest request)
	{
	}

	[Token(Token = "0x60002A0")]
	[Address(RVA = "0xABB8CC", Offset = "0xABB8CC", VA = "0xABB8CC")]
	public void QuitRemoveMemberRequest(string userId)
	{
	}

	[Token(Token = "0x60002A1")]
	[Address(RVA = "0xABB9CC", Offset = "0xABB9CC", VA = "0xABB9CC")]
	private void OnQuitRemoveMemberRequested(RequestResult result, QuitRemoveMemberRequest request)
	{
	}

	[Token(Token = "0x60002A2")]
	[Address(RVA = "0xABBA34", Offset = "0xABBA34", VA = "0xABBA34")]
	public void GetInventory()
	{
	}

	[Token(Token = "0x60002A3")]
	[Address(RVA = "0xABBB2C", Offset = "0xABBB2C", VA = "0xABBB2C")]
	private void OnGetInventorySucceeded(RequestResult result, GetInventoryRequest request)
	{
	}

	[Token(Token = "0x60002A4")]
	[Address(RVA = "0xABBE74", Offset = "0xABBE74", VA = "0xABBE74")]
	public void ConsumeInventoryItem(string itemId)
	{
	}

	[Token(Token = "0x60002A5")]
	[Address(RVA = "0xABBF74", Offset = "0xABBF74", VA = "0xABBF74")]
	private void OnConsumeInventoryItemSucceeded(RequestResult result, ConsumeInventoryItemRequest request)
	{
	}

	[Token(Token = "0x60002A6")]
	[Address(RVA = "0xABC25C", Offset = "0xABC25C", VA = "0xABC25C")]
	public void DropInventoryItem(string itemId, uint quantity)
	{
	}

	[Token(Token = "0x60002A7")]
	[Address(RVA = "0xABC364", Offset = "0xABC364", VA = "0xABC364")]
	private void OnDropInventoryItemSucceeded(RequestResult result, DropInventoryItemRequest request)
	{
	}

	[Token(Token = "0x60002A8")]
	[Address(RVA = "0xABC650", Offset = "0xABC650", VA = "0xABC650")]
	public void GiftInventoryItem(string userId, List<InventoryData> items)
	{
	}

	[Token(Token = "0x60002A9")]
	[Address(RVA = "0xABC758", Offset = "0xABC758", VA = "0xABC758")]
	private void OnGiftInventoryItemSucceeded(RequestResult result, GiftInventoryItemRequest request)
	{
	}

	[Token(Token = "0x60002AA")]
	[Address(RVA = "0xABC9FC", Offset = "0xABC9FC", VA = "0xABC9FC")]
	public void RedeemCode(string codeId, [Optional] string claimerId)
	{
	}

	[Token(Token = "0x60002AB")]
	[Address(RVA = "0xABCB04", Offset = "0xABCB04", VA = "0xABCB04")]
	public void OnRedeemedCodeSucceeded(RequestResult result, RedeemCodeRequest request)
	{
	}

	[Token(Token = "0x60002AC")]
	[Address(RVA = "0xABCBD0", Offset = "0xABCBD0", VA = "0xABCBD0")]
	public void RedeemCoupon(string couponId)
	{
	}

	[Token(Token = "0x60002AD")]
	[Address(RVA = "0xABCCD0", Offset = "0xABCCD0", VA = "0xABCCD0")]
	public void OnRedeemedCouponSucceeded(RequestResult result, RedeemCouponRequest request)
	{
	}

	[Token(Token = "0x60002AE")]
	[Address(RVA = "0xABCD64", Offset = "0xABCD64", VA = "0xABCD64")]
	public void CustomRequest(RequestMode verb, string url, [Optional] Dictionary<string, object> body, [Optional] Dictionary<string, object> urlParam, int conditionFlags = 0)
	{
	}

	[Token(Token = "0x60002AF")]
	[Address(RVA = "0xABCE68", Offset = "0xABCE68", VA = "0xABCE68")]
	public void CustomRequest(RequestMode verb, string url, [Optional] object body, [Optional] object urlParam, int conditionFlags = 0)
	{
	}

	[Token(Token = "0x60002B0")]
	[Address(RVA = "0xABCF30", Offset = "0xABCF30", VA = "0xABCF30")]
	private void OnCustomRequestSucceeded(RequestResult result, CustomRequest request)
	{
	}

	[Token(Token = "0x60002B1")]
	[Address(RVA = "0xABD250", Offset = "0xABD250", VA = "0xABD250")]
	public bool SendPushNotifToPlayer(Player player, string message, string title, bool filterFriends, string notificationId, List<long> schedule, params string[] args)
	{
		return default;
	}

	[Token(Token = "0x60002B2")]
	[Address(RVA = "0xABD640", Offset = "0xABD640", VA = "0xABD640")]
	public bool NotifyAllFriends(string message, string title, bool filterFriends, string notificationId, List<long> schedule, params string[] args)
	{
		return default;
	}

	[Token(Token = "0x60002B3")]
	[Address(RVA = "0xABD8C8", Offset = "0xABD8C8", VA = "0xABD8C8")]
	public void SubscribeSelf(string registrationId)
	{
	}

	[Token(Token = "0x60002B4")]
	[Address(RVA = "0xABDBFC", Offset = "0xABDBFC", VA = "0xABDBFC")]
	public void SubscribeSelf()
	{
	}

	[Token(Token = "0x60002B5")]
	[Address(RVA = "0xABDAFC", Offset = "0xABDAFC", VA = "0xABDAFC")]
	private void RegisterSubscriber(Subscriber subscriber)
	{
	}

	[Token(Token = "0x60002B6")]
	[Address(RVA = "0xABDCF0", Offset = "0xABDCF0", VA = "0xABDCF0")]
	private void OnRegistrationCompleted(RequestResult result, RegisterSubscriberRequest request)
	{
	}

	[Token(Token = "0x60002B7")]
	[Address(RVA = "0xABD990", Offset = "0xABD990", VA = "0xABD990")]
	private Subscriber SetupSubscriber(string mirrorsId, string registrationId = "", string localeCode = "en")
	{
		return null;
	}

	[Token(Token = "0x60002B8")]
	[Address(RVA = "0xABDE14", Offset = "0xABDE14", VA = "0xABDE14")]
	public void SubscribePlayerToEvent(Subscriber subscriber, string eventName, bool ignoreMsg = false)
	{
	}

	[Token(Token = "0x60002B9")]
	[Address(RVA = "0xABDF2C", Offset = "0xABDF2C", VA = "0xABDF2C")]
	private void OnRequestSubscribedToEvent(RequestResult result, SubscribeToEventRequest request)
	{
	}

	[Token(Token = "0x60002BA")]
	[Address(RVA = "0xABDF30", Offset = "0xABDF30", VA = "0xABDF30")]
	public void UpdateSubscriber(Subscriber subscriber)
	{
	}

	[Token(Token = "0x60002BB")]
	[Address(RVA = "0xABE030", Offset = "0xABE030", VA = "0xABE030")]
	private void OnRequestUpdatedSubscriber(RequestResult result, UpdateSubscriberRequest request)
	{
	}

	[Token(Token = "0x60002BC")]
	[Address(RVA = "0xABD540", Offset = "0xABD540", VA = "0xABD540")]
	public void PushDirectNotif(PushDirectNotification notif)
	{
	}

	[Token(Token = "0x60002BD")]
	[Address(RVA = "0xABE0A4", Offset = "0xABE0A4", VA = "0xABE0A4")]
	private void OnPushDirectNotifCompleted(RequestResult result, PushDirectNotifRequest request)
	{
	}

	[Token(Token = "0x60002BE")]
	[Address(RVA = "0xABE118", Offset = "0xABE118", VA = "0xABE118")]
	public void PushEvent(string eventName, PushdPayload payload)
	{
	}

	[Token(Token = "0x60002BF")]
	[Address(RVA = "0xABE220", Offset = "0xABE220", VA = "0xABE220")]
	private void OnPushEventCompleted(RequestResult result, PushEventRequest request)
	{
	}

	[Token(Token = "0x60002C0")]
	public void ValidateIosPurchase<T>(string receipt, string analyticsUserId, float localPrice, string localCurrency, T purchaseItem, string transactionId, [Optional] Dictionary<string, object> customPerAnalyticsData) where T : class
	{
	}

	[Token(Token = "0x60002C1")]
	public void ValidateGooglePurchase<T>(string signature, string data, string analyticsUserId, float localPrice, string localCurrency, T purchaseItem, [Optional] Dictionary<string, object> customPerAnalyticsData) where T : class
	{
	}

	[Token(Token = "0x60002C2")]
	public void ValidateAmazonPurchase<T>(string receipt, string amazonCustomerId, string analyticsUserId, float localPrice, string localCurrency, T purchaseItem, [Optional] Dictionary<string, object> customPerAnalyticsData) where T : class
	{
	}

	[Token(Token = "0x60002C3")]
	public void ValidateIosSubscription<T>(string receipt, string analyticsUserId, float localPrice, string localCurrency, T purchaseItem, string transactionId, [Optional] Dictionary<string, object> customPerAnalyticsData) where T : class
	{
	}

	[Token(Token = "0x60002C4")]
	public void ValidateGoogleSubscription<T>(string packageName, string productId, string receipt, string analyticsUserId, float localPrice, string localCurrency, T purchaseItem, [Optional] Dictionary<string, object> customPerAnalyticsData) where T : class
	{
	}

	[Token(Token = "0x60002C5")]
	public void ValidateAmazonSubscription<T>(string receipt, string amazonCustomerId, string analyticsUserId, float localPrice, string localCurrency, T purchaseItem, [Optional] Dictionary<string, object> customPerAnalyticsData) where T : class
	{
	}

	[Token(Token = "0x60002C6")]
	private void OnPurchaseValidationCompleted<PlatformTypeRequest, PurchaseItemClass>(RequestResult result, BasePurchaseValidationRequest<PlatformTypeRequest> request) where PlatformTypeRequest : BasePurchaseValidationRequest<PlatformTypeRequest> where PurchaseItemClass : class
	{
	}

	[Token(Token = "0x60002C7")]
	private void OnSubscriptionValidationCompleted<PlatformTypeRequest, PurchaseItemClass>(RequestResult result, BaseSubscriptionValidationRequest<PlatformTypeRequest> request) where PlatformTypeRequest : BaseSubscriptionValidationRequest<PlatformTypeRequest> where PurchaseItemClass : class
	{
	}

	[Token(Token = "0x60002C8")]
	[Address(RVA = "0xABE294", Offset = "0xABE294", VA = "0xABE294")]
	public void PremiumPurchaseIOSItem(string itemId, uint oldQuantity, uint wantedQuantity, string receipt, string analyticsUserId, float localPrice, string localCurrency)
	{
	}

	[Token(Token = "0x60002C9")]
	[Address(RVA = "0xABE3DC", Offset = "0xABE3DC", VA = "0xABE3DC")]
	private void OnPremiumPurchaseIOSCompleted(RequestResult result, PremiumPurchaseRequest request)
	{
	}

	[Token(Token = "0x60002CA")]
	[Address(RVA = "0xABE470", Offset = "0xABE470", VA = "0xABE470")]
	public void PremiumPurchaseAndroidItem(string itemId, uint oldQuantity, uint wantedQuantity, string data, string signature, string analyticsUserId, float localPrice, string localCurrency)
	{
	}

	[Token(Token = "0x60002CB")]
	[Address(RVA = "0xABE5D0", Offset = "0xABE5D0", VA = "0xABE5D0")]
	private void OnPremiumPurchaseAndroidCompleted(RequestResult result, PremiumPurchaseRequest request)
	{
	}

	[Token(Token = "0x60002CC")]
	[Address(RVA = "0xABE664", Offset = "0xABE664", VA = "0xABE664")]
	public void PurchaseItem(string itemId, uint oldQuantity, uint wantedQuantity, string currencyType)
	{
	}

	[Token(Token = "0x60002CD")]
	[Address(RVA = "0xABE784", Offset = "0xABE784", VA = "0xABE784")]
	private void OnPurchaseItemCompleted(RequestResult result, PurchaseItemRequest request)
	{
	}

	[Token(Token = "0x60002CE")]
	[Address(RVA = "0xABE818", Offset = "0xABE818", VA = "0xABE818")]
	public void FetchAllPlayerAchievements()
	{
	}

	[Token(Token = "0x60002CF")]
	[Address(RVA = "0xABE910", Offset = "0xABE910", VA = "0xABE910")]
	private void OnFetchAllPlayerAchievementsComplete(RequestResult result, FetchAllPlayerAchievementsRequest request)
	{
	}

	[Token(Token = "0x60002D0")]
	[Address(RVA = "0xABEC54", Offset = "0xABEC54", VA = "0xABEC54")]
	public void IncrementAchievement(PlayerAchievement achievement, int stepsToIncrement)
	{
	}

	[Token(Token = "0x60002D1")]
	[Address(RVA = "0xABED5C", Offset = "0xABED5C", VA = "0xABED5C")]
	private void OnIncrementAchievementComplete(RequestResult result, IncrementAchievementRequest request)
	{
	}

	[Token(Token = "0x60002D2")]
	[Address(RVA = "0xABF0F4", Offset = "0xABF0F4", VA = "0xABF0F4")]
	public void SetAchievementSteps(PlayerAchievement achievement, int steps)
	{
	}

	[Token(Token = "0x60002D3")]
	[Address(RVA = "0xABF1FC", Offset = "0xABF1FC", VA = "0xABF1FC")]
	private void OnSetAchievementStepsComplete(RequestResult result, SetAchievementStepsRequest request)
	{
	}

	[Token(Token = "0x60002D4")]
	[Address(RVA = "0xABF31C", Offset = "0xABF31C", VA = "0xABF31C")]
	public void RevealAchivement(PlayerAchievement achievement)
	{
	}

	[Token(Token = "0x60002D5")]
	[Address(RVA = "0xABF41C", Offset = "0xABF41C", VA = "0xABF41C")]
	private void OnRevealAchievementComplete(RequestResult result, RevealAchievementRequest request)
	{
	}

	[Token(Token = "0x60002D6")]
	[Address(RVA = "0xABF550", Offset = "0xABF550", VA = "0xABF550")]
	public void SaveState(State state)
	{
	}

	[Token(Token = "0x60002D7")]
	[Address(RVA = "0xABF608", Offset = "0xABF608", VA = "0xABF608")]
	private void OnSaveStateComplete(RequestResult result, UpdatePlayerStateRequest request)
	{
	}

	[Token(Token = "0x60002D8")]
	[Address(RVA = "0xABF69C", Offset = "0xABF69C", VA = "0xABF69C")]
	public void SaveStates(List<State> states)
	{
	}

	[Token(Token = "0x60002D9")]
	[Address(RVA = "0xABF754", Offset = "0xABF754", VA = "0xABF754")]
	private void OnSaveStatesComplete(RequestResult result, UpdatePlayerStatesRequest request)
	{
	}

	[Token(Token = "0x60002DA")]
	[Address(RVA = "0xABF7E8", Offset = "0xABF7E8", VA = "0xABF7E8")]
	public void LoadState(string stateKey)
	{
	}

	[Token(Token = "0x60002DB")]
	[Address(RVA = "0xABF8A0", Offset = "0xABF8A0", VA = "0xABF8A0")]
	private void OnLoadStateComplete(RequestResult result, FetchPlayerStateRequest request)
	{
	}

	[Token(Token = "0x60002DC")]
	[Address(RVA = "0xABF934", Offset = "0xABF934", VA = "0xABF934")]
	public void LoadAllStates([Optional] string playerId)
	{
	}

	[Token(Token = "0x60002DD")]
	[Address(RVA = "0xABF9EC", Offset = "0xABF9EC", VA = "0xABF9EC")]
	private void OnLoadAllStatesComplete(RequestResult result, FetchAllPlayerStatesRequest request)
	{
	}

	[Token(Token = "0x60002DE")]
	[Address(RVA = "0xABFA80", Offset = "0xABFA80", VA = "0xABFA80")]
	public void SaveState(SplinteredState state)
	{
	}

	[Token(Token = "0x60002DF")]
	[Address(RVA = "0xABFB38", Offset = "0xABFB38", VA = "0xABFB38")]
	private void OnSaveStateComplete(RequestResult result, UpdateSingleSplinteredStateRequest request)
	{
	}

	[Token(Token = "0x60002E0")]
	[Address(RVA = "0xABFBCC", Offset = "0xABFBCC", VA = "0xABFBCC")]
	public void SaveStates(List<SplinteredState> states)
	{
	}

	[Token(Token = "0x60002E1")]
	[Address(RVA = "0xABFC84", Offset = "0xABFC84", VA = "0xABFC84")]
	private void OnSaveStatesComplete(RequestResult result, UpdateMultipleSplinteredStatesRequest request)
	{
	}

	[Token(Token = "0x60002E2")]
	[Address(RVA = "0xABFD18", Offset = "0xABFD18", VA = "0xABFD18")]
	public void LoadState(string stateName, string objectId, string segment = "")
	{
	}

	[Token(Token = "0x60002E3")]
	[Address(RVA = "0xABFDE8", Offset = "0xABFDE8", VA = "0xABFDE8")]
	private void OnLoadStateComplete(RequestResult result, GetSingleSplinteredStateRequest request)
	{
	}

	[Token(Token = "0x60002E4")]
	[Address(RVA = "0xABFE7C", Offset = "0xABFE7C", VA = "0xABFE7C")]
	public void LoadStates(string stateName, string segment = "")
	{
	}

	[Token(Token = "0x60002E5")]
	[Address(RVA = "0xABFF3C", Offset = "0xABFF3C", VA = "0xABFF3C")]
	private void OnLoadStatesComplete(RequestResult result, GetMultipleSplinteredStatesRequest request)
	{
	}

	[Token(Token = "0x60002E6")]
	[Address(RVA = "0xABFFD0", Offset = "0xABFFD0", VA = "0xABFFD0")]
	public void RegisterAnalyticId(string analyticId, string platform)
	{
	}

	[Token(Token = "0x60002E7")]
	[Address(RVA = "0xAC00D8", Offset = "0xAC00D8", VA = "0xAC00D8")]
	private void OnRegisterAnalyticIdCompleted(RequestResult result, RegisterAnalyticIdRequest request)
	{
	}

	[Token(Token = "0x60002E8")]
	[Address(RVA = "0xAC0140", Offset = "0xAC0140", VA = "0xAC0140")]
	public void RequestConfig(string key, BaseRequest<Bhvr.ResourceManager.Mirrors.ConfigRequest>.OnCompletedHandler completedHanlder)
	{
	}

	[Token(Token = "0x60002EA")]
	[Address(RVA = "0xAC02B0", Offset = "0xAC02B0", VA = "0xAC02B0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ADE4", Offset = "0x81ADE4")]
	private static void _003COnUploadSingleScoreToExtensionsEvent_003Em__0(bool P_0, Dictionary<string, object> P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x60002EB")]
	[Address(RVA = "0xAC02B4", Offset = "0xAC02B4", VA = "0xAC02B4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81ADF4", Offset = "0x81ADF4")]
	private static void _003COnLeaderboardClaimsListEvent_003Em__1(bool P_0, Dictionary<string, object> P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x60002EC")]
	[Address(RVA = "0xAC02B8", Offset = "0xAC02B8", VA = "0xAC02B8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AE04", Offset = "0x81AE04")]
	private static void _003COnGuestLoginEvent_003Em__2(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x60002ED")]
	[Address(RVA = "0xAC02BC", Offset = "0xAC02BC", VA = "0xAC02BC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AE14", Offset = "0x81AE14")]
	private static void _003COnFetchPlayerInfoEvent_003Em__3(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x60002EE")]
	[Address(RVA = "0xAC02C0", Offset = "0xAC02C0", VA = "0xAC02C0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AE24", Offset = "0x81AE24")]
	private static void _003COnLoginInvalidatedEvent_003Em__4(RequestErrorCode P_0)
	{
	}

	[Token(Token = "0x60002EF")]
	[Address(RVA = "0xAC02C4", Offset = "0xAC02C4", VA = "0xAC02C4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AE34", Offset = "0x81AE34")]
	private static void _003COnVersionConfigEvent_003Em__5(bool P_0, string P_1, string P_2, RequestErrorCode P_3)
	{
	}

	[Token(Token = "0x60002F0")]
	[Address(RVA = "0xAC02C8", Offset = "0xAC02C8", VA = "0xAC02C8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AE44", Offset = "0x81AE44")]
	private static void _003COnLeaderboardEvent_003Em__6(bool P_0, int P_1, Leaderboard P_2, RequestErrorCode P_3)
	{
	}

	[Token(Token = "0x60002F1")]
	[Address(RVA = "0xAC02CC", Offset = "0xAC02CC", VA = "0xAC02CC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AE54", Offset = "0x81AE54")]
	private static void _003COnSingleLeaderboardEvent_003Em__7(bool P_0, Dictionary<string, object> P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x60002F2")]
	[Address(RVA = "0xAC02D0", Offset = "0xAC02D0", VA = "0xAC02D0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AE64", Offset = "0x81AE64")]
	private static void _003COnLeaderboardsListEvent_003Em__8(bool P_0, Dictionary<string, object> P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x60002F3")]
	[Address(RVA = "0xAC02D4", Offset = "0xAC02D4", VA = "0xAC02D4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AE74", Offset = "0x81AE74")]
	private static void _003COnFriendsListEvent_003Em__9(bool P_0, List<Friend> P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x60002F4")]
	[Address(RVA = "0xAC02D8", Offset = "0xAC02D8", VA = "0xAC02D8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AE84", Offset = "0x81AE84")]
	private static void _003COnMessagesListEvent_003Em__A(bool P_0, string P_1, List<MessageData> P_2, RequestErrorCode P_3)
	{
	}

	[Token(Token = "0x60002F5")]
	[Address(RVA = "0xAC02DC", Offset = "0xAC02DC", VA = "0xAC02DC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AE94", Offset = "0x81AE94")]
	private static void _003COnPostMessageEvent_003Em__B(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x60002F6")]
	[Address(RVA = "0xAC02E0", Offset = "0xAC02E0", VA = "0xAC02E0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AEA4", Offset = "0x81AEA4")]
	private static void _003COnUploadSingleScoreEvent_003Em__C(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x60002F7")]
	[Address(RVA = "0xAC02E4", Offset = "0xAC02E4", VA = "0xAC02E4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AEB4", Offset = "0x81AEB4")]
	private static void _003COnUploadMultipleScoresEvent_003Em__D(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x60002F8")]
	[Address(RVA = "0xAC02E8", Offset = "0xAC02E8", VA = "0xAC02E8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AEC4", Offset = "0x81AEC4")]
	private static void _003COnPushDirectNotificationEvent_003Em__E(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x60002F9")]
	[Address(RVA = "0xAC02EC", Offset = "0xAC02EC", VA = "0xAC02EC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AED4", Offset = "0x81AED4")]
	private static void _003COnPushEventNotificationEvent_003Em__F(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x60002FA")]
	[Address(RVA = "0xAC02F0", Offset = "0xAC02F0", VA = "0xAC02F0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AEE4", Offset = "0x81AEE4")]
	private static void _003COnRegisterSubscriberEvent_003Em__10(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x60002FB")]
	[Address(RVA = "0xAC02F4", Offset = "0xAC02F4", VA = "0xAC02F4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AEF4", Offset = "0x81AEF4")]
	private static void _003COnUpdateSubscriberEvent_003Em__11(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x60002FC")]
	[Address(RVA = "0xAC02F8", Offset = "0xAC02F8", VA = "0xAC02F8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AF04", Offset = "0x81AF04")]
	private static void _003COnPurchaseValidatedEvent_003Em__12(bool P_0, object P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x60002FD")]
	[Address(RVA = "0xAC02FC", Offset = "0xAC02FC", VA = "0xAC02FC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AF14", Offset = "0x81AF14")]
	private static void _003COnPurchaseInvalidatedEvent_003Em__13(bool P_0, object P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x60002FE")]
	[Address(RVA = "0xAC0300", Offset = "0xAC0300", VA = "0xAC0300")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AF24", Offset = "0x81AF24")]
	private static void _003COnSubscriptionRefreshed_003Em__14(object P_0, DateTime P_1)
	{
	}

	[Token(Token = "0x60002FF")]
	[Address(RVA = "0xAC0304", Offset = "0xAC0304", VA = "0xAC0304")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AF34", Offset = "0x81AF34")]
	private static void _003COnFetchAllPlayerAchievementsEvent_003Em__15(bool P_0, List<PlayerAchievement> P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000300")]
	[Address(RVA = "0xAC0308", Offset = "0xAC0308", VA = "0xAC0308")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AF44", Offset = "0x81AF44")]
	private static void _003COnIncrementAchievementEvent_003Em__16(bool P_0, PlayerAchievement P_1, PlayerAchievementStep P_2, RequestErrorCode P_3)
	{
	}

	[Token(Token = "0x6000301")]
	[Address(RVA = "0xAC030C", Offset = "0xAC030C", VA = "0xAC030C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AF54", Offset = "0x81AF54")]
	private static void _003COnSetAchievementStepsEvent_003Em__17(bool P_0, PlayerAchievement P_1, PlayerAchievementStep P_2, RequestErrorCode P_3)
	{
	}

	[Token(Token = "0x6000302")]
	[Address(RVA = "0xAC0310", Offset = "0xAC0310", VA = "0xAC0310")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AF64", Offset = "0x81AF64")]
	private static void _003COnRevealAchievementEvent_003Em__18(bool P_0, PlayerAchievement P_1, string P_2, RequestErrorCode P_3)
	{
	}

	[Token(Token = "0x6000303")]
	[Address(RVA = "0xAC0314", Offset = "0xAC0314", VA = "0xAC0314")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AF74", Offset = "0x81AF74")]
	private static void _003COnSaveStateEvent_003Em__19(bool P_0, State P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000304")]
	[Address(RVA = "0xAC0318", Offset = "0xAC0318", VA = "0xAC0318")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AF84", Offset = "0x81AF84")]
	private static void _003COnLoadStateEvent_003Em__1A(bool P_0, State P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000305")]
	[Address(RVA = "0xAC031C", Offset = "0xAC031C", VA = "0xAC031C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AF94", Offset = "0x81AF94")]
	private static void _003COnSaveMultipleStatesEvent_003Em__1B(bool P_0, List<State> P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000306")]
	[Address(RVA = "0xAC0320", Offset = "0xAC0320", VA = "0xAC0320")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AFA4", Offset = "0x81AFA4")]
	private static void _003COnLoadAllStatesEvent_003Em__1C(bool P_0, List<State> P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000307")]
	[Address(RVA = "0xAC0324", Offset = "0xAC0324", VA = "0xAC0324")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AFB4", Offset = "0x81AFB4")]
	private static void _003COnSaveSplinteredStateEvent_003Em__1D(bool P_0, SplinteredState P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000308")]
	[Address(RVA = "0xAC0328", Offset = "0xAC0328", VA = "0xAC0328")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AFC4", Offset = "0x81AFC4")]
	private static void _003COnLoadSplinteredStateEvent_003Em__1E(bool P_0, SplinteredState P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000309")]
	[Address(RVA = "0xAC032C", Offset = "0xAC032C", VA = "0xAC032C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AFD4", Offset = "0x81AFD4")]
	private static void _003COnSaveSplinteredStatesEvent_003Em__1F(bool P_0, List<SplinteredState> P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x600030A")]
	[Address(RVA = "0xAC0330", Offset = "0xAC0330", VA = "0xAC0330")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AFE4", Offset = "0x81AFE4")]
	private static void _003COnLoadSplinteredStatesEvent_003Em__20(bool P_0, List<SplinteredState> P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x600030B")]
	[Address(RVA = "0xAC0334", Offset = "0xAC0334", VA = "0xAC0334")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81AFF4", Offset = "0x81AFF4")]
	private static void _003COnExtensionEvent_003Em__21(bool P_0, Dictionary<string, object> P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x600030C")]
	[Address(RVA = "0xAC0338", Offset = "0xAC0338", VA = "0xAC0338")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B004", Offset = "0x81B004")]
	private static void _003COnFetchWalletEvent_003Em__22(bool P_0, WalletList P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x600030D")]
	[Address(RVA = "0xAC033C", Offset = "0xAC033C", VA = "0xAC033C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B014", Offset = "0x81B014")]
	private static void _003COnWithdrawCurrencyEvent_003Em__23(bool P_0, WalletBalance P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x600030E")]
	[Address(RVA = "0xAC0340", Offset = "0xAC0340", VA = "0xAC0340")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B024", Offset = "0x81B024")]
	private static void _003COnConvertWalletCurrencyEvent_003Em__24(bool P_0, WalletConvert P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x600030F")]
	[Address(RVA = "0xAC0344", Offset = "0xAC0344", VA = "0xAC0344")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B034", Offset = "0x81B034")]
	private static void _003COnTransferWalletCurrencyEvent_003Em__25(bool P_0, WalletBalance P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000310")]
	[Address(RVA = "0xAC0348", Offset = "0xAC0348", VA = "0xAC0348")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B044", Offset = "0x81B044")]
	private static void _003COnFetchGuildEvent_003Em__26(bool P_0, FetchedGuild P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000311")]
	[Address(RVA = "0xAC034C", Offset = "0xAC034C", VA = "0xAC034C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B054", Offset = "0x81B054")]
	private static void _003COnFetchGuildListEvent_003Em__27(bool P_0, FetchedGuildList P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000312")]
	[Address(RVA = "0xAC0350", Offset = "0xAC0350", VA = "0xAC0350")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B064", Offset = "0x81B064")]
	private static void _003COnFetchGuildMembersEvent_003Em__28(bool P_0, FetchedGuildMembers P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000313")]
	[Address(RVA = "0xAC0354", Offset = "0xAC0354", VA = "0xAC0354")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B074", Offset = "0x81B074")]
	private static void _003COnFetchGuildApprenticesEvent_003Em__29(bool P_0, FetchedGuildOtherMembers P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000314")]
	[Address(RVA = "0xAC0358", Offset = "0xAC0358", VA = "0xAC0358")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B084", Offset = "0x81B084")]
	private static void _003COnFetchGuildBanishedEvent_003Em__2A(bool P_0, FetchedGuildOtherMembers P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000315")]
	[Address(RVA = "0xAC035C", Offset = "0xAC035C", VA = "0xAC035C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B094", Offset = "0x81B094")]
	private static void _003COnCreateGuildEvent_003Em__2B(bool P_0, GuildId P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000316")]
	[Address(RVA = "0xAC0360", Offset = "0xAC0360", VA = "0xAC0360")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B0A4", Offset = "0x81B0A4")]
	private static void _003COnRequestMembershipEvent_003Em__2C(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x6000317")]
	[Address(RVA = "0xAC0364", Offset = "0xAC0364", VA = "0xAC0364")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B0B4", Offset = "0x81B0B4")]
	private static void _003COnPromoteMemberEvent_003Em__2D(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x6000318")]
	[Address(RVA = "0xAC0368", Offset = "0xAC0368", VA = "0xAC0368")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B0C4", Offset = "0x81B0C4")]
	private static void _003COnBanishMemberEvent_003Em__2E(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x6000319")]
	[Address(RVA = "0xAC036C", Offset = "0xAC036C", VA = "0xAC036C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B0D4", Offset = "0x81B0D4")]
	private static void _003COnDisbandGuildEvent_003Em__2F(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x600031A")]
	[Address(RVA = "0xAC0370", Offset = "0xAC0370", VA = "0xAC0370")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B0E4", Offset = "0x81B0E4")]
	private static void _003COnQuitRemoveMemberEvent_003Em__30(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x600031B")]
	[Address(RVA = "0xAC0374", Offset = "0xAC0374", VA = "0xAC0374")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B0F4", Offset = "0x81B0F4")]
	private static void _003COnGetInventoryEvent_003Em__31(bool P_0, GetInventoryData P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x600031C")]
	[Address(RVA = "0xAC0378", Offset = "0xAC0378", VA = "0xAC0378")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B104", Offset = "0x81B104")]
	private static void _003COnConsumeInventoryItemEvent_003Em__32(bool P_0, ConsumeResponse P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x600031D")]
	[Address(RVA = "0xAC037C", Offset = "0xAC037C", VA = "0xAC037C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B114", Offset = "0x81B114")]
	private static void _003COnDropInventoryItemEvent_003Em__33(bool P_0, InventoryData P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x600031E")]
	[Address(RVA = "0xAC0380", Offset = "0xAC0380", VA = "0xAC0380")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B124", Offset = "0x81B124")]
	private static void _003COnGiftInventoryItemEvent_003Em__34(bool P_0, RequestErrorCode P_1)
	{
	}

	[Token(Token = "0x600031F")]
	[Address(RVA = "0xAC0384", Offset = "0xAC0384", VA = "0xAC0384")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B134", Offset = "0x81B134")]
	private static void _003COnRedeemedCouponEvent_003Em__35(bool P_0, InventoryEntry P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000320")]
	[Address(RVA = "0xAC0388", Offset = "0xAC0388", VA = "0xAC0388")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B144", Offset = "0x81B144")]
	private static void _003COnRedeemedCodeEvent_003Em__36(bool P_0, Dictionary<string, object> P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000321")]
	[Address(RVA = "0xAC038C", Offset = "0xAC038C", VA = "0xAC038C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B154", Offset = "0x81B154")]
	private static void _003COnPurchaseItemEvent_003Em__37(bool P_0, PurchaseResponse P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000322")]
	[Address(RVA = "0xAC0390", Offset = "0xAC0390", VA = "0xAC0390")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B164", Offset = "0x81B164")]
	private static void _003COnPremiumPurchaseItemEvent_003Em__38(bool P_0, PurchaseResponse P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000323")]
	[Address(RVA = "0xAC0394", Offset = "0xAC0394", VA = "0xAC0394")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B174", Offset = "0x81B174")]
	private static void _003COnCustomRequestEvent_003Em__39(bool P_0, Dictionary<string, object> P_1, RequestErrorCode P_2)
	{
	}

	[Token(Token = "0x6000324")]
	[Address(RVA = "0xAC0398", Offset = "0xAC0398", VA = "0xAC0398")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B184", Offset = "0x81B184")]
	private static void _003COnRegisterAnalyticIdEvent_003Em__3A(bool P_0, RequestErrorCode P_1)
	{
	}
}
