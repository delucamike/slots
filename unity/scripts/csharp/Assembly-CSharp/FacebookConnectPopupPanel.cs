using Il2CppDummyDll;

[Token(Token = "0x2000423")]
public class FacebookConnectPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x40018D1")]
	private const string _kPopupFirstLoginTitleKey = "Popup_FB_FirstLogin_title";

	[Token(Token = "0x40018D2")]
	private const string _kPopupFirstLoginDescKey = "Popup_FB_FirstLogin_desc";

	[Token(Token = "0x40018D3")]
	private const string _kBtnOkKey = "btn_ok";

	[Token(Token = "0x40018D4")]
	[FieldOffset(Offset = "0xC1")]
	private bool _isLoggingIn;

	[Token(Token = "0x60019AD")]
	[Address(RVA = "0xA02574", Offset = "0xA02574", VA = "0xA02574")]
	public FacebookConnectPopupPanel()
	{
	}

	[Token(Token = "0x60019AE")]
	[Address(RVA = "0xA0257C", Offset = "0xA0257C", VA = "0xA0257C", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x60019AF")]
	[Address(RVA = "0xA025C0", Offset = "0xA025C0", VA = "0xA025C0", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}

	[Token(Token = "0x60019B0")]
	[Address(RVA = "0xA025C4", Offset = "0xA025C4", VA = "0xA025C4")]
	public void OnFacebookConnectClicked()
	{
	}

	[Token(Token = "0x60019B1")]
	[Address(RVA = "0xA02670", Offset = "0xA02670", VA = "0xA02670", Slot = "15")]
	public override void OnCloseClicked()
	{
	}

	[Token(Token = "0x60019B2")]
	[Address(RVA = "0xA02724", Offset = "0xA02724", VA = "0xA02724")]
	private void GiveReward()
	{
	}

	[Token(Token = "0x60019B3")]
	[Address(RVA = "0xA02894", Offset = "0xA02894", VA = "0xA02894")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A788", Offset = "0x83A788")]
	private void _003COnFacebookConnectClicked_003Em__0(bool success)
	{
	}
}
