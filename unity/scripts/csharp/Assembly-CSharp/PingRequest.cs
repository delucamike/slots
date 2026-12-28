using Il2CppDummyDll;

[Token(Token = "0x2000650")]
public class PingRequest : BaseRequest<PingRequest>
{
	[Token(Token = "0x6002488")]
	[Address(RVA = "0x187A250", Offset = "0x187A250", VA = "0x187A250")]
	public PingRequest()
	{
	}

	[Token(Token = "0x6002489")]
	[Address(RVA = "0x187A2A0", Offset = "0x187A2A0", VA = "0x187A2A0")]
	public void SetupRequest()
	{
	}

	[Token(Token = "0x600248A")]
	[Address(RVA = "0x187A320", Offset = "0x187A320", VA = "0x187A320", Slot = "26")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x600248B")]
	[Address(RVA = "0x187A328", Offset = "0x187A328", VA = "0x187A328", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x600248C")]
	[Address(RVA = "0x187A398", Offset = "0x187A398", VA = "0x187A398", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
