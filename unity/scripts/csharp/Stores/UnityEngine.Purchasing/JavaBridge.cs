using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000006")]
internal class JavaBridge : AndroidJavaProxy, IUnityCallback
{
	[Token(Token = "0x4000002")]
	[FieldOffset(Offset = "0x20")]
	private IUnityCallback forwardTo;

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x199F68C", Offset = "0x199F68C", VA = "0x199F68C")]
	public JavaBridge(IUnityCallback forwardTo)
	{
	}

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x199F714", Offset = "0x199F714", VA = "0x199F714")]
	public JavaBridge(IUnityCallback forwardTo, string javaInterface)
	{
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x199F798", Offset = "0x199F798", VA = "0x199F798", Slot = "9")]
	public void OnSetupFailed(string json)
	{
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x199F858", Offset = "0x199F858", VA = "0x199F858", Slot = "10")]
	public void OnProductsRetrieved(string json)
	{
	}

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x199F91C", Offset = "0x199F91C", VA = "0x199F91C", Slot = "11")]
	public void OnPurchaseSucceeded(string id, string receipt, string transactionID)
	{
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0x199F9F8", Offset = "0x199F9F8", VA = "0x199F9F8", Slot = "12")]
	public void OnPurchaseFailed(string json)
	{
	}
}
