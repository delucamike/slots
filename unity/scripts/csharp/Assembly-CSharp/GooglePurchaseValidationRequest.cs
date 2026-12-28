using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x20006C1")]
public class GooglePurchaseValidationRequest : BasePurchaseValidationRequest<GooglePurchaseValidationRequest>
{
	[Token(Token = "0x6002694")]
	[Address(RVA = "0x9AC254", Offset = "0x9AC254", VA = "0x9AC254")]
	public GooglePurchaseValidationRequest()
	{
	}

	[Token(Token = "0x6002695")]
	[Address(RVA = "0x9AC2A4", Offset = "0x9AC2A4", VA = "0x9AC2A4")]
	public void SetupRequest(string signature, string data, string analyticsUserId, float localPrice, string localCurrency, [Optional] Dictionary<string, object> customPerAnalyticsData)
	{
	}
}
