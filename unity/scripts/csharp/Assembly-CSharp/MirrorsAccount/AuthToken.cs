using Il2CppDummyDll;

namespace MirrorsAccount;

[Token(Token = "0x2000624")]
public class AuthToken
{
	[Token(Token = "0x40023A6")]
	[FieldOffset(Offset = "0x10")]
	public string Id;

	[Token(Token = "0x40023A7")]
	[FieldOffset(Offset = "0x18")]
	public long Generated;

	[Token(Token = "0x40023A8")]
	[FieldOffset(Offset = "0x20")]
	public long Expire;

	[Token(Token = "0x40023A9")]
	[FieldOffset(Offset = "0x28")]
	public string UserId;

	[Token(Token = "0x600234F")]
	[Address(RVA = "0x18B75D8", Offset = "0x18B75D8", VA = "0x18B75D8")]
	public AuthToken()
	{
	}
}
