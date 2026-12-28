using Il2CppDummyDll;

namespace MirrorsAccount;

[Token(Token = "0x2000629")]
public class OAuthStepCompleted
{
	[Token(Token = "0x40023BA")]
	[FieldOffset(Offset = "0x10")]
	public string Id;

	[Token(Token = "0x40023BB")]
	[FieldOffset(Offset = "0x18")]
	public string Generated;

	[Token(Token = "0x6002357")]
	[Address(RVA = "0x18B78B8", Offset = "0x18B78B8", VA = "0x18B78B8")]
	public OAuthStepCompleted()
	{
	}

	[Token(Token = "0x6002358")]
	[Address(RVA = "0x18B7944", Offset = "0x18B7944", VA = "0x18B7944")]
	public bool IsSuccess()
	{
		return default;
	}
}
