using Facebook.Unity;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000472")]
public class SweepstakesPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x4001AE0")]
	private const string _kFBErrorLoc = "Popup_Sweepstakes_Error_fbpermission";

	[Token(Token = "0x4001AE1")]
	private const string _kKrakenErrorLoc = "Popup_Sweepstakes_Error_server";

	[Token(Token = "0x4001AE2")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private GameObject _connectedRoot;

	[Token(Token = "0x4001AE3")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private GameObject _notConnectedRoot;

	[Token(Token = "0x4001AE4")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private GameObject _confirmationRoot;

	[Token(Token = "0x4001AE5")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private Text _emailField;

	[Token(Token = "0x4001AE6")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private Text _incentiveText;

	[Token(Token = "0x4001AE7")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private Text _errorText;

	[Token(Token = "0x4001AE8")]
	private const string _kFBDescLoc = "Popup_Sweepstakes_FBReward_desc";

	[Token(Token = "0x4001AE9")]
	[FieldOffset(Offset = "0xF8")]
	private bool _inEmailRequest;

	[Token(Token = "0x4001AEA")]
	[FieldOffset(Offset = "0xF9")]
	private bool _isLoggingIn;

	[Token(Token = "0x4001AEB")]
	[FieldOffset(Offset = "0x100")]
	private string _userId;

	[Token(Token = "0x4001AEC")]
	[FieldOffset(Offset = "0x108")]
	private SpecialEventsData.SpecialEventDefinition _eventDef;

	[Token(Token = "0x6001BCE")]
	[Address(RVA = "0xA46158", Offset = "0xA46158", VA = "0xA46158")]
	public SweepstakesPopupPanel()
	{
	}

	[Token(Token = "0x6001BCF")]
	[Address(RVA = "0xA46160", Offset = "0xA46160", VA = "0xA46160", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001BD0")]
	[Address(RVA = "0xA46168", Offset = "0xA46168", VA = "0xA46168", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}

	[Token(Token = "0x6001BD1")]
	[Address(RVA = "0xA46440", Offset = "0xA46440", VA = "0xA46440", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001BD2")]
	[Address(RVA = "0xA46448", Offset = "0xA46448", VA = "0xA46448")]
	public void OnClickConnectToFaceBook()
	{
	}

	[Token(Token = "0x6001BD3")]
	[Address(RVA = "0xA4653C", Offset = "0xA4653C", VA = "0xA4653C")]
	private void ConnectedToFacebook(bool success)
	{
	}

	[Token(Token = "0x6001BD4")]
	[Address(RVA = "0xA46784", Offset = "0xA46784", VA = "0xA46784")]
	public void OnClickNo()
	{
	}

	[Token(Token = "0x6001BD5")]
	[Address(RVA = "0xA466A4", Offset = "0xA466A4", VA = "0xA466A4")]
	public void OnClickYes()
	{
	}

	[Token(Token = "0x6001BD6")]
	[Address(RVA = "0xA468D0", Offset = "0xA468D0", VA = "0xA468D0")]
	private void OnMirrorsConfirmation(bool success)
	{
	}

	[Token(Token = "0x6001BD7")]
	[Address(RVA = "0xA46A84", Offset = "0xA46A84", VA = "0xA46A84")]
	public void OnConfirm()
	{
	}

	[Token(Token = "0x6001BD8")]
	[Address(RVA = "0xA4682C", Offset = "0xA4682C", VA = "0xA4682C")]
	private void CheckEventMaxUses()
	{
	}

	[Token(Token = "0x6001BD9")]
	[Address(RVA = "0xA46B24", Offset = "0xA46B24", VA = "0xA46B24")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D6D8", Offset = "0x83D6D8")]
	private void _003COnClickYes_003Em__0(IGraphResult result)
	{
	}
}
