using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000028")]
public interface ISamsungAppsExtensions : IStoreExtension
{
	[Token(Token = "0x6000089")]
	void RestoreTransactions(Action<bool> callback);
}
