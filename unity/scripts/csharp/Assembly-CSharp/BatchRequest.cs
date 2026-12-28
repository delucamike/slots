using Il2CppDummyDll;

[Token(Token = "0x2000685")]
public class BatchRequest : BaseRequest<BatchRequest>
{
	[Token(Token = "0x6002574")]
	[Address(RVA = "0x1912B90", Offset = "0x1912B90", VA = "0x1912B90")]
	public BatchRequest()
	{
	}

	[Token(Token = "0x6002575")]
	[Address(RVA = "0x1912BE0", Offset = "0x1912BE0", VA = "0x1912BE0")]
	public void SetupRequest(RequestParameter[] requestList, bool serialCommand = false)
	{
	}

	[Token(Token = "0x6002576")]
	[Address(RVA = "0x19131F0", Offset = "0x19131F0", VA = "0x19131F0", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
