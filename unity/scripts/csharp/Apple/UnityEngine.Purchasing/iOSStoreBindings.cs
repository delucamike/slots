using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000003")]
internal class iOSStoreBindings : INativeAppleStore
{
	[Token(Token = "0x17000002")]
	public string appReceipt
	{
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x1812AFC", Offset = "0x1812AFC", VA = "0x1812AFC", Slot = "7")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x18128A4", Offset = "0x18128A4", VA = "0x18128A4", Slot = "4")]
	public void SetUnityPurchasingCallback(UnityEngine.Purchasing.UnityPurchasingCallback AsyncCallback)
	{
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x1812908", Offset = "0x1812908", VA = "0x1812908", Slot = "5")]
	public void RestoreTransactions()
	{
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x181296C", Offset = "0x181296C", VA = "0x181296C", Slot = "6")]
	public void AddTransactionObserver()
	{
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x18129D0", Offset = "0x18129D0", VA = "0x18129D0", Slot = "8")]
	public void RetrieveProducts(string json)
	{
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x1812A34", Offset = "0x1812A34", VA = "0x1812A34", Slot = "9")]
	public void Purchase(string productJSON, string developerPayload)
	{
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x1812A98", Offset = "0x1812A98", VA = "0x1812A98", Slot = "10")]
	public void FinishTransaction(string productJSON, string transactionID)
	{
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x1812B60", Offset = "0x1812B60", VA = "0x1812B60")]
	public iOSStoreBindings()
	{
	}
}
