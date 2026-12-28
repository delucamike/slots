using System.Collections.Generic;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000879")]
[Attribute(Name = "XmlTypeAttribute", RVA = "0x850FCC", Offset = "0x850FCC")]
[Attribute(Name = "XmlRootAttribute", RVA = "0x850FCC", Offset = "0x850FCC")]
public class PatternList
{
	[Token(Token = "0x17000574")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x851114", Offset = "0x851114")]
	[field: Token(Token = "0x4002B29")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85105C", Offset = "0x85105C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85105C", Offset = "0x85105C")]
	public string name
	{
		[Token(Token = "0x60032AE")]
		[Address(RVA = "0xCB1508", Offset = "0xCB1508", VA = "0xCB1508")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8510D4", Offset = "0x8510D4")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032AF")]
		[Address(RVA = "0xCBEFDC", Offset = "0xCBEFDC", VA = "0xCBEFDC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8510E4", Offset = "0x8510E4")]
		set
		{
		}
	}

	[Token(Token = "0x17000575")]
	[Attribute(Name = "XmlElementAttribute", RVA = "0x851124", Offset = "0x851124")]
	[field: Token(Token = "0x4002B2A")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851098", Offset = "0x851098")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851098", Offset = "0x851098")]
	public List<PatternListPattern> Pattern
	{
		[Token(Token = "0x60032B0")]
		[Address(RVA = "0xCB14F8", Offset = "0xCB14F8", VA = "0xCB14F8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8510F4", Offset = "0x8510F4")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032B1")]
		[Address(RVA = "0xCBEFE4", Offset = "0xCBEFE4", VA = "0xCBEFE4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851104", Offset = "0x851104")]
		set
		{
		}
	}

	[Token(Token = "0x60032AD")]
	[Address(RVA = "0xCBEFD4", Offset = "0xCBEFD4", VA = "0xCBEFD4")]
	public PatternList()
	{
	}
}
