using Il2CppDummyDll;

[Token(Token = "0x2000429")]
public class HelpshiftPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x400190C")]
	[FieldOffset(Offset = "0xC8")]
	protected ClickOutsideClose _clickOutsideClose;

	[Token(Token = "0x60019DE")]
	[Address(RVA = "0x9BEE88", Offset = "0x9BEE88", VA = "0x9BEE88")]
	public HelpshiftPopupPanel()
	{
	}

	[Token(Token = "0x60019DF")]
	[Address(RVA = "0x9BEE90", Offset = "0x9BEE90", VA = "0x9BEE90", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x60019E0")]
	[Address(RVA = "0x9BEEF8", Offset = "0x9BEEF8", VA = "0x9BEEF8", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x60019E1")]
	[Address(RVA = "0x9BEFA0", Offset = "0x9BEFA0", VA = "0x9BEFA0", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition definition)
	{
	}

	[Token(Token = "0x60019E2")]
	[Address(RVA = "0x9BEFA4", Offset = "0x9BEFA4", VA = "0x9BEFA4")]
	public void ShowHelpshift()
	{
	}
}
