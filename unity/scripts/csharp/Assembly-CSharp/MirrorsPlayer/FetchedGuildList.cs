using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006CF")]
public class FetchedGuildList
{
	[Token(Token = "0x4002558")]
	[FieldOffset(Offset = "0x10")]
	public List<string> List;

	[Token(Token = "0x60026B8")]
	[Address(RVA = "0xAA79B0", Offset = "0xAA79B0", VA = "0xAA79B0")]
	public FetchedGuildList()
	{
	}

	[Token(Token = "0x60026B9")]
	[Address(RVA = "0xAA7A24", Offset = "0xAA7A24", VA = "0xAA7A24", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
