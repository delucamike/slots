using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x200000E")]
public class AppleReceipt
{
	[Token(Token = "0x4000021")]
	[FieldOffset(Offset = "0x48")]
	public AppleInAppPurchaseReceipt[] inAppPurchaseReceipts;

	[Token(Token = "0x17000017")]
	[field: Token(Token = "0x400001B")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AAD8", Offset = "0x80AAD8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80AAD8", Offset = "0x80AAD8")]
	internal string bundleID
	{
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x17B7868", Offset = "0x17B7868", VA = "0x17B7868")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AC40", Offset = "0x80AC40")]
		set
		{
		}
	}

	[Token(Token = "0x17000018")]
	[field: Token(Token = "0x400001C")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80AB14", Offset = "0x80AB14")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AB14", Offset = "0x80AB14")]
	internal string appVersion
	{
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x17B7870", Offset = "0x17B7870", VA = "0x17B7870")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AC50", Offset = "0x80AC50")]
		set
		{
		}
	}

	[Token(Token = "0x17000019")]
	[field: Token(Token = "0x400001D")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AB50", Offset = "0x80AB50")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80AB50", Offset = "0x80AB50")]
	internal byte[] opaque
	{
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x17B7878", Offset = "0x17B7878", VA = "0x17B7878")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AC60", Offset = "0x80AC60")]
		set
		{
		}
	}

	[Token(Token = "0x1700001A")]
	[field: Token(Token = "0x400001E")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80AB8C", Offset = "0x80AB8C")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AB8C", Offset = "0x80AB8C")]
	internal byte[] hash
	{
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x17B7880", Offset = "0x17B7880", VA = "0x17B7880")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AC70", Offset = "0x80AC70")]
		set
		{
		}
	}

	[Token(Token = "0x1700001B")]
	[field: Token(Token = "0x400001F")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80ABC8", Offset = "0x80ABC8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80ABC8", Offset = "0x80ABC8")]
	internal string originalApplicationVersion
	{
		[Token(Token = "0x600003F")]
		[Address(RVA = "0x17B7888", Offset = "0x17B7888", VA = "0x17B7888")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AC80", Offset = "0x80AC80")]
		set
		{
		}
	}

	[Token(Token = "0x1700001C")]
	[field: Token(Token = "0x4000020")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x80AC04", Offset = "0x80AC04")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AC04", Offset = "0x80AC04")]
	internal DateTime receiptCreationDate
	{
		[Token(Token = "0x6000040")]
		[Address(RVA = "0x17B7890", Offset = "0x17B7890", VA = "0x17B7890")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x80AC90", Offset = "0x80AC90")]
		set
		{
		}
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x17B7898", Offset = "0x17B7898", VA = "0x17B7898")]
	public AppleReceipt()
	{
	}
}
