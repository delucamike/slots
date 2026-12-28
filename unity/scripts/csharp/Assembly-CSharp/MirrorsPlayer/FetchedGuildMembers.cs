using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006D2")]
public class FetchedGuildMembers
{
	[Token(Token = "0x400255C")]
	[FieldOffset(Offset = "0x10")]
	public List<GuildMember> Members;

	[Token(Token = "0x60026BE")]
	[Address(RVA = "0xAA7BDC", Offset = "0xAA7BDC", VA = "0xAA7BDC")]
	public FetchedGuildMembers()
	{
	}

	[Token(Token = "0x60026BF")]
	[Address(RVA = "0xAA7C50", Offset = "0xAA7C50", VA = "0xAA7C50", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
