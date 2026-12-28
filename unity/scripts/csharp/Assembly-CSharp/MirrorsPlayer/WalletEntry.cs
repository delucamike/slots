using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006F3")]
public class WalletEntry
{
	[Token(Token = "0x40025C6")]
	[FieldOffset(Offset = "0x10")]
	public string Currency;

	[Token(Token = "0x40025C7")]
	[FieldOffset(Offset = "0x18")]
	public int Balance;

	[Token(Token = "0x6002728")]
	[Address(RVA = "0xAAACC0", Offset = "0xAAACC0", VA = "0xAAACC0")]
	public WalletEntry()
	{
	}

	[Token(Token = "0x6002729")]
	[Address(RVA = "0xAAAD40", Offset = "0xAAAD40", VA = "0xAAAD40", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
