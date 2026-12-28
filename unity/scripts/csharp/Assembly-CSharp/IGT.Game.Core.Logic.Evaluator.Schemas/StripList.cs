using System.Collections.Generic;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000899")]
[Attribute(Name = "XmlTypeAttribute", RVA = "0x854020", Offset = "0x854020")]
[Attribute(Name = "XmlRootAttribute", RVA = "0x854020", Offset = "0x854020")]
public class StripList
{
	[Token(Token = "0x170005E6")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x854168", Offset = "0x854168")]
	[field: Token(Token = "0x4002BBD")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8540B0", Offset = "0x8540B0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8540B0", Offset = "0x8540B0")]
	public string name
	{
		[Token(Token = "0x60033F7")]
		[Address(RVA = "0xCC9A00", Offset = "0xCC9A00", VA = "0xCC9A00")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854128", Offset = "0x854128")]
		get
		{
			return null;
		}
		[Token(Token = "0x60033F8")]
		[Address(RVA = "0xCC9A08", Offset = "0xCC9A08", VA = "0xCC9A08")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854138", Offset = "0x854138")]
		set
		{
		}
	}

	[Token(Token = "0x170005E7")]
	[Attribute(Name = "XmlElementAttribute", RVA = "0x854178", Offset = "0x854178")]
	[field: Token(Token = "0x4002BBE")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8540EC", Offset = "0x8540EC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8540EC", Offset = "0x8540EC")]
	public List<Strip> Strip
	{
		[Token(Token = "0x60033F9")]
		[Address(RVA = "0xCC9A10", Offset = "0xCC9A10", VA = "0xCC9A10")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854148", Offset = "0x854148")]
		get
		{
			return null;
		}
		[Token(Token = "0x60033FA")]
		[Address(RVA = "0xCC99F8", Offset = "0xCC99F8", VA = "0xCC99F8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854158", Offset = "0x854158")]
		set
		{
		}
	}

	[Token(Token = "0x60033F6")]
	[Address(RVA = "0xCC9984", Offset = "0xCC9984", VA = "0xCC9984")]
	public StripList()
	{
	}
}
