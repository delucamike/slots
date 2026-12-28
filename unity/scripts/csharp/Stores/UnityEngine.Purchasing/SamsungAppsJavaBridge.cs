using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000029")]
internal class SamsungAppsJavaBridge : AndroidJavaProxy, ISamsungAppsCallback
{
	[Token(Token = "0x4000083")]
	[FieldOffset(Offset = "0x20")]
	private ISamsungAppsCallback forwardTo;

	[Token(Token = "0x600008A")]
	[Address(RVA = "0x19A9230", Offset = "0x19A9230", VA = "0x19A9230")]
	public SamsungAppsJavaBridge(ISamsungAppsCallback forwardTo)
	{
	}

	[Token(Token = "0x600008B")]
	[Address(RVA = "0x19A92B8", Offset = "0x19A92B8", VA = "0x19A92B8", Slot = "9")]
	public void OnTransactionsRestored(bool result)
	{
	}
}
