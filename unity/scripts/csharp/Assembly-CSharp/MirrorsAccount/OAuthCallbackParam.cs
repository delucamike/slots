using Il2CppDummyDll;

namespace MirrorsAccount;

[Token(Token = "0x2000626")]
public class OAuthCallbackParam
{
	[Token(Token = "0x40023B4")]
	[FieldOffset(Offset = "0x10")]
	public string Verifier;

	[Token(Token = "0x6002351")]
	[Address(RVA = "0x18B7670", Offset = "0x18B7670", VA = "0x18B7670")]
	public OAuthCallbackParam()
	{
	}

	[Token(Token = "0x6002352")]
	[Address(RVA = "0x18B76EC", Offset = "0x18B76EC", VA = "0x18B76EC")]
	public OAuthCallbackParam(string verifier)
	{
	}
}
