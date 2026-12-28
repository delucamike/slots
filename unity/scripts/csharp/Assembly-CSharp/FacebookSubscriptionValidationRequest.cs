using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x20006C0")]
public class FacebookSubscriptionValidationRequest : BaseSubscriptionValidationRequest<FacebookSubscriptionValidationRequest>
{
	[Token(Token = "0x6002692")]
	[Address(RVA = "0xA08244", Offset = "0xA08244", VA = "0xA08244")]
	public FacebookSubscriptionValidationRequest()
	{
	}

	[Token(Token = "0x6002693")]
	[Address(RVA = "0xA08294", Offset = "0xA08294", VA = "0xA08294")]
	public void SetupRequest(string receipt, string analyticsUserId, float localPrice, string localCurrency, [Optional] Dictionary<string, object> customPerAnalyticsData)
	{
	}
}
