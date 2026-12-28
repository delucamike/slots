using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200005D")]
internal class JSONStore : AbstractStore, IUnityCallback
{
	[Token(Token = "0x40000FF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	protected IStoreCallback unity;

	[Token(Token = "0x4000100")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private UnityEngine.Purchasing.INativeStore store;

	[Token(Token = "0x4000101")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private Dictionary<string, object> promoPayload;

	[Token(Token = "0x600014A")]
	[Address(RVA = "0x1998E60", Offset = "0x1998E60", VA = "0x1998E60")]
	public JSONStore()
	{
	}

	[Token(Token = "0x600014B")]
	[Address(RVA = "0x1998F60", Offset = "0x1998F60", VA = "0x1998F60")]
	public void SetNativeStore(UnityEngine.Purchasing.INativeStore native)
	{
	}

	[Token(Token = "0x600014C")]
	[Address(RVA = "0x199DDB8", Offset = "0x199DDB8", VA = "0x199DDB8", Slot = "8")]
	public override void Initialize(IStoreCallback callback)
	{
	}

	[Token(Token = "0x600014D")]
	[Address(RVA = "0x19A104C", Offset = "0x19A104C", VA = "0x19A104C", Slot = "9")]
	public override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products)
	{
	}

	[Token(Token = "0x600014E")]
	[Address(RVA = "0x19A1118", Offset = "0x19A1118", VA = "0x19A1118", Slot = "10")]
	public override void Purchase(ProductDefinition product, string developerPayload)
	{
	}

	[Token(Token = "0x600014F")]
	[Address(RVA = "0x19A1420", Offset = "0x19A1420", VA = "0x19A1420", Slot = "11")]
	public override void FinishTransaction(ProductDefinition product, string transactionId)
	{
	}

	[Token(Token = "0x6000150")]
	[Address(RVA = "0x199A230", Offset = "0x199A230", VA = "0x199A230", Slot = "12")]
	public void OnSetupFailed(string reason)
	{
	}

	[Token(Token = "0x6000151")]
	[Address(RVA = "0x19A1514", Offset = "0x19A1514", VA = "0x19A1514", Slot = "16")]
	public virtual void OnProductsRetrieved(string json)
	{
	}

	[Token(Token = "0x6000152")]
	[Address(RVA = "0x199A3E8", Offset = "0x199A3E8", VA = "0x199A3E8", Slot = "14")]
	public void OnPurchaseSucceeded(string id, string receipt, string transactionID)
	{
	}

	[Token(Token = "0x6000153")]
	[Address(RVA = "0x199A6B8", Offset = "0x199A6B8", VA = "0x199A6B8", Slot = "15")]
	public void OnPurchaseFailed(string json)
	{
	}

	[Token(Token = "0x6000154")]
	[Address(RVA = "0x199F174", Offset = "0x199F174", VA = "0x199F174")]
	public void OnPurchaseFailed(PurchaseFailureDescription failure, [Optional] string json)
	{
	}
}
