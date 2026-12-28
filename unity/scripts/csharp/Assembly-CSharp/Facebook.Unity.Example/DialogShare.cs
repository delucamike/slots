using Il2CppDummyDll;

namespace Facebook.Unity.Example;

[Token(Token = "0x200083A")]
internal class DialogShare : MenuBase
{
	[Token(Token = "0x4002A0B")]
	[FieldOffset(Offset = "0x60")]
	private string shareLink;

	[Token(Token = "0x4002A0C")]
	[FieldOffset(Offset = "0x68")]
	private string shareTitle;

	[Token(Token = "0x4002A0D")]
	[FieldOffset(Offset = "0x70")]
	private string shareDescription;

	[Token(Token = "0x4002A0E")]
	[FieldOffset(Offset = "0x78")]
	private string shareImage;

	[Token(Token = "0x4002A0F")]
	[FieldOffset(Offset = "0x80")]
	private string feedTo;

	[Token(Token = "0x4002A10")]
	[FieldOffset(Offset = "0x88")]
	private string feedLink;

	[Token(Token = "0x4002A11")]
	[FieldOffset(Offset = "0x90")]
	private string feedTitle;

	[Token(Token = "0x4002A12")]
	[FieldOffset(Offset = "0x98")]
	private string feedCaption;

	[Token(Token = "0x4002A13")]
	[FieldOffset(Offset = "0xA0")]
	private string feedDescription;

	[Token(Token = "0x4002A14")]
	[FieldOffset(Offset = "0xA8")]
	private string feedImage;

	[Token(Token = "0x4002A15")]
	[FieldOffset(Offset = "0xB0")]
	private string feedMediaSource;

	[Token(Token = "0x60030AD")]
	[Address(RVA = "0x9FECA0", Offset = "0x9FECA0", VA = "0x9FECA0")]
	public DialogShare()
	{
	}

	[Token(Token = "0x60030AE")]
	[Address(RVA = "0x9FEDB4", Offset = "0x9FEDB4", VA = "0x9FEDB4", Slot = "6")]
	protected override bool ShowDialogModeSelector()
	{
		return default;
	}

	[Token(Token = "0x60030AF")]
	[Address(RVA = "0x9FEDBC", Offset = "0x9FEDBC", VA = "0x9FEDBC", Slot = "5")]
	protected override void GetGui()
	{
	}
}
