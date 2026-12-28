using Il2CppDummyDll;

[Token(Token = "0x2000622")]
public class UserUnlinkAccountRequest : BaseRequest<UserUnlinkAccountRequest>
{
	[Token(Token = "0x6002347")]
	[Address(RVA = "0x9D0AE8", Offset = "0x9D0AE8", VA = "0x9D0AE8")]
	public UserUnlinkAccountRequest()
	{
	}

	[Token(Token = "0x6002348")]
	[Address(RVA = "0x9D0B38", Offset = "0x9D0B38", VA = "0x9D0B38")]
	public void SetupRequest(string providerName)
	{
	}

	[Token(Token = "0x6002349")]
	[Address(RVA = "0x9D0C1C", Offset = "0x9D0C1C", VA = "0x9D0C1C", Slot = "26")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x600234A")]
	[Address(RVA = "0x9D0C24", Offset = "0x9D0C24", VA = "0x9D0C24", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x600234B")]
	[Address(RVA = "0x9D0C2C", Offset = "0x9D0C2C", VA = "0x9D0C2C", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
