using Il2CppDummyDll;

[Token(Token = "0x2000456")]
public class RateAppPromptPanel : BaseTemplatePanel
{
	[Token(Token = "0x4001A1E")]
	[FieldOffset(Offset = "0xC8")]
	private ClickOutsideClose _clickOutsideClose;

	[Token(Token = "0x6001B07")]
	[Address(RVA = "0x9A3240", Offset = "0x9A3240", VA = "0x9A3240")]
	public RateAppPromptPanel()
	{
	}

	[Token(Token = "0x6001B08")]
	[Address(RVA = "0x9A3248", Offset = "0x9A3248", VA = "0x9A3248", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001B09")]
	[Address(RVA = "0x9A32B0", Offset = "0x9A32B0", VA = "0x9A32B0", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001B0A")]
	[Address(RVA = "0x9A32EC", Offset = "0x9A32EC", VA = "0x9A32EC")]
	public void Close()
	{
	}
}
