using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000004")]
internal class OSXStoreBindings : INativeAppleStore
{
	[Token(Token = "0x17000003")]
	public string appReceipt
	{
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x1812DC0", Offset = "0x1812DC0", VA = "0x1812DC0", Slot = "7")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x1812B68", Offset = "0x1812B68", VA = "0x1812B68", Slot = "4")]
	public void SetUnityPurchasingCallback(UnityEngine.Purchasing.UnityPurchasingCallback AsyncCallback)
	{
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x1812BCC", Offset = "0x1812BCC", VA = "0x1812BCC", Slot = "5")]
	public void RestoreTransactions()
	{
	}

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x1812C30", Offset = "0x1812C30", VA = "0x1812C30", Slot = "6")]
	public void AddTransactionObserver()
	{
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x1812C94", Offset = "0x1812C94", VA = "0x1812C94", Slot = "8")]
	public void RetrieveProducts(string json)
	{
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x1812CF8", Offset = "0x1812CF8", VA = "0x1812CF8", Slot = "9")]
	public void Purchase(string productJSON, string developerPayload)
	{
	}

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x1812D5C", Offset = "0x1812D5C", VA = "0x1812D5C", Slot = "10")]
	public void FinishTransaction(string productJSON, string transactionID)
	{
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0x1812E24", Offset = "0x1812E24", VA = "0x1812E24")]
	public OSXStoreBindings()
	{
	}
}
