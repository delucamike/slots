using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006F4")]
public class WalletList
{
	[Token(Token = "0x40025C8")]
	[FieldOffset(Offset = "0x10")]
	public List<WalletEntry> List;

	[Token(Token = "0x600272A")]
	[Address(RVA = "0xAAAE18", Offset = "0xAAAE18", VA = "0xAAAE18")]
	public WalletList()
	{
	}

	[Token(Token = "0x600272B")]
	[Address(RVA = "0xAAAE8C", Offset = "0xAAAE8C", VA = "0xAAAE8C", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
