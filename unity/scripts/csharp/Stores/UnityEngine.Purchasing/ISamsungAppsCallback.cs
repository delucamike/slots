using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000026")]
internal interface ISamsungAppsCallback
{
	[Token(Token = "0x6000087")]
	void OnTransactionsRestored(bool result);
}
