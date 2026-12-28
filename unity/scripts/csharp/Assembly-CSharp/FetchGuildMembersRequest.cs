using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x200068F")]
public class FetchGuildMembersRequest : BaseRequest<FetchGuildMembersRequest>
{
	[Token(Token = "0x4002505")]
	[FieldOffset(Offset = "0xC0")]
	private FetchedGuildMembers _requestedGuildMembers;

	[Token(Token = "0x17000365")]
	public FetchedGuildMembers RequestedGuildMembers
	{
		[Token(Token = "0x600259C")]
		[Address(RVA = "0xA103D8", Offset = "0xA103D8", VA = "0xA103D8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600259B")]
	[Address(RVA = "0xA10388", Offset = "0xA10388", VA = "0xA10388")]
	public FetchGuildMembersRequest()
	{
	}

	[Token(Token = "0x600259D")]
	[Address(RVA = "0xA103E0", Offset = "0xA103E0", VA = "0xA103E0")]
	public void SetupRequest(string guildId)
	{
	}

	[Token(Token = "0x600259E")]
	[Address(RVA = "0xA1050C", Offset = "0xA1050C", VA = "0xA1050C", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
