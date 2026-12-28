using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x20006C4")]
public class IosSubscriptionValidationRequest : BaseSubscriptionValidationRequest<IosSubscriptionValidationRequest>
{
	[Token(Token = "0x600269A")]
	[Address(RVA = "0x903F08", Offset = "0x903F08", VA = "0x903F08")]
	public IosSubscriptionValidationRequest()
	{
	}

	[Token(Token = "0x600269B")]
	[Address(RVA = "0x903F58", Offset = "0x903F58", VA = "0x903F58")]
	public void SetupRequest(string receipt, string analyticsUserId, float localPrice, string localCurrency, string transactionId, [Optional] Dictionary<string, object> customPerAnalyticsData)
	{
	}
}
