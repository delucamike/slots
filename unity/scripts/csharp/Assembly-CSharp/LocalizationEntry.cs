using Il2CppDummyDll;

[Token(Token = "0x200015E")]
public class LocalizationEntry
{
	[Token(Token = "0x400062A")]
	[FieldOffset(Offset = "0x10")]
	public string Key;

	[Token(Token = "0x400062B")]
	[FieldOffset(Offset = "0x18")]
	public string Index;

	[Token(Token = "0x400062C")]
	[FieldOffset(Offset = "0x20")]
	private string _text;

	[Token(Token = "0x400062D")]
	[FieldOffset(Offset = "0x28")]
	private string _origText;

	[Token(Token = "0x170000B5")]
	public string Text
	{
		[Token(Token = "0x60006C4")]
		[Address(RVA = "0x192EA88", Offset = "0x192EA88", VA = "0x192EA88")]
		get
		{
			return null;
		}
		[Token(Token = "0x60006C5")]
		[Address(RVA = "0x192EA90", Offset = "0x192EA90", VA = "0x192EA90")]
		set
		{
		}
	}

	[Token(Token = "0x170000B6")]
	public string OrigText
	{
		[Token(Token = "0x60006C6")]
		[Address(RVA = "0x192EBA0", Offset = "0x192EBA0", VA = "0x192EBA0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60006C3")]
	[Address(RVA = "0x192EA80", Offset = "0x192EA80", VA = "0x192EA80")]
	public LocalizationEntry()
	{
	}
}
