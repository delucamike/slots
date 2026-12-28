using Il2CppDummyDll;

[Token(Token = "0x2000623")]
public class LogoutRequest : BaseRequest<LogoutRequest>
{
	[Token(Token = "0x600234C")]
	[Address(RVA = "0x1936DD0", Offset = "0x1936DD0", VA = "0x1936DD0")]
	public LogoutRequest()
	{
	}

	[Token(Token = "0x600234D")]
	[Address(RVA = "0x1936E20", Offset = "0x1936E20", VA = "0x1936E20")]
	public void SetupRequest()
	{
	}

	[Token(Token = "0x600234E")]
	[Address(RVA = "0x1936EA0", Offset = "0x1936EA0", VA = "0x1936EA0", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
