using Il2CppDummyDll;

namespace UnityEngine.ChannelPurchase;

[Token(Token = "0x2000006")]
public class PurchaseForwardCallback : AndroidJavaProxy
{
	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x20")]
	private IPurchaseListener purchaseListener;

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x17EE74C", Offset = "0x17EE74C", VA = "0x17EE74C")]
	public PurchaseForwardCallback(IPurchaseListener purchaseListener)
	{
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x17EE7D4", Offset = "0x17EE7D4", VA = "0x17EE7D4")]
	public void onPurchaseFinished(int resultCode, AndroidJavaObject jo)
	{
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x17EEBB0", Offset = "0x17EEBB0", VA = "0x17EEBB0")]
	public void onReceiptValidated(int resultCode, AndroidJavaObject jo)
	{
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x17EEF54", Offset = "0x17EEF54", VA = "0x17EEF54")]
	public void onPurchaseConfirmed(int resultCode, string gameOrderId)
	{
	}
}
