using System;
using System.Collections.ObjectModel;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200002E")]
internal interface INativeUnityChannelStore
{
	[Token(Token = "0x6000096")]
	void Purchase(string productId, Action<bool, string> callback);

	[Token(Token = "0x6000097")]
	void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products, Action<bool, string> callback);

	[Token(Token = "0x6000098")]
	void ValidateReceipt(string gameOrderId, Action<bool, string, string> callback);
}
