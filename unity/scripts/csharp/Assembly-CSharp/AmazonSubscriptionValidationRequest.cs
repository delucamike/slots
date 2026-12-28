using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x20006BB")]
public class AmazonSubscriptionValidationRequest : BaseSubscriptionValidationRequest<AmazonSubscriptionValidationRequest>
{
	[Token(Token = "0x6002682")]
	[Address(RVA = "0x18C9EA4", Offset = "0x18C9EA4", VA = "0x18C9EA4")]
	public AmazonSubscriptionValidationRequest()
	{
	}

	[Token(Token = "0x6002683")]
	[Address(RVA = "0x18C9EF4", Offset = "0x18C9EF4", VA = "0x18C9EF4")]
	public void SetupRequest(string receipt, string amazonCustomerId, string analyticsUserId, float localPrice, string localCurrency, [Optional] Dictionary<string, object> customPerAnalyticsData)
	{
	}
}
