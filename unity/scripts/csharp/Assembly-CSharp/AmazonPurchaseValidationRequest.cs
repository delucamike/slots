using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x20006BA")]
public class AmazonPurchaseValidationRequest : BasePurchaseValidationRequest<AmazonPurchaseValidationRequest>
{
	[Token(Token = "0x6002680")]
	[Address(RVA = "0x18C9B18", Offset = "0x18C9B18", VA = "0x18C9B18")]
	public AmazonPurchaseValidationRequest()
	{
	}

	[Token(Token = "0x6002681")]
	[Address(RVA = "0x18C9B68", Offset = "0x18C9B68", VA = "0x18C9B68")]
	public void SetupRequest(string receiptId, string amazonUserId, string userId, float localPrice, string localCurrency, [Optional] Dictionary<string, object> customPerAnalyticsData)
	{
	}
}
