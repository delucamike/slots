using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001EA")]
public class OnlineAuthService : AuthService
{
	[Token(Token = "0x4000A5F")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _serviceUrl;

	[Token(Token = "0x4000A60")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _serviceRevision;

	[Token(Token = "0x6000AD2")]
	[Address(RVA = "0x185E274", Offset = "0x185E274", VA = "0x185E274")]
	public OnlineAuthService()
	{
	}

	[Token(Token = "0x6000AD3")]
	[Address(RVA = "0x185E2FC", Offset = "0x185E2FC", VA = "0x185E2FC", Slot = "4")]
	public override void Authenticate(string provider, string providerId, string providerToken, OnAuthenticationRequestComplete onComplete)
	{
	}

	[Token(Token = "0x6000AD4")]
	[Address(RVA = "0x185E684", Offset = "0x185E684", VA = "0x185E684")]
	private TokenPayload DecodeToken(string accessToken)
	{
		return null;
	}

	[Token(Token = "0x6000AD5")]
	[Address(RVA = "0x185E7CC", Offset = "0x185E7CC", VA = "0x185E7CC")]
	private byte[] Base64UrlDecode(string input)
	{
		return null;
	}
}
