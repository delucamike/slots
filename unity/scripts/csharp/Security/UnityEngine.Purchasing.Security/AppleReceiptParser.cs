using System;
using Il2CppDummyDll;
using LipingShare.LCLib.Asn1Processor;

namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x200000D")]
public class AppleReceiptParser
{
	[Token(Token = "0x6000035")]
	[Address(RVA = "0x17B78A0", Offset = "0x17B78A0", VA = "0x17B78A0")]
	public AppleReceipt Parse(byte[] receiptData)
	{
		return null;
	}

	[Token(Token = "0x6000036")]
	[Address(RVA = "0x17B78C4", Offset = "0x17B78C4", VA = "0x17B78C4")]
	internal AppleReceipt Parse(byte[] receiptData, out PKCS7 receipt)
	{
		return null;
	}

	[Token(Token = "0x6000037")]
	[Address(RVA = "0x17B7A98", Offset = "0x17B7A98", VA = "0x17B7A98")]
	private AppleReceipt ParseReceipt(Asn1Node data)
	{
		return null;
	}

	[Token(Token = "0x6000038")]
	[Address(RVA = "0x17B803C", Offset = "0x17B803C", VA = "0x17B803C")]
	private AppleInAppPurchaseReceipt ParseInAppReceipt(Asn1Node inApp)
	{
		return null;
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0x17B8474", Offset = "0x17B8474", VA = "0x17B8474")]
	private static DateTime TryParseDateTimeNode(Asn1Node node)
	{
		return default;
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x17B85EC", Offset = "0x17B85EC", VA = "0x17B85EC")]
	public AppleReceiptParser()
	{
	}
}
