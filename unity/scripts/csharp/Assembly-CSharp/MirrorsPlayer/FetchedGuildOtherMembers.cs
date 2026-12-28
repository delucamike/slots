using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006D3")]
public class FetchedGuildOtherMembers
{
	[Token(Token = "0x400255D")]
	[FieldOffset(Offset = "0x10")]
	public List<GuildPlayer> Members;

	[Token(Token = "0x60026C0")]
	[Address(RVA = "0xAA7E24", Offset = "0xAA7E24", VA = "0xAA7E24")]
	public FetchedGuildOtherMembers()
	{
	}

	[Token(Token = "0x60026C1")]
	[Address(RVA = "0xAA7E98", Offset = "0xAA7E98", VA = "0xAA7E98", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
