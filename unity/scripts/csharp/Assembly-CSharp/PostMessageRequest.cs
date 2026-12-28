using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20006A2")]
public class PostMessageRequest : BaseRequest<PostMessageRequest>
{
	[Token(Token = "0x60025E1")]
	[Address(RVA = "0x98C494", Offset = "0x98C494", VA = "0x98C494")]
	public PostMessageRequest()
	{
	}

	[Token(Token = "0x60025E2")]
	[Address(RVA = "0x98C4E4", Offset = "0x98C4E4", VA = "0x98C4E4")]
	public void SetupRequest(List<string> recipients, string tag, Dictionary<string, object> message, bool social = false)
	{
	}
}
