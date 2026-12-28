using System.Collections.Generic;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000896")]
[Attribute(Name = "XmlTypeAttribute", RVA = "0x853C10", Offset = "0x853C10")]
[Attribute(Name = "XmlRootAttribute", RVA = "0x853C10", Offset = "0x853C10")]
public class SlotPrizeScale
{
	[Token(Token = "0x170005DF")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x853D58", Offset = "0x853D58")]
	[field: Token(Token = "0x4002BB6")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x853CA0", Offset = "0x853CA0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x853CA0", Offset = "0x853CA0")]
	public string name
	{
		[Token(Token = "0x60033E4")]
		[Address(RVA = "0xCB0F58", Offset = "0xCB0F58", VA = "0xCB0F58")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x853D18", Offset = "0x853D18")]
		get
		{
			return null;
		}
		[Token(Token = "0x60033E5")]
		[Address(RVA = "0xCC938C", Offset = "0xCC938C", VA = "0xCC938C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x853D28", Offset = "0x853D28")]
		set
		{
		}
	}

	[Token(Token = "0x170005E0")]
	[Attribute(Name = "XmlElementAttribute", RVA = "0x853D68", Offset = "0x853D68")]
	[field: Token(Token = "0x4002BB7")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x853CDC", Offset = "0x853CDC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x853CDC", Offset = "0x853CDC")]
	public List<SlotPrize> Prize
	{
		[Token(Token = "0x60033E6")]
		[Address(RVA = "0xCB0F40", Offset = "0xCB0F40", VA = "0xCB0F40")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x853D38", Offset = "0x853D38")]
		get
		{
			return null;
		}
		[Token(Token = "0x60033E7")]
		[Address(RVA = "0xCC9394", Offset = "0xCC9394", VA = "0xCC9394")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x853D48", Offset = "0x853D48")]
		set
		{
		}
	}

	[Token(Token = "0x60033E3")]
	[Address(RVA = "0xCC9384", Offset = "0xCC9384", VA = "0xCC9384")]
	public SlotPrizeScale()
	{
	}
}
