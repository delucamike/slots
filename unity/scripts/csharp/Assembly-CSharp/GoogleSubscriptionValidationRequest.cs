using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x20006C2")]
public class GoogleSubscriptionValidationRequest : BaseSubscriptionValidationRequest<GoogleSubscriptionValidationRequest>
{
	[Token(Token = "0x6002696")]
	[Address(RVA = "0x9AC5E0", Offset = "0x9AC5E0", VA = "0x9AC5E0")]
	public GoogleSubscriptionValidationRequest()
	{
	}

	[Token(Token = "0x6002697")]
	[Address(RVA = "0x9AC630", Offset = "0x9AC630", VA = "0x9AC630")]
	public void SetupRequest(string packageName, string productId, string receipt, string analyticsUserId, float localPrice, string localCurrency, [Optional] Dictionary<string, object> customPerAnalyticsData)
	{
	}
}
