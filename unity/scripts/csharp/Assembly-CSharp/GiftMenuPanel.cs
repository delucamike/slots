using System.Collections.Generic;
using Facebook.Unity;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000428")]
public class GiftMenuPanel : BasePanel<GiftMenuPanel>
{
	[Token(Token = "0x40018EF")]
	[FieldOffset(Offset = "0xA8")]
	public Text HeaderText;

	[Token(Token = "0x40018F0")]
	[FieldOffset(Offset = "0xB0")]
	public Text DescriptionText;

	[Token(Token = "0x40018F1")]
	[FieldOffset(Offset = "0xB8")]
	public Text GiftValueText;

	[Token(Token = "0x40018F2")]
	[FieldOffset(Offset = "0xC0")]
	public Text DeselectAllBtnText;

	[Token(Token = "0x40018F3")]
	[FieldOffset(Offset = "0xC8")]
	public Text SelectAllBtnText;

	[Token(Token = "0x40018F4")]
	[FieldOffset(Offset = "0xD0")]
	public Text AcceptBtnText;

	[Token(Token = "0x40018F5")]
	[FieldOffset(Offset = "0xD8")]
	public Text NoFriendsText;

	[Token(Token = "0x40018F6")]
	[FieldOffset(Offset = "0xE0")]
	public Text NoFriendsBtnText;

	[Token(Token = "0x40018F7")]
	[FieldOffset(Offset = "0xE8")]
	public GameObject SelectAllBtn;

	[Token(Token = "0x40018F8")]
	[FieldOffset(Offset = "0xF0")]
	public GameObject DeselectAllBtn;

	[Token(Token = "0x40018F9")]
	[FieldOffset(Offset = "0xF8")]
	public GameObject AcceptBtn;

	[Token(Token = "0x40018FA")]
	[FieldOffset(Offset = "0x100")]
	public GameObject FriendListObj;

	[Token(Token = "0x40018FB")]
	[FieldOffset(Offset = "0x108")]
	public GameObject NoFriendsAlertObj;

	[Token(Token = "0x40018FC")]
	[FieldOffset(Offset = "0x110")]
	public GameObject NoFriendsBtn;

	[Token(Token = "0x40018FD")]
	[FieldOffset(Offset = "0x118")]
	public GameObject FriendItemPrefab;

	[Token(Token = "0x40018FE")]
	[FieldOffset(Offset = "0x120")]
	public Transform ContentList;

	[Token(Token = "0x40018FF")]
	private const string _kFacebookInviteDescriptionKey = "FB_Notification_Invite_Request_desc";

	[Token(Token = "0x4001900")]
	private const string _kFacebookInviteFailKey = "FB_Notification_Invite_Request_fail";

	[Token(Token = "0x4001901")]
	private const string _kFacebookInviteSuccessKey = "FB_Notification_Invite_Request_success";

	[Token(Token = "0x4001902")]
	private const string _kFacebookAppTitle = "Display_App_Name";

	[Token(Token = "0x4001903")]
	private const string _kNoInternetTitleId = "Popup_NoConnection_title";

	[Token(Token = "0x4001904")]
	private const string _kNoInternetDescriptionId = "Popup_NoConnection_desc";

	[Token(Token = "0x4001905")]
	private const string _kBtnOk = "btn_ok";

	[Token(Token = "0x4001906")]
	private const string _kInviteFriendResultName = "to";

	[Token(Token = "0x4001907")]
	[FieldOffset(Offset = "0x128")]
	private long GiftValue;

	[Token(Token = "0x4001908")]
	[FieldOffset(Offset = "0x130")]
	private List<string> _giftRecipientsMirrorsIds;

	[Token(Token = "0x4001909")]
	[FieldOffset(Offset = "0x138")]
	private List<FacebookFriendItem> _friendList;

	[Token(Token = "0x400190A")]
	[FieldOffset(Offset = "0x140")]
	private ProgressionPathController _pathController;

	[Token(Token = "0x400190B")]
	[FieldOffset(Offset = "0x148")]
	private bool _hasInvitedFriends;

	[Token(Token = "0x60019CF")]
	[Address(RVA = "0x9A99F4", Offset = "0x9A99F4", VA = "0x9A99F4")]
	public GiftMenuPanel()
	{
	}

	[Token(Token = "0x60019D0")]
	[Address(RVA = "0x9A9A94", Offset = "0x9A9A94", VA = "0x9A9A94", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x60019D1")]
	[Address(RVA = "0x9AA8BC", Offset = "0x9AA8BC", VA = "0x9AA8BC", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x60019D2")]
	[Address(RVA = "0x9AAA90", Offset = "0x9AAA90", VA = "0x9AAA90", Slot = "15")]
	public override void OnCloseClicked()
	{
	}

	[Token(Token = "0x60019D3")]
	[Address(RVA = "0x9AAB2C", Offset = "0x9AAB2C", VA = "0x9AAB2C")]
	public void OnAcceptClicked()
	{
	}

	[Token(Token = "0x60019D4")]
	[Address(RVA = "0x9AAE30", Offset = "0x9AAE30", VA = "0x9AAE30")]
	private void UpdateFriendIcons(bool success)
	{
	}

	[Token(Token = "0x60019D5")]
	[Address(RVA = "0x9AB2FC", Offset = "0x9AB2FC", VA = "0x9AB2FC")]
	private void OnPostMessageDone(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x60019D6")]
	[Address(RVA = "0x9AB3BC", Offset = "0x9AB3BC", VA = "0x9AB3BC")]
	public void OnDeselectAllClicked()
	{
	}

	[Token(Token = "0x60019D7")]
	[Address(RVA = "0x9AB510", Offset = "0x9AB510", VA = "0x9AB510")]
	public void OnSelectAllClicked()
	{
	}

	[Token(Token = "0x60019D8")]
	[Address(RVA = "0x9AB664", Offset = "0x9AB664", VA = "0x9AB664")]
	public void OnInviteFriendsClicked()
	{
	}

	[Token(Token = "0x60019D9")]
	[Address(RVA = "0x9AB8E8", Offset = "0x9AB8E8", VA = "0x9AB8E8")]
	private void OnFacebookFriendsInvited(IAppRequestResult result)
	{
	}

	[Token(Token = "0x60019DA")]
	[Address(RVA = "0x9AA06C", Offset = "0x9AA06C", VA = "0x9AA06C")]
	private void FillFriendList()
	{
	}

	[Token(Token = "0x60019DB")]
	[Address(RVA = "0x9ABCF4", Offset = "0x9ABCF4", VA = "0x9ABCF4")]
	private void CloseOnLostConnection(ConnectivityManager.ConnectivityStatus oldStatus, ConnectivityManager.ConnectivityStatus newStatus)
	{
	}

	[Token(Token = "0x60019DC")]
	[Address(RVA = "0x9ABD20", Offset = "0x9ABD20", VA = "0x9ABD20")]
	private void ShowNoInternetPopup()
	{
	}

	[Token(Token = "0x60019DD")]
	[Address(RVA = "0x9AAF24", Offset = "0x9AAF24", VA = "0x9AAF24")]
	private void ShowResultPanel(bool success)
	{
	}
}
