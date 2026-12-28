using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000022")]
internal class GooglePlayAndroidJavaStore : AndroidJavaStore
{
	[Token(Token = "0x6000081")]
	[Address(RVA = "0x199F3A4", Offset = "0x199F3A4", VA = "0x199F3A4")]
	public GooglePlayAndroidJavaStore(AndroidJavaObject store)
	{
	}

	[Token(Token = "0x6000082")]
	[Address(RVA = "0x199F55C", Offset = "0x199F55C", VA = "0x199F55C", Slot = "7")]
	public override void Purchase(string productJSON, string developerPayload)
	{
	}
}
