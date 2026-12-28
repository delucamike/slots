using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000003")]
internal class FacebookStoreBindings : INativeFacebookStore
{
	[Token(Token = "0x6000004")]
	[Address(RVA = "0x181F28C", Offset = "0x181F28C", VA = "0x181F28C", Slot = "4")]
	public bool Check()
	{
		return default;
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x181F294", Offset = "0x181F294", VA = "0x181F294", Slot = "5")]
	public void Init()
	{
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x181F2F8", Offset = "0x181F2F8", VA = "0x181F2F8", Slot = "6")]
	public void SetUnityPurchasingCallback(UnityEngine.Purchasing.UnityPurchasingCallback AsyncCallback)
	{
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x181F35C", Offset = "0x181F35C", VA = "0x181F35C", Slot = "7")]
	public void RetrieveProducts(string json)
	{
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x181F3C0", Offset = "0x181F3C0", VA = "0x181F3C0", Slot = "8")]
	public void Purchase(string productJSON, string developerPayload)
	{
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x181F424", Offset = "0x181F424", VA = "0x181F424", Slot = "9")]
	public void FinishTransaction(string productJSON, string transactionID)
	{
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x181F488", Offset = "0x181F488", VA = "0x181F488")]
	public FacebookStoreBindings()
	{
	}
}
