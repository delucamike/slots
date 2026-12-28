using Il2CppDummyDll;

namespace UnityEngine.ChannelPurchase;

[Token(Token = "0x2000002")]
public class PurchaseService
{
	[Token(Token = "0x4000001")]
	[FieldOffset(Offset = "0x0")]
	private static AndroidJavaClass serviceClass;

	[Token(Token = "0x6000001")]
	[Address(RVA = "0x17EF78C", Offset = "0x17EF78C", VA = "0x17EF78C")]
	public static void Purchase(string productCode, string gameOrderId, IPurchaseListener listener)
	{
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x17EF9C4", Offset = "0x17EF9C4", VA = "0x17EF9C4")]
	public static void ValidateReceipt(string gameOrderId, IPurchaseListener listener)
	{
	}
}
