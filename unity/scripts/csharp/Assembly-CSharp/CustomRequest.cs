using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x200064B")]
public class CustomRequest : BaseRequest<CustomRequest>
{
	[Token(Token = "0x600246B")]
	[Address(RVA = "0x95356C", Offset = "0x95356C", VA = "0x95356C")]
	public CustomRequest()
	{
	}

	[Token(Token = "0x600246C")]
	[Address(RVA = "0x9535BC", Offset = "0x9535BC", VA = "0x9535BC")]
	public void SetupRequest(RequestMode verb, string url, [Optional] Dictionary<string, object> body, [Optional] Dictionary<string, object> urlParam, int conditionFlags = 0)
	{
	}
}
