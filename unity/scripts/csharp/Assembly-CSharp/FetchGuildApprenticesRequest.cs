using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x200068C")]
public class FetchGuildApprenticesRequest : BaseRequest<FetchGuildApprenticesRequest>
{
	[Token(Token = "0x4002502")]
	[FieldOffset(Offset = "0xC0")]
	private FetchedGuildOtherMembers _requestedGuildApprentices;

	[Token(Token = "0x17000362")]
	public FetchedGuildOtherMembers RequestedGuildApprentices
	{
		[Token(Token = "0x6002590")]
		[Address(RVA = "0xA0FDCC", Offset = "0xA0FDCC", VA = "0xA0FDCC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600258F")]
	[Address(RVA = "0xA0FD7C", Offset = "0xA0FD7C", VA = "0xA0FD7C")]
	public FetchGuildApprenticesRequest()
	{
	}

	[Token(Token = "0x6002591")]
	[Address(RVA = "0xA0FDD4", Offset = "0xA0FDD4", VA = "0xA0FDD4")]
	public void SetupRequest(string guildId)
	{
	}

	[Token(Token = "0x6002592")]
	[Address(RVA = "0xA0FF00", Offset = "0xA0FF00", VA = "0xA0FF00", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
