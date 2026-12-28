using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Serializable]
[Token(Token = "0x2000037")]
public class UnityChannelPurchaseReceipt
{
	[Token(Token = "0x400009A")]
	[FieldOffset(Offset = "0x10")]
	public string storeSpecificId;

	[Token(Token = "0x400009B")]
	[FieldOffset(Offset = "0x18")]
	public string transactionId;

	[Token(Token = "0x400009C")]
	[FieldOffset(Offset = "0x20")]
	public string orderQueryToken;

	[Token(Token = "0x60000C0")]
	[Address(RVA = "0x19AFBE0", Offset = "0x19AFBE0", VA = "0x19AFBE0")]
	public UnityChannelPurchaseReceipt()
	{
	}
}
