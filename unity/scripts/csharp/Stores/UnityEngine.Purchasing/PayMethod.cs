using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000021")]
internal class PayMethod
{
	[Token(Token = "0x600007F")]
	[Address(RVA = "0x19A52F0", Offset = "0x19A52F0", VA = "0x19A52F0")]
	public static void showPayWebView(string paymentURL, string authGlobal, string transactionId, string hashKey, string customID)
	{
	}

	[Token(Token = "0x6000080")]
	[Address(RVA = "0x19A425C", Offset = "0x19A425C", VA = "0x19A425C")]
	public static string getDeviceID()
	{
		return null;
	}
}
