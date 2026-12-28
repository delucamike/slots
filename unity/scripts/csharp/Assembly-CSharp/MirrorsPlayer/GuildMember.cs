using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006D0")]
public class GuildMember
{
	[Token(Token = "0x4002559")]
	[FieldOffset(Offset = "0x10")]
	public string Id;

	[Token(Token = "0x400255A")]
	[FieldOffset(Offset = "0x18")]
	public string Role;

	[Token(Token = "0x60026BA")]
	[Address(RVA = "0xAA865C", Offset = "0xAA865C", VA = "0xAA865C")]
	public GuildMember()
	{
	}

	[Token(Token = "0x60026BB")]
	[Address(RVA = "0xAA86E8", Offset = "0xAA86E8", VA = "0xAA86E8", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
