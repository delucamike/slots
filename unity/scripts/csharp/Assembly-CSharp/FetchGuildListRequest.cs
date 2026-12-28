using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x200068E")]
public class FetchGuildListRequest : BaseRequest<FetchGuildListRequest>
{
	[Token(Token = "0x4002504")]
	[FieldOffset(Offset = "0xC0")]
	private FetchedGuildList _requestedGuildList;

	[Token(Token = "0x17000364")]
	public FetchedGuildList RequestedGuildList
	{
		[Token(Token = "0x6002598")]
		[Address(RVA = "0xA10224", Offset = "0xA10224", VA = "0xA10224")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002597")]
	[Address(RVA = "0xA101D4", Offset = "0xA101D4", VA = "0xA101D4")]
	public FetchGuildListRequest()
	{
	}

	[Token(Token = "0x6002599")]
	[Address(RVA = "0xA1022C", Offset = "0xA1022C", VA = "0xA1022C")]
	public void SetupRequest()
	{
	}

	[Token(Token = "0x600259A")]
	[Address(RVA = "0xA102E0", Offset = "0xA102E0", VA = "0xA102E0", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
