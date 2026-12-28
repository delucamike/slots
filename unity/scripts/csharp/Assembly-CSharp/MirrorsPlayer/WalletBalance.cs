using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006F5")]
public class WalletBalance
{
	[Token(Token = "0x40025C9")]
	[FieldOffset(Offset = "0x10")]
	public int Balance;

	[Token(Token = "0x600272C")]
	[Address(RVA = "0xAAAAB0", Offset = "0xAAAAB0", VA = "0xAAAAB0")]
	public WalletBalance()
	{
	}

	[Token(Token = "0x600272D")]
	[Address(RVA = "0xAAAAD8", Offset = "0xAAAAD8", VA = "0xAAAAD8", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
