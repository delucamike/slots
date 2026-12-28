using Il2CppDummyDll;

[Token(Token = "0x2000424")]
public class FacebookLikeUsPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x40018D5")]
	[FieldOffset(Offset = "0x0")]
	private static string _facebookURL;

	[Token(Token = "0x40018D6")]
	private const string _kFacebookFirstLikeTitleKey = "Popup_FB_Liked_title";

	[Token(Token = "0x40018D7")]
	private const string _kFacebookFirstLikeDescriptionKey = "Popup_FB_Liked_desc";

	[Token(Token = "0x60019B4")]
	[Address(RVA = "0xA02A8C", Offset = "0xA02A8C", VA = "0xA02A8C")]
	public FacebookLikeUsPopupPanel()
	{
	}

	[Token(Token = "0x60019B5")]
	[Address(RVA = "0xA02A94", Offset = "0xA02A94", VA = "0xA02A94", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x60019B6")]
	[Address(RVA = "0xA02A9C", Offset = "0xA02A9C", VA = "0xA02A9C")]
	public static void GoToLikeUsPageAndReward()
	{
	}

	[Token(Token = "0x60019B7")]
	[Address(RVA = "0xA031C8", Offset = "0xA031C8", VA = "0xA031C8")]
	public void OnLikeButtonClicked()
	{
	}

	[Token(Token = "0x60019B8")]
	[Address(RVA = "0xA03290", Offset = "0xA03290", VA = "0xA03290", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}

	[Token(Token = "0x60019B9")]
	[Address(RVA = "0xA03294", Offset = "0xA03294", VA = "0xA03294", Slot = "15")]
	public override void OnCloseClicked()
	{
	}

	[Token(Token = "0x60019BA")]
	[Address(RVA = "0xA02B50", Offset = "0xA02B50", VA = "0xA02B50")]
	public static void GiveReward()
	{
	}
}
