using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200003C")]
internal class FakeAppleExtensions : IAppleExtensions, IStoreExtension
{
	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x199DBD4", Offset = "0x199DBD4", VA = "0x199DBD4", Slot = "4")]
	public void RestoreTransactions(Action<bool> callback)
	{
	}

	[Token(Token = "0x60000D3")]
	[Address(RVA = "0x199DC30", Offset = "0x199DC30", VA = "0x199DC30", Slot = "5")]
	public void RegisterPurchaseDeferredListener(Action<Product> callback)
	{
	}

	[Token(Token = "0x60000D4")]
	[Address(RVA = "0x199DC34", Offset = "0x199DC34", VA = "0x199DC34")]
	public FakeAppleExtensions()
	{
	}
}
