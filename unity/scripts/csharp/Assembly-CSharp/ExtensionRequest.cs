using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x200064C")]
public class ExtensionRequest : BaseRequest<ExtensionRequest>
{
	[Token(Token = "0x600246D")]
	[Address(RVA = "0x9FC5C0", Offset = "0x9FC5C0", VA = "0x9FC5C0")]
	public ExtensionRequest()
	{
	}

	[Token(Token = "0x600246E")]
	[Address(RVA = "0x9FC610", Offset = "0x9FC610", VA = "0x9FC610")]
	public void SetupRequest(string extNamespace, string extAction, [Optional] Dictionary<string, object> extBody)
	{
	}
}
