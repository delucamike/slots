using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing.Default;

[Token(Token = "0x2000005")]
public class WinProductDescription
{
	[Token(Token = "0x17000001")]
	[field: Token(Token = "0x4000001")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810314", Offset = "0x810314")]
	private string platformSpecificID
	{
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x1812F40", Offset = "0x1812F40", VA = "0x1812F40")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8103A4", Offset = "0x8103A4")]
		set
		{
		}
	}

	[Token(Token = "0x17000002")]
	[field: Token(Token = "0x4000002")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810324", Offset = "0x810324")]
	private string price
	{
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1812F48", Offset = "0x1812F48", VA = "0x1812F48")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8103B4", Offset = "0x8103B4")]
		set
		{
		}
	}

	[Token(Token = "0x17000003")]
	[field: Token(Token = "0x4000003")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810334", Offset = "0x810334")]
	private string title
	{
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1812F50", Offset = "0x1812F50", VA = "0x1812F50")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8103C4", Offset = "0x8103C4")]
		set
		{
		}
	}

	[Token(Token = "0x17000004")]
	[field: Token(Token = "0x4000004")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810344", Offset = "0x810344")]
	private string description
	{
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1812F58", Offset = "0x1812F58", VA = "0x1812F58")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8103D4", Offset = "0x8103D4")]
		set
		{
		}
	}

	[Token(Token = "0x17000005")]
	[field: Token(Token = "0x4000005")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810354", Offset = "0x810354")]
	private string ISOCurrencyCode
	{
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x1812F60", Offset = "0x1812F60", VA = "0x1812F60")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8103E4", Offset = "0x8103E4")]
		set
		{
		}
	}

	[Token(Token = "0x17000006")]
	[field: Token(Token = "0x4000006")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810364", Offset = "0x810364")]
	private decimal priceDecimal
	{
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x1812F68", Offset = "0x1812F68", VA = "0x1812F68")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8103F4", Offset = "0x8103F4")]
		set
		{
		}
	}

	[Token(Token = "0x17000007")]
	[field: Token(Token = "0x4000007")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810374", Offset = "0x810374")]
	private string receipt
	{
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x1812F70", Offset = "0x1812F70", VA = "0x1812F70")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810404", Offset = "0x810404")]
		set
		{
		}
	}

	[Token(Token = "0x17000008")]
	[field: Token(Token = "0x4000008")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810384", Offset = "0x810384")]
	private string transactionID
	{
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x1812F78", Offset = "0x1812F78", VA = "0x1812F78")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810414", Offset = "0x810414")]
		set
		{
		}
	}

	[Token(Token = "0x17000009")]
	[field: Token(Token = "0x4000009")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810394", Offset = "0x810394")]
	private bool consumable
	{
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x1812F80", Offset = "0x1812F80", VA = "0x1812F80")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x810424", Offset = "0x810424")]
		set
		{
		}
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x1812F8C", Offset = "0x1812F8C", VA = "0x1812F8C")]
	public WinProductDescription(string id, string price, string title, string description, string isoCode, decimal priceD, [Optional] string receipt, [Optional] string transactionId, bool consumable = false)
	{
	}
}
