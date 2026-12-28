using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000453")]
public class PiggyBankPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x4001A0F")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private GameObject _closeButton;

	[Token(Token = "0x4001A10")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private Button _startTrialButton;

	[Token(Token = "0x6001AF4")]
	[Address(RVA = "0x1877E4C", Offset = "0x1877E4C", VA = "0x1877E4C")]
	public PiggyBankPanel()
	{
	}

	[Token(Token = "0x6001AF5")]
	[Address(RVA = "0x1877E54", Offset = "0x1877E54", VA = "0x1877E54", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001AF6")]
	[Address(RVA = "0x1877E6C", Offset = "0x1877E6C", VA = "0x1877E6C")]
	public void OnClose()
	{
	}

	[Token(Token = "0x6001AF7")]
	[Address(RVA = "0x1877F10", Offset = "0x1877F10", VA = "0x1877F10", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}
}
