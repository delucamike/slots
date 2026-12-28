using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006E5")]
public class Player
{
	[Token(Token = "0x4002582")]
	[FieldOffset(Offset = "0x10")]
	public string Id;

	[Token(Token = "0x4002583")]
	[FieldOffset(Offset = "0x18")]
	public string GuildId;

	[Token(Token = "0x4002584")]
	[FieldOffset(Offset = "0x20")]
	public string AvatarImageUrl;

	[Token(Token = "0x60026DF")]
	[Address(RVA = "0xAA9434", Offset = "0xAA9434", VA = "0xAA9434")]
	public Player()
	{
	}
}
