using Il2CppDummyDll;
using MirrorsAccount;

[Token(Token = "0x2000620")]
public class RegisterNewUserRequest : BaseRequest<RegisterNewUserRequest>
{
	[Token(Token = "0x600233C")]
	[Address(RVA = "0xA202B8", Offset = "0xA202B8", VA = "0xA202B8")]
	public RegisterNewUserRequest()
	{
	}

	[Token(Token = "0x600233D")]
	[Address(RVA = "0xA20308", Offset = "0xA20308", VA = "0xA20308")]
	public void SetupRequest(User user)
	{
	}

	[Token(Token = "0x600233E")]
	[Address(RVA = "0xA20420", Offset = "0xA20420", VA = "0xA20420", Slot = "26")]
	public override bool IsReady()
	{
		return default;
	}
}
