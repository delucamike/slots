using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200003E")]
public interface IAppleExtensions : IStoreExtension
{
	[Token(Token = "0x60000D5")]
	void RestoreTransactions(Action<bool> callback);

	[Token(Token = "0x60000D6")]
	void RegisterPurchaseDeferredListener(Action<Product> callback);
}
