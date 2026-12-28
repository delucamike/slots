using Il2CppDummyDll;

[Token(Token = "0x20006A6")]
public class FetchPlayerScoreRequest : BaseRequest<FetchPlayerScoreRequest>
{
	[Token(Token = "0x4002519")]
	[FieldOffset(Offset = "0xC0")]
	private string _id;

	[Token(Token = "0x17000378")]
	public string Id
	{
		[Token(Token = "0x60025F8")]
		[Address(RVA = "0xA111EC", Offset = "0xA111EC", VA = "0xA111EC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025F7")]
	[Address(RVA = "0xA1119C", Offset = "0xA1119C", VA = "0xA1119C")]
	public FetchPlayerScoreRequest()
	{
	}

	[Token(Token = "0x60025F9")]
	[Address(RVA = "0xA111F4", Offset = "0xA111F4", VA = "0xA111F4")]
	public void SetupRequest(string playerId)
	{
	}

	[Token(Token = "0x60025FA")]
	[Address(RVA = "0xA112C0", Offset = "0xA112C0", VA = "0xA112C0")]
	private string GetRequestUrl(string playerId)
	{
		return null;
	}

	[Token(Token = "0x60025FB")]
	[Address(RVA = "0xA113A0", Offset = "0xA113A0", VA = "0xA113A0", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
