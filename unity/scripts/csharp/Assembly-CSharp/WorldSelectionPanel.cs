using Il2CppDummyDll;

[Token(Token = "0x2000485")]
public class WorldSelectionPanel : BaseTemplatePanel
{
	[Token(Token = "0x4001BE2")]
	[FieldOffset(Offset = "0xC8")]
	private ClickOutsideClose _clickOutsideClose;

	[Token(Token = "0x6001C7F")]
	[Address(RVA = "0x1767E40", Offset = "0x1767E40", VA = "0x1767E40")]
	public WorldSelectionPanel()
	{
	}

	[Token(Token = "0x6001C80")]
	[Address(RVA = "0x1767E48", Offset = "0x1767E48", VA = "0x1767E48", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001C81")]
	[Address(RVA = "0x1767EB0", Offset = "0x1767EB0", VA = "0x1767EB0", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001C82")]
	[Address(RVA = "0x1767FCC", Offset = "0x1767FCC", VA = "0x1767FCC", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001C83")]
	[Address(RVA = "0x17680A8", Offset = "0x17680A8", VA = "0x17680A8", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x6001C84")]
	[Address(RVA = "0x1768184", Offset = "0x1768184", VA = "0x1768184")]
	private void OnLeavingSceneClose(string obj)
	{
	}
}
