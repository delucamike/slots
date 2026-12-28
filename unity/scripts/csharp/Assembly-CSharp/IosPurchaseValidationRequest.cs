using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x20006C3")]
public class IosPurchaseValidationRequest : BasePurchaseValidationRequest<IosPurchaseValidationRequest>
{
	[Token(Token = "0x6002698")]
	[Address(RVA = "0x903B68", Offset = "0x903B68", VA = "0x903B68")]
	public IosPurchaseValidationRequest()
	{
	}

	[Token(Token = "0x6002699")]
	[Address(RVA = "0x903BB8", Offset = "0x903BB8", VA = "0x903BB8")]
	public void SetupRequest(string receipt, string analyticsUserId, float localPrice, string localCurrency, string transactionId, [Optional] Dictionary<string, object> customPerAnalyticsData)
	{
	}
}
