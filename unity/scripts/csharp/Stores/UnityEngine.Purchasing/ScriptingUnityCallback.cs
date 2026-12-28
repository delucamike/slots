using Il2CppDummyDll;
using Uniject;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000009")]
internal class ScriptingUnityCallback : IUnityCallback
{
	[Token(Token = "0x4000003")]
	[FieldOffset(Offset = "0x10")]
	private IUnityCallback forwardTo;

	[Token(Token = "0x4000004")]
	[FieldOffset(Offset = "0x18")]
	private IUtil util;

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x19A87D0", Offset = "0x19A87D0", VA = "0x19A87D0")]
	public ScriptingUnityCallback(IUnityCallback forwardTo, IUtil util)
	{
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x19A95B8", Offset = "0x19A95B8", VA = "0x19A95B8", Slot = "4")]
	public void OnSetupFailed(string json)
	{
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x19A96F0", Offset = "0x19A96F0", VA = "0x19A96F0", Slot = "5")]
	public void OnProductsRetrieved(string json)
	{
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x19A9828", Offset = "0x19A9828", VA = "0x19A9828", Slot = "6")]
	public void OnPurchaseSucceeded(string id, string receipt, string transactionID)
	{
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x19A998C", Offset = "0x19A998C", VA = "0x19A998C", Slot = "7")]
	public void OnPurchaseFailed(string json)
	{
	}
}
