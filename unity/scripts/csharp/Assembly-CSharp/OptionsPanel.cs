using Facebook.Unity;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000450")]
public class OptionsPanel : BasePanel<OptionsPanel>
{
	[Token(Token = "0x40019E9")]
	private const string _incentiveTextKey = "Options_FB_desc";

	[Token(Token = "0x40019EA")]
	private const string _playUIWindowCloseSound = "Play_UI_WindowClose";

	[Token(Token = "0x40019EB")]
	private const string _kCustomerSupportUrlLocalizationKey = "btn_customer_support_link";

	[Token(Token = "0x40019EC")]
	private const string _kFacebookInviteDescriptionKey = "FB_Notification_Invite_Request_desc";

	[Token(Token = "0x40019ED")]
	private const string _kFacebookAppTitle = "Display_App_Name";

	[Token(Token = "0x40019EE")]
	private const string _kThankYouLocalizationKey = "FB_Notification_Invite_Request_success_title";

	[Token(Token = "0x40019EF")]
	private const string _kErrorLocalizationKey = "FB_Notification_Invite_Request_fail_title";

	[Token(Token = "0x40019F0")]
	private const string _kFacebookInviteFailKey = "FB_Notification_Invite_Request_fail";

	[Token(Token = "0x40019F1")]
	private const string _kFacebookInviteSuccessKey = "FB_Notification_Invite_Request_success";

	[Token(Token = "0x40019F2")]
	private const string _kOkLocalizationKey = "btn_ok";

	[Token(Token = "0x40019F3")]
	private const string _kInviteFriendResultName = "to";

