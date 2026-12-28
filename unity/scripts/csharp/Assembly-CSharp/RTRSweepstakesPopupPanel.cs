using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200045A")]
public class RTRSweepstakesPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x200045B")]
	public class RTRSweepstakesPopupDefinition : PlayerFeedbackManager.PlayerFeedbackDefinition
	{
		[Token(Token = "0x6001B32")]
		[Address(RVA = "0xA327D0", Offset = "0xA327D0", VA = "0xA327D0")]
		public RTRSweepstakesPopupDefinition()
		{
		}
	}

	[Token(Token = "0x4001A54")]
	[FieldOffset(Offset = "0xC4")]
	[SerializeField]
	private int _minimumPlayerLevel;

	[Token(Token = "0x4001A55")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private GameObject _unqualifiedRoot;

	[Token(Token = "0x4001A56")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private GameObject _qualifiedRoot;

	[Token(Token = "0x4001A57")]
	[FieldOffset(Offset = "0xD8")]
	protected ClickOutsideClose _clickOutsideClose;

	[Token(Token = "0x6001B2D")]
	[Address(RVA = "0xA32618", Offset = "0xA32618", VA = "0xA32618")]
	public RTRSweepstakesPopupPanel()
	{
	}

	[Token(Token = "0x6001B2E")]
	[Address(RVA = "0xA32628", Offset = "0xA32628", VA = "0xA32628", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001B2F")]
	[Address(RVA = "0xA326D0", Offset = "0xA326D0", VA = "0xA326D0", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001B30")]
	[Address(RVA = "0xA32734", Offset = "0xA32734", VA = "0xA32734", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001B31")]
	[Address(RVA = "0xA327CC", Offset = "0xA327CC", VA = "0xA327CC", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition definition)
	{
	}
}
