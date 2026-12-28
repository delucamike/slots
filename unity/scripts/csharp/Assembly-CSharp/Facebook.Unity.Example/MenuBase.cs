using Il2CppDummyDll;

namespace Facebook.Unity.Example;

[Token(Token = "0x2000835")]
internal abstract class MenuBase : ConsoleBase
{
	[Token(Token = "0x4002A00")]
	[FieldOffset(Offset = "0x0")]
	private static ShareDialogMode shareDialogMode;

	[Token(Token = "0x6003099")]
	[Address(RVA = "0x9FC768", Offset = "0x9FC768", VA = "0x9FC768")]
	protected MenuBase()
	{
	}

	[Token(Token = "0x600309A")]
	protected abstract void GetGui();

	[Token(Token = "0x600309B")]
	[Address(RVA = "0xA016D4", Offset = "0xA016D4", VA = "0xA016D4", Slot = "6")]
	protected virtual bool ShowDialogModeSelector()
	{
		return default;
	}

	[Token(Token = "0x600309C")]
	[Address(RVA = "0xA016DC", Offset = "0xA016DC", VA = "0xA016DC", Slot = "7")]
	protected virtual bool ShowBackButton()
	{
		return default;
	}

	[Token(Token = "0x600309D")]
	[Address(RVA = "0x9FFC04", Offset = "0x9FFC04", VA = "0x9FFC04")]
	protected void HandleResult(IResult result)
	{
	}

	[Token(Token = "0x600309E")]
	[Address(RVA = "0xA016E4", Offset = "0xA016E4", VA = "0xA016E4")]
	protected void OnGUI()
	{
	}

	[Token(Token = "0x600309F")]
	[Address(RVA = "0xA01BDC", Offset = "0xA01BDC", VA = "0xA01BDC")]
	private void AddStatus()
	{
	}

	[Token(Token = "0x60030A0")]
	[Address(RVA = "0xA01D3C", Offset = "0xA01D3C", VA = "0xA01D3C")]
	private void AddBackButton()
	{
	}

	[Token(Token = "0x60030A1")]
	[Address(RVA = "0xA01E38", Offset = "0xA01E38", VA = "0xA01E38")]
	private void AddLogButton()
	{
	}

	[Token(Token = "0x60030A2")]
	[Address(RVA = "0xA01EE0", Offset = "0xA01EE0", VA = "0xA01EE0")]
	private void AddDialogModeButtons()
	{
	}

	[Token(Token = "0x60030A3")]
	[Address(RVA = "0xA02230", Offset = "0xA02230", VA = "0xA02230")]
	private void AddDialogModeButton(ShareDialogMode mode)
	{
	}
}
