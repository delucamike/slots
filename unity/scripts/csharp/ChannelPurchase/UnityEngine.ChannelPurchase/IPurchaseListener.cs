using Il2CppDummyDll;

namespace UnityEngine.ChannelPurchase;

[Token(Token = "0x2000003")]
public interface IPurchaseListener
{
	[Token(Token = "0x6000004")]
	void OnPurchase(PurchaseInfo purchaseInfo);

	[Token(Token = "0x6000005")]
	void OnPurchaseFailed(string message, PurchaseInfo purchaseInfo);

	[Token(Token = "0x6000006")]
	void OnPurchaseRepeated(string productCode);

	[Token(Token = "0x6000007")]
	void OnReceiptValidate(ReceiptInfo receiptInfo);

	[Token(Token = "0x6000008")]
	void OnReceiptValidateFailed(string gameOrderId, string message);

	[Token(Token = "0x6000009")]
	void OnPurchaseConfirm(string gameOrderId);

	[Token(Token = "0x600000A")]
	void OnPurchaseConfirmFailed(string gameOrderId, string message);
}
