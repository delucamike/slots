using Il2CppDummyDll;

namespace MirrorsAccount;

[Token(Token = "0x200062A")]
public class OAuthStepToken
{
	[Token(Token = "0x40023BC")]
	[FieldOffset(Offset = "0x10")]
	public string Oauth_token;

	[Token(Token = "0x6002359")]
	[Address(RVA = "0x18B79C0", Offset = "0x18B79C0", VA = "0x18B79C0")]
	public OAuthStepToken()
	{
	}

	[Token(Token = "0x600235A")]
	[Address(RVA = "0x18B7A3C", Offset = "0x18B7A3C", VA = "0x18B7A3C")]
	public bool IsValid()
	{
		return default;
	}
}
