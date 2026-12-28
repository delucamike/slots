using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000002")]
internal interface INativeFacebookStore
{
	[Token(Token = "0x6000001")]
	bool Check();

	[Token(Token = "0x6000002")]
	void Init();

	[Token(Token = "0x6000003")]
	void SetUnityPurchasingCallback(UnityEngine.Purchasing.UnityPurchasingCallback AsyncCallback);
}
