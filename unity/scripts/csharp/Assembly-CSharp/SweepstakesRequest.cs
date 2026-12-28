using Il2CppDummyDll;

[Token(Token = "0x20001CA")]
public class SweepstakesRequest : BaseRequest<SweepstakesRequest>
{
	[Token(Token = "0x400098F")]
	private const string kEmail = "email";

	[Token(Token = "0x6000A14")]
	[Address(RVA = "0xA46F24", Offset = "0xA46F24", VA = "0xA46F24")]
	public SweepstakesRequest()
	{
	}

	[Token(Token = "0x6000A15")]
	[Address(RVA = "0xA46F74", Offset = "0xA46F74", VA = "0xA46F74")]
	public void SetupRequest(string email)
	{
	}
}
