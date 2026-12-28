using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x20006BE")]
public class FacebookPurchaseValidationRequest : BasePurchaseValidationRequest<FacebookPurchaseValidationRequest>
{
	[Token(Token = "0x600268E")]
	[Address(RVA = "0xA07DEC", Offset = "0xA07DEC", VA = "0xA07DEC")]
	public FacebookPurchaseValidationRequest()
	{
	}

	[Token(Token = "0x600268F")]
	[Address(RVA = "0xA07E3C", Offset = "0xA07E3C", VA = "0xA07E3C")]
	public void SetupRequest(string receipt, string analyticsUserId, float localPrice, string localCurrency, [Optional] Dictionary<string, object> customPerAnalyticsData)
	{
	}
}
