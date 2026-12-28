using System.Collections.Generic;
using Il2CppDummyDll;
using MirrorsPlayer;
using UnityEngine;

[Token(Token = "0x2000611")]
public class MirrorsTestScene : MonoBehaviour
{
	[Token(Token = "0x400236C")]
	[FieldOffset(Offset = "0x18")]
	private State _stateData;

	[Token(Token = "0x400236D")]
	[FieldOffset(Offset = "0x20")]
	private List<SplinteredState> _mutlipleSplinteredStates;

	[Token(Token = "0x400236E")]
	[FieldOffset(Offset = "0x28")]
	private List<SplinteredState> _mutlipleSplinteredStatesWithSegment;

	[Token(Token = "0x400236F")]
	[FieldOffset(Offset = "0x30")]
	private string _nameField;

	[Token(Token = "0x4002370")]
	[FieldOffset(Offset = "0x38")]
	private string _coinsField;

	[Token(Token = "0x4002371")]
	[FieldOffset(Offset = "0x40")]
	private string _messageSubject;

	[Token(Token = "0x4002372")]
	[FieldOffset(Offset = "0x48")]
	private string _messageContent;

	[Token(Token = "0x4002373")]
	[FieldOffset(Offset = "0x50")]
	private string _friendsToAdd;

	[Token(Token = "0x4002374")]
	[FieldOffset(Offset = "0x58")]
	private List<MessageData> _messagesList;

	[Token(Token = "0x4002375")]
	[FieldOffset(Offset = "0x60")]
	private string _extNamespace;

	[Token(Token = "0x4002376")]
	[FieldOffset(Offset = "0x68")]
	private string _extAction;

	[Token(Token = "0x4002377")]
	[FieldOffset(Offset = "0x70")]
	private string _walletCurrency;

	[Token(Token = "0x4002378")]
	[FieldOffset(Offset = "0x78")]
	private string _walletAmount;

	[Token(Token = "0x4002379")]
	[FieldOffset(Offset = "0x80")]
	private string _widthdrawReason;

	[Token(Token = "0x400237A")]
	[FieldOffset(Offset = "0x88")]
	private string _walletSourceCurrency;

	[Token(Token = "0x400237B")]
	[FieldOffset(Offset = "0x90")]
	private string _walletTargetCurrency;

	[Token(Token = "0x400237C")]
	[FieldOffset(Offset = "0x98")]
	private string _walletConvertAmount;

	[Token(Token = "0x400237D")]
	[FieldOffset(Offset = "0xA0")]
	private string _walletTransferUserId;

	[Token(Token = "0x400237E")]
	[FieldOffset(Offset = "0xA8")]
	private string _guildId;

	[Token(Token = "0x400237F")]
	[FieldOffset(Offset = "0xB0")]
	private string _guildCustomData;

	[Token(Token = "0x4002380")]
	[FieldOffset(Offset = "0xB8")]
	private string _guildMemberId;

	[Token(Token = "0x4002381")]
	[FieldOffset(Offset = "0xC0")]
	private string _inventoryDropItemId;

	[Token(Token = "0x4002382")]
	[FieldOffset(Offset = "0xC8")]
	private string _inventorySourceUserId;

	[Token(Token = "0x4002383")]
	[FieldOffset(Offset = "0xD0")]
	private string _inventoryDestinationUserId;

	[Token(Token = "0x4002384")]
	[FieldOffset(Offset = "0xD8")]
	private string _redeemCouponId;

	[Token(Token = "0x4002385")]
	private const float kButtonHeight = 90f;

	[Token(Token = "0x4002386")]
	private const float kButtonWidth = 150f;

