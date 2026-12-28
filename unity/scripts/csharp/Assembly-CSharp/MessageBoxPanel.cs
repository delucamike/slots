using System;
using Il2CppDummyDll;
using UnityEngine.UI;

[Token(Token = "0x2000445")]
public class MessageBoxPanel : BaseTemplatePanel
{
	[Token(Token = "0x2000446")]
	public enum TemplateLayoutType
	{
		[Token(Token = "0x40019A8")]
		None,
		[Token(Token = "0x40019A9")]
		Basic,
		[Token(Token = "0x40019AA")]
		BasicConfirmation,
		[Token(Token = "0x40019AB")]
		Confirmation,
		[Token(Token = "0x40019AC")]
		Info,
		[Token(Token = "0x40019AD")]
		Action,
		[Token(Token = "0x40019AE")]
		PermanentAlternate
	}

	[Token(Token = "0x4001993")]
	[FieldOffset(Offset = "0xC4")]
	public TemplateLayoutType _buttonType;

	[Token(Token = "0x4001994")]
	[FieldOffset(Offset = "0xC8")]
	public Text HeaderText;

	[Token(Token = "0x4001995")]
	[FieldOffset(Offset = "0xD0")]
	public Text DescriptionText;

	[Token(Token = "0x4001996")]
	[FieldOffset(Offset = "0xD8")]
	public Button OkBtn;

	[Token(Token = "0x4001997")]
	[FieldOffset(Offset = "0xE0")]
	public Text OkText;

	[Token(Token = "0x4001998")]
	[FieldOffset(Offset = "0xE8")]
	public Button CancelBtn;

	[Token(Token = "0x4001999")]
	[FieldOffset(Offset = "0xF0")]
	public Text CancelText;

	[Token(Token = "0x400199A")]
	[FieldOffset(Offset = "0xF8")]
	public Button AlternativeBtn;

	[Token(Token = "0x400199B")]
	[FieldOffset(Offset = "0x100")]
	public Text AlternativeText;

	[Token(Token = "0x400199C")]
	[FieldOffset(Offset = "0x108")]
	public Button CloseBtn;

	[Token(Token = "0x400199D")]
	[FieldOffset(Offset = "0x110")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x83B6A0", Offset = "0x83B6A0")]
	public CreditsUpdateVfxData _creditsUpdateVfxData;

	[Token(Token = "0x400199E")]
	[FieldOffset(Offset = "0x130")]
	public CreditsUpdateVfxData _ellenPointsVfxData;

	[Token(Token = "0x400199F")]
	[FieldOffset(Offset = "0x150")]
	protected bool _showCreditsUpdater;

	[Token(Token = "0x40019A0")]
	[FieldOffset(Offset = "0x151")]
	protected bool _canBeClosed;

	[Token(Token = "0x40019A1")]
	[FieldOffset(Offset = "0x158")]
	protected ClickOutsideClose _clickOutsideClose;

	[Token(Token = "0x40019A2")]
	[FieldOffset(Offset = "0x160")]
	private long _coinsReward;

	[Token(Token = "0x40019A3")]
	[FieldOffset(Offset = "0x168")]
	private long _ellenPointsReward;

	[Token(Token = "0x40019A4")]
	[FieldOffset(Offset = "0x170")]
	private KeyboardMapping _keyboardMapping;

	[Token(Token = "0x40019A5")]
	[FieldOffset(Offset = "0x178")]
	private KeyboardManager.Action _okAction;

	[Token(Token = "0x40019A6")]
	[FieldOffset(Offset = "0x180")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B6D8", Offset = "0x83B6D8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83B6D8", Offset = "0x83B6D8")]
	private Action m_OnDestroyed;

	[Token(Token = "0x1700027B")]
	public TemplateLayoutType ButtonType
	{
		[Token(Token = "0x6001A77")]
		[Address(RVA = "0x18A16E8", Offset = "0x18A16E8", VA = "0x18A16E8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001A78")]
		[Address(RVA = "0x18A16F0", Offset = "0x18A16F0", VA = "0x18A16F0")]
		set
		{
		}
	}

	[Token(Token = "0x140000BD")]
	public event Action OnDestroyed
	{
		[Token(Token = "0x6001A79")]
		[Address(RVA = "0x18A195C", Offset = "0x18A195C", VA = "0x18A195C")]
		add
		{
		}
		[Token(Token = "0x6001A7A")]
		[Address(RVA = "0x18A1A48", Offset = "0x18A1A48", VA = "0x18A1A48")]
		remove
		{
		}
	}

	[Token(Token = "0x6001A76")]
	[Address(RVA = "0x18A16D4", Offset = "0x18A16D4", VA = "0x18A16D4")]
	public MessageBoxPanel()
	{
	}

	[Token(Token = "0x6001A7B")]
	[Address(RVA = "0x18A1B34", Offset = "0x18A1B34", VA = "0x18A1B34", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001A7C")]
	[Address(RVA = "0x18A1B9C", Offset = "0x18A1B9C", VA = "0x18A1B9C", Slot = "8")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001A7D")]
	[Address(RVA = "0x18A1C98", Offset = "0x18A1C98", VA = "0x18A1C98", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001A7E")]
	[Address(RVA = "0x18A1D7C", Offset = "0x18A1D7C", VA = "0x18A1D7C", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001A7F")]
	[Address(RVA = "0x18A1E2C", Offset = "0x18A1E2C", VA = "0x18A1E2C", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001A80")]
	[Address(RVA = "0x18A1E54", Offset = "0x18A1E54", VA = "0x18A1E54", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x6001A81")]
	[Address(RVA = "0x18A16F8", Offset = "0x18A16F8", VA = "0x18A16F8")]
	protected void UpdateLayoutButtons()
	{
	}

	[Token(Token = "0x6001A82")]
	[Address(RVA = "0x18A1F3C", Offset = "0x18A1F3C", VA = "0x18A1F3C")]
	public void BasicSetup(string headerText, string descriptionText, string okButtonText)
	{
	}

	[Token(Token = "0x6001A83")]
	[Address(RVA = "0x18A1FDC", Offset = "0x18A1FDC", VA = "0x18A1FDC")]
	public void PreventClosing()
	{
	}

	[Token(Token = "0x6001A84")]
	[Address(RVA = "0x18A2078", Offset = "0x18A2078", VA = "0x18A2078")]
	public void AllowClosing()
	{
	}

	[Token(Token = "0x6001A85")]
	[Address(RVA = "0x18A2118", Offset = "0x18A2118", VA = "0x18A2118")]
	public void DisableCreditsUpdater()
	{
	}

	[Token(Token = "0x6001A86")]
	[Address(RVA = "0x18A21EC", Offset = "0x18A21EC", VA = "0x18A21EC")]
	public void EnableCreditsUpdater(long coinsAwarded, long ellenPointsAwarded)
	{
	}

	[Token(Token = "0x6001A87")]
	[Address(RVA = "0x18A22D8", Offset = "0x18A22D8", VA = "0x18A22D8")]
	public void OnClickOK()
	{
	}

	[Token(Token = "0x6001A88")]
	[Address(RVA = "0x18A24B8", Offset = "0x18A24B8", VA = "0x18A24B8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B714", Offset = "0x83B714")]
	private void _003CStart_003Em__0()
	{
	}
}
