using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000005")]
internal interface IUnityCallback
{
	[Token(Token = "0x600000A")]
	void OnSetupFailed(string json);

	[Token(Token = "0x600000B")]
	void OnProductsRetrieved(string json);

	[Token(Token = "0x600000C")]
	void OnPurchaseSucceeded(string id, string receipt, string transactionID);

	[Token(Token = "0x600000D")]
	void OnPurchaseFailed(string json);
}
