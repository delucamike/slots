using Il2CppDummyDll;
using MirrorsAccount;

[Token(Token = "0x200061C")]
public class OAuthCallbackRequest : BaseRequest<OAuthCallbackRequest>
{
	[Token(Token = "0x600232A")]
	[Address(RVA = "0x185A974", Offset = "0x185A974", VA = "0x185A974")]
	public OAuthCallbackRequest()
	{
	}

	[Token(Token = "0x600232B")]
	[Address(RVA = "0x185A9C4", Offset = "0x185A9C4", VA = "0x185A9C4")]
	public void SetupRequest(string providerName, OAuthCallbackParam oAuthCallbackParam)
	{
	}

	[Token(Token = "0x600232C")]
	[Address(RVA = "0x185AAC8", Offset = "0x185AAC8", VA = "0x185AAC8", Slot = "26")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x600232D")]
	[Address(RVA = "0x185AAD0", Offset = "0x185AAD0", VA = "0x185AAD0", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
