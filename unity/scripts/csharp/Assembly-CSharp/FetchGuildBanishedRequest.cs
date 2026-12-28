using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x200068D")]
public class FetchGuildBanishedRequest : BaseRequest<FetchGuildBanishedRequest>
{
	[Token(Token = "0x4002503")]
	[FieldOffset(Offset = "0xC0")]
	private FetchedGuildOtherMembers _requestedGuildBanished;

	[Token(Token = "0x17000363")]
	public FetchedGuildOtherMembers RequestedGuildBanished
	{
		[Token(Token = "0x6002594")]
		[Address(RVA = "0xA0FFF8", Offset = "0xA0FFF8", VA = "0xA0FFF8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002593")]
	[Address(RVA = "0xA0FFA8", Offset = "0xA0FFA8", VA = "0xA0FFA8")]
	public FetchGuildBanishedRequest()
	{
	}

	[Token(Token = "0x6002595")]
	[Address(RVA = "0xA10000", Offset = "0xA10000", VA = "0xA10000")]
	public void SetupRequest(string guildId)
	{
	}

	[Token(Token = "0x6002596")]
	[Address(RVA = "0xA1012C", Offset = "0xA1012C", VA = "0xA1012C", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
