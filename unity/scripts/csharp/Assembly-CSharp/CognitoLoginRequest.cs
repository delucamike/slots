using Il2CppDummyDll;

[Token(Token = "0x2000619")]
public class CognitoLoginRequest : BaseRequest<CognitoLoginRequest>
{
	[Token(Token = "0x6002321")]
	[Address(RVA = "0xA729F0", Offset = "0xA729F0", VA = "0xA729F0")]
	public CognitoLoginRequest()
	{
	}

	[Token(Token = "0x6002322")]
	[Address(RVA = "0xA72A40", Offset = "0xA72A40", VA = "0xA72A40")]
	public void SetupRequest(string token)
	{
	}

	[Token(Token = "0x6002323")]
	[Address(RVA = "0xA72AF8", Offset = "0xA72AF8", VA = "0xA72AF8", Slot = "26")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x6002324")]
	[Address(RVA = "0xA72B00", Offset = "0xA72B00", VA = "0xA72B00", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
