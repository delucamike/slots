using Il2CppDummyDll;

[Token(Token = "0x200044E")]
public class NotificationPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x200044F")]
	public class NotificationPanelDefinition : PlayerFeedbackManager.PlayerFeedbackDefinition
	{
		[Token(Token = "0x6001ACD")]
		[Address(RVA = "0xBCA44C", Offset = "0xBCA44C", VA = "0xBCA44C")]
		public NotificationPanelDefinition()
		{
		}
	}

	[Token(Token = "0x6001AC8")]
	[Address(RVA = "0xBCA368", Offset = "0xBCA368", VA = "0xBCA368")]
	public NotificationPanel()
	{
	}

	[Token(Token = "0x6001AC9")]
	[Address(RVA = "0xBCA370", Offset = "0xBCA370", VA = "0xBCA370", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001ACA")]
	[Address(RVA = "0xBCA378", Offset = "0xBCA378", VA = "0xBCA378", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition def)
	{
	}

	[Token(Token = "0x6001ACB")]
	[Address(RVA = "0xBCA37C", Offset = "0xBCA37C", VA = "0xBCA37C")]
	public void EnableNotifcations()
	{
	}

	[Token(Token = "0x6001ACC")]
	[Address(RVA = "0xBCA3E4", Offset = "0xBCA3E4", VA = "0xBCA3E4")]
	public void DisableNotifications()
	{
	}
}
