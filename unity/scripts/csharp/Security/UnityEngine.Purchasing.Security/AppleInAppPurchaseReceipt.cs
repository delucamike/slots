using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x200000F")]
public class AppleInAppPurchaseReceipt : IPurchaseReceipt
{
	[Token(Token = "0x1700001D")]
	[field: Token(Token = "0x4000022")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80ACA0", Offset = "0x80ACA0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80ACA0", Offset = "0x80ACA0")]
	internal int quantity
	{
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x17B7810", Offset = "0x17B7810", VA = "0x17B7810")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AE80", Offset = "0x80AE80")]
		set
		{
		}
	}

	[Token(Token = "0x1700001E")]
	[field: Token(Token = "0x4000023")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80ACDC", Offset = "0x80ACDC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80ACDC", Offset = "0x80ACDC")]
	public string productID
	{
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x17B7818", Offset = "0x17B7818", VA = "0x17B7818", Slot = "4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AE90", Offset = "0x80AE90")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x17B7820", Offset = "0x17B7820", VA = "0x17B7820")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AEA0", Offset = "0x80AEA0")]
		internal set
		{
		}
	}

	[Token(Token = "0x1700001F")]
	[field: Token(Token = "0x4000024")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80AD18", Offset = "0x80AD18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AD18", Offset = "0x80AD18")]
	public string transactionID
	{
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x17B7828", Offset = "0x17B7828", VA = "0x17B7828", Slot = "5")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AEB0", Offset = "0x80AEB0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x17B7830", Offset = "0x17B7830", VA = "0x17B7830")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AEC0", Offset = "0x80AEC0")]
		internal set
		{
		}
	}

	[Token(Token = "0x17000020")]
	[field: Token(Token = "0x4000025")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AD54", Offset = "0x80AD54")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80AD54", Offset = "0x80AD54")]
	internal string originalTransactionIdentifier
	{
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x17B7838", Offset = "0x17B7838", VA = "0x17B7838")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AED0", Offset = "0x80AED0")]
		set
		{
		}
	}

	[Token(Token = "0x17000021")]
	[field: Token(Token = "0x4000026")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80AD90", Offset = "0x80AD90")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AD90", Offset = "0x80AD90")]
	internal DateTime purchaseDate
	{
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x17B7840", Offset = "0x17B7840", VA = "0x17B7840")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AEE0", Offset = "0x80AEE0")]
		set
		{
		}
	}

	[Token(Token = "0x17000022")]
	[field: Token(Token = "0x4000027")]
	[field: FieldOffset(Offset = "0x40")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80ADCC", Offset = "0x80ADCC")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80ADCC", Offset = "0x80ADCC")]
	internal DateTime originalPurchaseDate
	{
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x17B7848", Offset = "0x17B7848", VA = "0x17B7848")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AEF0", Offset = "0x80AEF0")]
		set
		{
		}
	}

	[Token(Token = "0x17000023")]
	[field: Token(Token = "0x4000028")]
	[field: FieldOffset(Offset = "0x50")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AE08", Offset = "0x80AE08")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80AE08", Offset = "0x80AE08")]
	internal DateTime subscriptionExpirationDate
	{
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x17B7850", Offset = "0x17B7850", VA = "0x17B7850")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AF00", Offset = "0x80AF00")]
		set
		{
		}
	}

	[Token(Token = "0x17000024")]
	[field: Token(Token = "0x4000029")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AE44", Offset = "0x80AE44")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80AE44", Offset = "0x80AE44")]
	internal DateTime cancellationDate
	{
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x17B7858", Offset = "0x17B7858", VA = "0x17B7858")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AF10", Offset = "0x80AF10")]
		set
		{
		}
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x17B7860", Offset = "0x17B7860", VA = "0x17B7860")]
	public AppleInAppPurchaseReceipt()
	{
	}
}
