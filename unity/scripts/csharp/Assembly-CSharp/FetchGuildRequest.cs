using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x2000690")]
public class FetchGuildRequest : BaseRequest<FetchGuildRequest>
{
	[Token(Token = "0x4002506")]
	[FieldOffset(Offset = "0xC0")]
	private FetchedGuild _requestedGuild;

	[Token(Token = "0x17000366")]
	public FetchedGuild RequestedGuild
	{
		[Token(Token = "0x60025A0")]
		[Address(RVA = "0xA10604", Offset = "0xA10604", VA = "0xA10604")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600259F")]
	[Address(RVA = "0xA105B4", Offset = "0xA105B4", VA = "0xA105B4")]
	public FetchGuildRequest()
	{
	}

	[Token(Token = "0x60025A1")]
	[Address(RVA = "0xA1060C", Offset = "0xA1060C", VA = "0xA1060C")]
	public void SetupRequest(string guildId = "")
	{
	}

	[Token(Token = "0x60025A2")]
	[Address(RVA = "0xA10770", Offset = "0xA10770", VA = "0xA10770", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
