using Il2CppDummyDll;

[Token(Token = "0x20001E8")]
public class DebugAuthService : AuthService
{
	[Token(Token = "0x4000A5E")]
	[FieldOffset(Offset = "0x38")]
	public bool validateAuthentication;

	[Token(Token = "0x6000ACC")]
	[Address(RVA = "0x95AE38", Offset = "0x95AE38", VA = "0x95AE38")]
	public DebugAuthService()
	{
	}

	[Token(Token = "0x6000ACD")]
	[Address(RVA = "0x95AE48", Offset = "0x95AE48", VA = "0x95AE48", Slot = "4")]
	public override void Authenticate(string provider, string providerId, string providerToken, OnAuthenticationRequestComplete onComplete)
	{
	}
}
