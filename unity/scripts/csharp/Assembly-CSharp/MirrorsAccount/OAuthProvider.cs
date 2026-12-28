using Il2CppDummyDll;

namespace MirrorsAccount;

[Token(Token = "0x2000628")]
public class OAuthProvider
{
	[Token(Token = "0x40023B8")]
	[FieldOffset(Offset = "0x10")]
	public string Name;

	[Token(Token = "0x40023B9")]
	[FieldOffset(Offset = "0x18")]
	public string Identifier;

	[Token(Token = "0x6002355")]
	[Address(RVA = "0x18B77F4", Offset = "0x18B77F4", VA = "0x18B77F4")]
	public OAuthProvider()
	{
	}

	[Token(Token = "0x6002356")]
	[Address(RVA = "0x18B7880", Offset = "0x18B7880", VA = "0x18B7880")]
	public OAuthProvider(string name, string id)
	{
	}
}
