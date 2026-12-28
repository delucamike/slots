using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000004")]
internal class TizenStoreBindings : INativeTizenStore
{
	[Token(Token = "0x6000007")]
	[Address(RVA = "0x180E088", Offset = "0x180E088", VA = "0x180E088", Slot = "5")]
	public void SetGroupId(string group)
	{
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x180E0EC", Offset = "0x180E0EC", VA = "0x180E0EC", Slot = "4")]
	public void SetUnityPurchasingCallback(UnityNativePurchasingCallback AsyncCallback)
	{
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x180E150", Offset = "0x180E150", VA = "0x180E150", Slot = "6")]
	public void RetrieveProducts(string json)
	{
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x180E1B4", Offset = "0x180E1B4", VA = "0x180E1B4", Slot = "7")]
	public void Purchase(string productJSON, string developerPayload)
	{
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x180E218", Offset = "0x180E218", VA = "0x180E218", Slot = "8")]
	public void FinishTransaction(string productJSON, string transactionId)
	{
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x180E27C", Offset = "0x180E27C", VA = "0x180E27C")]
	public TizenStoreBindings()
	{
	}
}
