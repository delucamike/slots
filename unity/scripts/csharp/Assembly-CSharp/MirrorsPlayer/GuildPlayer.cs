using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006D1")]
public class GuildPlayer
{
	[Token(Token = "0x400255B")]
	[FieldOffset(Offset = "0x10")]
	public string Id;

	[Token(Token = "0x60026BC")]
	[Address(RVA = "0xAA88F0", Offset = "0xAA88F0", VA = "0xAA88F0")]
	public GuildPlayer()
	{
	}

	[Token(Token = "0x60026BD")]
	[Address(RVA = "0xAA896C", Offset = "0xAA896C", VA = "0xAA896C", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
