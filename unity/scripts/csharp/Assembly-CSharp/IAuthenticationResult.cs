using Il2CppDummyDll;

[Token(Token = "0x20001E9")]
public interface IAuthenticationResult
{
	[Token(Token = "0x6000ACE")]
	string UserId();

	[Token(Token = "0x6000ACF")]
	string ProviderId();

	[Token(Token = "0x6000AD0")]
	string Token();

	[Token(Token = "0x6000AD1")]
	AuthService Service();
}
