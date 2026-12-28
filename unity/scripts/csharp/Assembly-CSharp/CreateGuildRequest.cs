using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x200068A")]
public class CreateGuildRequest : BaseRequest<CreateGuildRequest>
{
	[Token(Token = "0x4002501")]
	[FieldOffset(Offset = "0xC0")]
	private GuildId _createdGuild;

	[Token(Token = "0x17000361")]
	public GuildId CreatedGuild
	{
		[Token(Token = "0x600258A")]
		[Address(RVA = "0x94E5BC", Offset = "0x94E5BC", VA = "0x94E5BC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002589")]
	[Address(RVA = "0x94E56C", Offset = "0x94E56C", VA = "0x94E56C")]
	public CreateGuildRequest()
	{
	}

	[Token(Token = "0x600258B")]
	[Address(RVA = "0x94E5C4", Offset = "0x94E5C4", VA = "0x94E5C4")]
	public void SetupRequest(string customData = "")
	{
	}

	[Token(Token = "0x600258C")]
	[Address(RVA = "0x94E72C", Offset = "0x94E72C", VA = "0x94E72C", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
