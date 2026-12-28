using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000002")]
internal interface INativeAppleStore
{
	[Token(Token = "0x17000001")]
	string appReceipt
	{
		[Token(Token = "0x6000004")]
		get;
	}

	[Token(Token = "0x6000001")]
	void SetUnityPurchasingCallback(UnityEngine.Purchasing.UnityPurchasingCallback AsyncCallback);

	[Token(Token = "0x6000002")]
	void RestoreTransactions();

	[Token(Token = "0x6000003")]
	void AddTransactionObserver();
}
