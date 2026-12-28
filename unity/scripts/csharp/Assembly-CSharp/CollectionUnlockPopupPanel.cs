using Il2CppDummyDll;

[Token(Token = "0x2000416")]
public class CollectionUnlockPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x2000417")]
	public class CollectionUnlockDefinition : PlayerFeedbackManager.PlayerFeedbackDefinition
	{
		[Token(Token = "0x6001959")]
		[Address(RVA = "0x943170", Offset = "0x943170", VA = "0x943170")]
		public CollectionUnlockDefinition()
		{
		}
	}

	[Token(Token = "0x6001956")]
	[Address(RVA = "0x94315C", Offset = "0x94315C", VA = "0x94315C")]
	public CollectionUnlockPopupPanel()
	{
	}

	[Token(Token = "0x6001957")]
	[Address(RVA = "0x943164", Offset = "0x943164", VA = "0x943164", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001958")]
	[Address(RVA = "0x94316C", Offset = "0x94316C", VA = "0x94316C", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition def)
	{
	}
}
