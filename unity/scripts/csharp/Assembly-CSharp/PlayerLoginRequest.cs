using Il2CppDummyDll;
using MirrorsAccount;

[Token(Token = "0x200061F")]
public class PlayerLoginRequest : BaseRequest<PlayerLoginRequest>
{
	[Token(Token = "0x6002338")]
	[Address(RVA = "0x9871D4", Offset = "0x9871D4", VA = "0x9871D4")]
	public PlayerLoginRequest()
	{
	}

	[Token(Token = "0x6002339")]
	[Address(RVA = "0x987224", Offset = "0x987224", VA = "0x987224")]
	public void SetupRequest(User user)
	{
	}

	[Token(Token = "0x600233A")]
	[Address(RVA = "0x9872E8", Offset = "0x9872E8", VA = "0x9872E8", Slot = "26")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x600233B")]
	[Address(RVA = "0x9872F0", Offset = "0x9872F0", VA = "0x9872F0", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
