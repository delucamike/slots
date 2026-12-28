using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x20006C5")]
public class RedeemCodeRequest : BaseRequest<RedeemCodeRequest>
{
	[Token(Token = "0x600269C")]
	[Address(RVA = "0x9A58BC", Offset = "0x9A58BC", VA = "0x9A58BC")]
	public RedeemCodeRequest()
	{
	}

	[Token(Token = "0x600269D")]
	[Address(RVA = "0x9A590C", Offset = "0x9A590C", VA = "0x9A590C")]
	public void SetupRequest(string codeId, [Optional] string claimerId)
	{
	}
}