	[Token(Token = "0x4002387")]
	[FieldOffset(Offset = "0x0")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845700", Offset = "0x845700")]
	private static MirrorsSdk.OnPremiumPurchaseItemCallback _003C_003Ef__am_0024cache0;

	[Token(Token = "0x60022AE")]
	[Address(RVA = "0xAC7978", Offset = "0xAC7978", VA = "0xAC7978")]
	public MirrorsTestScene()
	{
	}

	[Token(Token = "0x60022AF")]
	[Address(RVA = "0xAC7B98", Offset = "0xAC7B98", VA = "0xAC7B98")]
	private void Awake()
	{
	}

	[Token(Token = "0x60022B0")]
	[Address(RVA = "0xAC80C8", Offset = "0xAC80C8", VA = "0xAC80C8")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x60022B1")]
	[Address(RVA = "0xAC7DD8", Offset = "0xAC7DD8", VA = "0xAC7DD8")]
	public void RandomizeDataClick()
	{
	}

	[Token(Token = "0x60022B2")]
	[Address(RVA = "0xACD870", Offset = "0xACD870", VA = "0xACD870")]
	private string GetNewName()
	{
		return null;
	}

	[Token(Token = "0x60022B3")]
	[Address(RVA = "0xACD95C", Offset = "0xACD95C", VA = "0xACD95C")]
	private void SetName(string name)
	{
	}

	[Token(Token = "0x60022B4")]
	[Address(RVA = "0xACD9E0", Offset = "0xACD9E0", VA = "0xACD9E0")]
	private void SetCoinCount(int count)
	{
	}

	[Token(Token = "0x60022B5")]
	[Address(RVA = "0xACDB7C", Offset = "0xACDB7C", VA = "0xACDB7C")]
	private void OnGuestLogin(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022B6")]
	[Address(RVA = "0xACDC3C", Offset = "0xACDC3C", VA = "0xACDC3C")]
	private void OnFetchPlayerInfo(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022B7")]
	[Address(RVA = "0xACDCFC", Offset = "0xACDCFC", VA = "0xACDCFC")]
	private void OnFriendsListDownloaded(bool success, List<Friend> friendsList, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022B8")]
	[Address(RVA = "0xACDDBC", Offset = "0xACDDBC", VA = "0xACDDBC")]
	private void OnFriendsListUpdated(bool success, List<Friend> friendsList, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022B9")]
	[Address(RVA = "0xACDE7C", Offset = "0xACDE7C", VA = "0xACDE7C")]
	private void OnGetMessagesListDone(bool success, string tag, List<MessageData> messagesList, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022BA")]
	[Address(RVA = "0xACDF50", Offset = "0xACDF50", VA = "0xACDF50")]
	private void OnPostMessageDone(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022BB")]
	[Address(RVA = "0xACE010", Offset = "0xACE010", VA = "0xACE010")]
	private void OnPurchaseValidated(bool success, object item, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022BC")]
	[Address(RVA = "0xACE124", Offset = "0xACE124", VA = "0xACE124")]
	private void OnPurchaseInvalidated(bool success, object item, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022BD")]
	[Address(RVA = "0xACBB58", Offset = "0xACBB58", VA = "0xACBB58")]
	private void LoadOnlineData()
	{
	}

	[Token(Token = "0x60022BE")]
	[Address(RVA = "0xACBA54", Offset = "0xACBA54", VA = "0xACBA54")]
	private void SaveOnlineData()
	{
	}

	[Token(Token = "0x60022BF")]
	[Address(RVA = "0xACE238", Offset = "0xACE238", VA = "0xACE238")]
	private void OnStateSaved(bool success, State state, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022C0")]
	[Address(RVA = "0xACE310", Offset = "0xACE310", VA = "0xACE310")]
	private void OnStateLoaded(bool success, State state, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022C1")]
	[Address(RVA = "0xACBD50", Offset = "0xACBD50", VA = "0xACBD50")]
	private void LoadSplinteredStateData()
	{
	}

	[Token(Token = "0x60022C2")]
	[Address(RVA = "0xACE400", Offset = "0xACE400", VA = "0xACE400")]
	private void OnSplinteredStateLoaded(bool success, SplinteredState state, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022C3")]
	[Address(RVA = "0xACBC44", Offset = "0xACBC44", VA = "0xACBC44")]
	private void SaveSplinteredStateData()
	{
	}

	[Token(Token = "0x60022C4")]
	[Address(RVA = "0xACE50C", Offset = "0xACE50C", VA = "0xACE50C")]
	private void OnSplinteredStateSaved(bool success, SplinteredState state, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022C5")]
	[Address(RVA = "0xACBEC8", Offset = "0xACBEC8", VA = "0xACBEC8")]
	private void SaveMultipleSplinteredStateData()
	{
	}

	[Token(Token = "0x60022C6")]
	[Address(RVA = "0xACE620", Offset = "0xACE620", VA = "0xACE620")]
	private void OnSaveSplinteredStatesEvent(bool success, List<SplinteredState> states, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022C7")]
	[Address(RVA = "0xACBFB0", Offset = "0xACBFB0", VA = "0xACBFB0")]
	private void LoadMulitpleSplinteredStateData()
	{
	}

	[Token(Token = "0x60022C8")]
	[Address(RVA = "0xACE790", Offset = "0xACE790", VA = "0xACE790")]
	private void OnLoadSplinteredStatesEvent(bool success, List<SplinteredState> states, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022C9")]
	[Address(RVA = "0xACC0D0", Offset = "0xACC0D0", VA = "0xACC0D0")]
	private void SaveSplinteredStateDataWithSegment()
	{
	}

	[Token(Token = "0x60022CA")]
	[Address(RVA = "0xACE868", Offset = "0xACE868", VA = "0xACE868")]
	private void OnSplinteredStateWithSegmentSaved(bool success, SplinteredState state, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022CB")]
	[Address(RVA = "0xACC1DC", Offset = "0xACC1DC", VA = "0xACC1DC")]
	private void LoadSplinteredStateDataWithSegment()
	{
	}

	[Token(Token = "0x60022CC")]
	[Address(RVA = "0xACE97C", Offset = "0xACE97C", VA = "0xACE97C")]
	private void OnLoadSplinteredStatesWithSegmentEvent(bool success, SplinteredState state, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022CD")]
	[Address(RVA = "0xACC35C", Offset = "0xACC35C", VA = "0xACC35C")]
	private void SaveMultipleSplinteredStateDataWithSegment()
	{
	}

	[Token(Token = "0x60022CE")]
	[Address(RVA = "0xACEA88", Offset = "0xACEA88", VA = "0xACEA88")]
	private void OnSaveSplinteredStatesWithSegmentEvent(bool success, List<SplinteredState> states, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022CF")]
	[Address(RVA = "0xACC444", Offset = "0xACC444", VA = "0xACC444")]
	private void LoadMulitpleSplinteredStateDataWithSegment()
	{
	}

	[Token(Token = "0x60022D0")]
	[Address(RVA = "0xACECC8", Offset = "0xACECC8", VA = "0xACECC8")]
	private void OnLoadSplinteredStatesWithSegmentEvent(bool success, List<SplinteredState> states, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022D1")]
	[Address(RVA = "0xACDA8C", Offset = "0xACDA8C", VA = "0xACDA8C")]
	private void UpdateTextFields()
	{
	}

	[Token(Token = "0x60022D2")]
	[Address(RVA = "0xACC53C", Offset = "0xACC53C", VA = "0xACC53C")]
	private void CallExtension(string extNamespace, string extAction)
	{
	}

	[Token(Token = "0x60022D3")]
	[Address(RVA = "0xACEDA0", Offset = "0xACEDA0", VA = "0xACEDA0")]
	private void OnExtensionResponse(bool success, Dictionary<string, object> response, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022D4")]
	[Address(RVA = "0xACC63C", Offset = "0xACC63C", VA = "0xACC63C")]
	private void CallFetchWallet(string currency)
	{
	}

	[Token(Token = "0x60022D5")]
	[Address(RVA = "0xACEF1C", Offset = "0xACEF1C", VA = "0xACEF1C")]
	private void OnFecthWalletResponse(bool success, WalletList wallet, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022D6")]
	[Address(RVA = "0xACC730", Offset = "0xACC730", VA = "0xACC730")]
	private void WithdrawFunds(string currency, uint amount, string reason)
	{
	}

	[Token(Token = "0x60022D7")]
	[Address(RVA = "0xACEFDC", Offset = "0xACEFDC", VA = "0xACEFDC")]
	private void OnWithdrawFundsResponse(bool success, WalletBalance newBalance, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022D8")]
	[Address(RVA = "0xACC838", Offset = "0xACC838", VA = "0xACC838")]
	private void ConvertCurrency(string sourceCurrency, string targetCurrency, uint amount)
	{
	}

	[Token(Token = "0x60022D9")]
	[Address(RVA = "0xACF098", Offset = "0xACF098", VA = "0xACF098")]
	private void OnConvertCurrencyResponse(bool success, WalletConvert newBalance, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022DA")]
	[Address(RVA = "0xACC944", Offset = "0xACC944", VA = "0xACC944")]
	private void TransferWalletCurrency(string currency, uint amount, string userId)
	{
	}

	[Token(Token = "0x60022DB")]
	[Address(RVA = "0xACF158", Offset = "0xACF158", VA = "0xACF158")]
	private void OnTransferWalletCurrency(bool success, WalletBalance newBalance, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022DC")]
	[Address(RVA = "0xACCA4C", Offset = "0xACCA4C", VA = "0xACCA4C")]
	private void CallFetchGuild(string guildId)
	{
	}

	[Token(Token = "0x60022DD")]
	[Address(RVA = "0xACF214", Offset = "0xACF214", VA = "0xACF214")]
	private void OnFetchGuild(bool success, FetchedGuild guild, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022DE")]
	[Address(RVA = "0xACCB40", Offset = "0xACCB40", VA = "0xACCB40")]
	private void CallFetchGuildList()
	{
	}

	[Token(Token = "0x60022DF")]
	[Address(RVA = "0xACF2D4", Offset = "0xACF2D4", VA = "0xACF2D4")]
	private void OnFetchGuildList(bool success, FetchedGuildList guildList, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022E0")]
	[Address(RVA = "0xACCC24", Offset = "0xACCC24", VA = "0xACCC24")]
	private void CallFetchGuildMembers(string guildId)
	{
	}

	[Token(Token = "0x60022E1")]
	[Address(RVA = "0xACF394", Offset = "0xACF394", VA = "0xACF394")]
	private void OnFetchGuildMembers(bool success, FetchedGuildMembers guildMembers, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022E2")]
	[Address(RVA = "0xACCD18", Offset = "0xACCD18", VA = "0xACCD18")]
	private void CallFetchGuildApprentices(string guildId)
	{
	}

	[Token(Token = "0x60022E3")]
	[Address(RVA = "0xACF454", Offset = "0xACF454", VA = "0xACF454")]
	private void OnFetchGuildApprentices(bool success, FetchedGuildOtherMembers guildApprentices, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022E4")]
	[Address(RVA = "0xACCE0C", Offset = "0xACCE0C", VA = "0xACCE0C")]
	private void CallFetchGuildBanished(string guildId)
	{
	}

	[Token(Token = "0x60022E5")]
	[Address(RVA = "0xACF514", Offset = "0xACF514", VA = "0xACF514")]
	private void OnFetchGuildBanished(bool success, FetchedGuildOtherMembers guildBanished, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022E6")]
	[Address(RVA = "0xACCF00", Offset = "0xACCF00", VA = "0xACCF00")]
	private void CallCreateGuild(string customData)
	{
	}

	[Token(Token = "0x60022E7")]
	[Address(RVA = "0xACF5D4", Offset = "0xACF5D4", VA = "0xACF5D4")]
	private void OnCreateGuild(bool success, GuildId guildId, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022E8")]
	[Address(RVA = "0xACCFF4", Offset = "0xACCFF4", VA = "0xACCFF4")]
	private void CallRequestMembership(string guildId)
	{
	}

	[Token(Token = "0x60022E9")]
	[Address(RVA = "0xACF694", Offset = "0xACF694", VA = "0xACF694")]
	private void OnRequestMembership(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022EA")]
	[Address(RVA = "0xACD0E4", Offset = "0xACD0E4", VA = "0xACD0E4")]
	private void CallPromoteMember(string userId, MirrorsConst.GuildRoles role)
	{
	}

	[Token(Token = "0x60022EB")]
	[Address(RVA = "0xACF750", Offset = "0xACF750", VA = "0xACF750")]
	private void OnPromoteMember(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022EC")]
	[Address(RVA = "0xACD1DC", Offset = "0xACD1DC", VA = "0xACD1DC")]
	private void CallBanishMember(string userId)
	{
	}

	[Token(Token = "0x60022ED")]
	[Address(RVA = "0xACF80C", Offset = "0xACF80C", VA = "0xACF80C")]
	private void OnBanishMember(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022EE")]
	[Address(RVA = "0xACD2D0", Offset = "0xACD2D0", VA = "0xACD2D0")]
	private void CallDisbandGuild()
	{
	}

	[Token(Token = "0x60022EF")]
	[Address(RVA = "0xACF8CC", Offset = "0xACF8CC", VA = "0xACF8CC")]
	private void OnDisbandGuild(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022F0")]
	[Address(RVA = "0xACD3B4", Offset = "0xACD3B4", VA = "0xACD3B4")]
	private void CallQuitRemoveMember(string userId)
	{
	}

	[Token(Token = "0x60022F1")]
	[Address(RVA = "0xACF98C", Offset = "0xACF98C", VA = "0xACF98C")]
	private void OnQuitRemoveMember(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022F2")]
	[Address(RVA = "0xACD4A4", Offset = "0xACD4A4", VA = "0xACD4A4")]
	private void CallGetInventory()
	{
	}

	[Token(Token = "0x60022F3")]
	[Address(RVA = "0xACFA48", Offset = "0xACFA48", VA = "0xACFA48")]
	private void OnGetInventory(bool success, GetInventoryData inventoryData, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022F4")]
	[Address(RVA = "0xACD588", Offset = "0xACD588", VA = "0xACD588")]
	private void CallDropInventoryItem(string itemId, uint quantity)
	{
	}

	[Token(Token = "0x60022F5")]
	[Address(RVA = "0xACFB08", Offset = "0xACFB08", VA = "0xACFB08")]
	private void OnDropInventoryItem(bool success, InventoryData droppedInventoryData, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022F6")]
	[Address(RVA = "0xACD684", Offset = "0xACD684", VA = "0xACD684")]
	private void CallGiftInventoryItem(string userId, List<InventoryData> items)
	{
	}

	[Token(Token = "0x60022F7")]
	[Address(RVA = "0xACFBC8", Offset = "0xACFBC8", VA = "0xACFBC8")]
	private void OnGiftInvnetoryItem(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022F8")]
	[Address(RVA = "0xACD780", Offset = "0xACD780", VA = "0xACD780")]
	private void CallRedeemCoupon(string couponId)
	{
	}

	[Token(Token = "0x60022F9")]
	[Address(RVA = "0xACFC88", Offset = "0xACFC88", VA = "0xACFC88")]
	private void OnRedeemedCoupon(bool success, InventoryEntry redeemedItem, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022FA")]
	[Address(RVA = "0xACB964", Offset = "0xACB964", VA = "0xACB964")]
	private void CallRequestVersion(MirrorsConst.GamePlatforms platformId)
	{
	}

	[Token(Token = "0x60022FB")]
	[Address(RVA = "0xACFD44", Offset = "0xACFD44", VA = "0xACFD44")]
	private void OnVersionRequested(bool success, string current, string minimum, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60022FC")]
	[Address(RVA = "0xACFE00", Offset = "0xACFE00", VA = "0xACFE00")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845710", Offset = "0x845710")]
	private static void _003COnGUI_003Em__0(bool success, PurchaseResponse response, RequestErrorCode errorCode)
	{
	}
}
