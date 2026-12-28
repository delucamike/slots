using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000019")]
public interface IMoolahExtension : IStoreExtension
{
	[Token(Token = "0x6000039")]
	void RestoreTransactionID(Action<RestoreTransactionIDState> result);
}
