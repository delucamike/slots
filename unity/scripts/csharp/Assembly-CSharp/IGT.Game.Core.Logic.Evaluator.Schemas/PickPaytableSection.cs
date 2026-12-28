using System.Collections.Generic;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000889")]
[Attribute(Name = "XmlTypeAttribute", RVA = "0x852124", Offset = "0x852124")]
public class PickPaytableSection : PaytableSection
{
	[Token(Token = "0x170005A6")]
	[Attribute(Name = "XmlElementAttribute", RVA = "0x85227C", Offset = "0x85227C")]
	[field: Token(Token = "0x4002B79")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852168", Offset = "0x852168")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x852168", Offset = "0x852168")]
	public List<Pick> Pick
	{
		[Token(Token = "0x600334A")]
		[Address(RVA = "0xCC7F94", Offset = "0xCC7F94", VA = "0xCC7F94")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85221C", Offset = "0x85221C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600334B")]
		[Address(RVA = "0xCC7F9C", Offset = "0xCC7F9C", VA = "0xCC7F9C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85222C", Offset = "0x85222C")]
		set
		{
		}
	}

	[Token(Token = "0x170005A7")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x8522B4", Offset = "0x8522B4")]
	[field: Token(Token = "0x4002B7A")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8521A4", Offset = "0x8521A4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8521A4", Offset = "0x8521A4")]
	public PickPaytableSectionReplacementStrategy ReplacementStrategy
	{
		[Token(Token = "0x600334C")]
		[Address(RVA = "0xCC7FA4", Offset = "0xCC7FA4", VA = "0xCC7FA4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85223C", Offset = "0x85223C")]
		get
		{
			return default;
		}
		[Token(Token = "0x600334D")]
		[Address(RVA = "0xCC7FAC", Offset = "0xCC7FAC", VA = "0xCC7FAC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85224C", Offset = "0x85224C")]
		set
		{
		}
	}

	[Token(Token = "0x170005A8")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x8522C4", Offset = "0x8522C4")]
	[field: Token(Token = "0x4002B7B")]
	[field: FieldOffset(Offset = "0x2C")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8521E0", Offset = "0x8521E0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8521E0", Offset = "0x8521E0")]
	public bool ReplacementStrategySpecified
	{
		[Token(Token = "0x600334E")]
		[Address(RVA = "0xCC7FB4", Offset = "0xCC7FB4", VA = "0xCC7FB4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85225C", Offset = "0x85225C")]
		get
		{
			return default;
		}
		[Token(Token = "0x600334F")]
		[Address(RVA = "0xCC7FBC", Offset = "0xCC7FBC", VA = "0xCC7FBC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85226C", Offset = "0x85226C")]
		set
		{
		}
	}

	[Token(Token = "0x170005A9")]
	public uint TotalWeight
	{
		[Token(Token = "0x6003350")]
		[Address(RVA = "0xCC7FC8", Offset = "0xCC7FC8", VA = "0xCC7FC8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6003349")]
	[Address(RVA = "0xCC7F90", Offset = "0xCC7F90", VA = "0xCC7F90")]
	public PickPaytableSection()
	{
	}

	[Token(Token = "0x6003351")]
	[Address(RVA = "0xCC7FD0", Offset = "0xCC7FD0", VA = "0xCC7FD0")]
	public Pick GetPickByWeight(uint weight)
	{
		return null;
	}

	[Token(Token = "0x6003352")]
	[Address(RVA = "0xCC7FE4", Offset = "0xCC7FE4", VA = "0xCC7FE4")]
	public Pick GetPickByName(string requestedName)
	{
		return null;
	}

	[Token(Token = "0x6003353")]
	[Address(RVA = "0xCC8048", Offset = "0xCC8048", VA = "0xCC8048")]
	public uint GetWeightForPick(string pickName)
	{
		return default;
	}
}