	[Token(Token = "0x40019F4")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private Button _fbLoginBtn;

	[Token(Token = "0x40019F5")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private GameObject _fbConnectContainer;

	[Token(Token = "0x40019F6")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private GameObject _fbSignedInGroup;

	[Token(Token = "0x40019F7")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private GameObject _fbFriendsGroup;

	[Token(Token = "0x40019F8")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private GameObject _fbLogOutButton;

	[Token(Token = "0x40019F9")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private GameObject _sendNotificationsButton;

	[Token(Token = "0x40019FA")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private GameObject _ratingGroup;

	[Token(Token = "0x40019FB")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private GameObject _slotButtonsGroup;

	[Token(Token = "0x40019FC")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private Text _fbUsernameText;

	[Token(Token = "0x40019FD")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private Image _fbUserImage;

	[Token(Token = "0x40019FE")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private Button _paytablesBtn;

	[Token(Token = "0x40019FF")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private Toggle _musicToggle;

	[Token(Token = "0x4001A00")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private Toggle _sfxToggle;

	[Token(Token = "0x4001A01")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private Toggle _notifyMeToggle;

	[Token(Token = "0x4001A02")]
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	private Text _incentiveText;

	[Token(Token = "0x4001A03")]
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	private GameObject _qualityGroup;

	[Token(Token = "0x4001A04")]
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	private Text _qualityName;

	[Token(Token = "0x4001A05")]
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	private Button _qualityDown;

	[Token(Token = "0x4001A06")]
	[FieldOffset(Offset = "0x138")]
	[SerializeField]
	private Button _qualityUp;

	[Token(Token = "0x4001A07")]
	[FieldOffset(Offset = "0x140")]
	private bool _isLoggingIn;

	[Token(Token = "0x4001A08")]
	[FieldOffset(Offset = "0x141")]
	private bool _isLoggingOut;

	[Token(Token = "0x4001A09")]
	[FieldOffset(Offset = "0x148")]
	private ClickOutsideClose _clickOutsideClose;

	[Token(Token = "0x1700027E")]
	public Text IncentiveText
	{
		[Token(Token = "0x6001ACF")]
		[Address(RVA = "0x185F6F4", Offset = "0x185F6F4", VA = "0x185F6F4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700027F")]
	public Button PaytablesBtn
	{
		[Token(Token = "0x6001AD0")]
		[Address(RVA = "0x185F6FC", Offset = "0x185F6FC", VA = "0x185F6FC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001ACE")]
	[Address(RVA = "0x185F6A4", Offset = "0x185F6A4", VA = "0x185F6A4")]
	public OptionsPanel()
	{
	}

	[Token(Token = "0x6001AD1")]
	[Address(RVA = "0x185F704", Offset = "0x185F704", VA = "0x185F704", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001AD2")]
	[Address(RVA = "0x185F768", Offset = "0x185F768", VA = "0x185F768", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001AD3")]
	[Address(RVA = "0x185F830", Offset = "0x185F830", VA = "0x185F830", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001AD4")]
	[Address(RVA = "0x1860074", Offset = "0x1860074", VA = "0x1860074")]
	public void OnApplicationPause(bool pause)
	{
	}

	[Token(Token = "0x6001AD5")]
	[Address(RVA = "0x18600D4", Offset = "0x18600D4", VA = "0x18600D4")]
	private void OnNotificationChanged(bool isOn)
	{
	}

	[Token(Token = "0x6001AD6")]
	[Address(RVA = "0x186018C", Offset = "0x186018C", VA = "0x186018C", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x6001AD7")]
	[Address(RVA = "0x185FE0C", Offset = "0x185FE0C", VA = "0x185FE0C")]
	private void UpdateFacebookButton()
	{
	}

	[Token(Token = "0x6001AD8")]
	[Address(RVA = "0x1860398", Offset = "0x1860398", VA = "0x1860398")]
	public void InviteFriendsButton()
	{
	}

	[Token(Token = "0x6001AD9")]
	[Address(RVA = "0x18605C8", Offset = "0x18605C8", VA = "0x18605C8")]
	private void OnFacebookFriendsInvited(IAppRequestResult result)
	{
	}

	[Token(Token = "0x6001ADA")]
	[Address(RVA = "0x1860F7C", Offset = "0x1860F7C", VA = "0x1860F7C")]
	private void UpdateQualityLevelName()
	{
	}

	[Token(Token = "0x6001ADB")]
	[Address(RVA = "0x186117C", Offset = "0x186117C", VA = "0x186117C")]
	public void FacebookLogin()
	{
	}

	[Token(Token = "0x6001ADC")]
	[Address(RVA = "0x1861228", Offset = "0x1861228", VA = "0x1861228")]
	private void OnLoginComplete(bool hasLoggedInSuccessfully)
	{
	}

	[Token(Token = "0x6001ADD")]
	[Address(RVA = "0x1860000", Offset = "0x1860000", VA = "0x1860000")]
	private void UpdateIncentiveText()
	{
	}

	[Token(Token = "0x6001ADE")]
	[Address(RVA = "0x18612E4", Offset = "0x18612E4", VA = "0x18612E4")]
	public void FacebookChangeUser()
	{
	}

	[Token(Token = "0x6001ADF")]
	[Address(RVA = "0x1861394", Offset = "0x1861394", VA = "0x1861394")]
	public void FacebookLogout()
	{
	}

	[Token(Token = "0x6001AE0")]
	[Address(RVA = "0x1861488", Offset = "0x1861488", VA = "0x1861488")]
	private void OnFacebookUpdateUIHandler()
	{
	}

	[Token(Token = "0x6001AE1")]
	[Address(RVA = "0x18614F0", Offset = "0x18614F0", VA = "0x18614F0")]
	private void OnFacebookChangeUserHandler()
	{
	}

	[Token(Token = "0x6001AE2")]
	[Address(RVA = "0x18615F8", Offset = "0x18615F8", VA = "0x18615F8")]
	public void FacebookSharing()
	{
	}

	[Token(Token = "0x6001AE3")]
	[Address(RVA = "0x1861630", Offset = "0x1861630", VA = "0x1861630")]
	public void HideOptionsPanel()
	{
	}

	[Token(Token = "0x6001AE4")]
	[Address(RVA = "0x1861738", Offset = "0x1861738", VA = "0x1861738")]
	public void OnPositiveRate()
	{
	}

	[Token(Token = "0x6001AE5")]
	[Address(RVA = "0x1861888", Offset = "0x1861888", VA = "0x1861888")]
	public void OnNegativeRate()
	{
	}

	[Token(Token = "0x6001AE6")]
	[Address(RVA = "0x18619DC", Offset = "0x18619DC", VA = "0x18619DC")]
	public void ShowHelpShiftOnClick()
	{
	}

	[Token(Token = "0x6001AE7")]
	[Address(RVA = "0x1861A60", Offset = "0x1861A60", VA = "0x1861A60")]
	public void ShowHelpShiftPointerDown()
	{
	}

	[Token(Token = "0x6001AE8")]
	[Address(RVA = "0x1861A64", Offset = "0x1861A64", VA = "0x1861A64")]
	public void OnAboutButtonClicked()
	{
	}

	[Token(Token = "0x6001AE9")]
	[Address(RVA = "0x1861B1C", Offset = "0x1861B1C", VA = "0x1861B1C")]
	public void OnPrivacySettingsButtonClicked()
	{
	}

	[Token(Token = "0x6001AEA")]
	[Address(RVA = "0x1861BC4", Offset = "0x1861BC4", VA = "0x1861BC4")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BEA8", Offset = "0x83BEA8")]
	private void _003COnActivate_003Em__0(bool _)
	{
	}

	[Token(Token = "0x6001AEB")]
	[Address(RVA = "0x1861E10", Offset = "0x1861E10", VA = "0x1861E10")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BEB8", Offset = "0x83BEB8")]
	private void _003COnActivate_003Em__1(bool _)
	{
	}

	[Token(Token = "0x6001AEC")]
	[Address(RVA = "0x1862008", Offset = "0x1862008", VA = "0x1862008")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BEC8", Offset = "0x83BEC8")]
	private void _003CFacebookLogout_003Em__2(bool saveSuccess, RequestErrorCode loginErrorCode)
	{
	}
}
