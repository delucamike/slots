using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000030")]
public interface IUnityChannelExtensions : IStoreExtension
{
	[Token(Token = "0x600009A")]
	void ValidateReceipt(string transactionId, Action<bool, string, string> callback);

	[Token(Token = "0x600009B")]
	string GetLastPurchaseError();
}
