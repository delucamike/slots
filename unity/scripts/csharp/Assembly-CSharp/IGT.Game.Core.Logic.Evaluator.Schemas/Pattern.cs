using System.Collections.Generic;
using System.IO;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000878")]
[Attribute(Name = "XmlTypeAttribute", RVA = "0x850D44", Offset = "0x850D44")]
public class Pattern : ICompactSerializable
{
	[Token(Token = "0x1700056F")]
	[field: Token(Token = "0x4002B24")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850D88", Offset = "0x850D88")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850D88", Offset = "0x850D88")]
	public Cluster Cluster
	{
		[Token(Token = "0x60032A0")]
		[Address(RVA = "0xCB2774", Offset = "0xCB2774", VA = "0xCB2774")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850EB4", Offset = "0x850EB4")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032A1")]
		[Address(RVA = "0xCB5850", Offset = "0xCB5850", VA = "0xCB5850")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850EC4", Offset = "0x850EC4")]
		set
		{
		}
	}

	[Token(Token = "0x17000570")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x850F54", Offset = "0x850F54")]
	[field: Token(Token = "0x4002B25")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850DC4", Offset = "0x850DC4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850DC4", Offset = "0x850DC4")]
	public uint count
	{
		[Token(Token = "0x60032A2")]
		[Address(RVA = "0xCB0F78", Offset = "0xCB0F78", VA = "0xCB0F78")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850ED4", Offset = "0x850ED4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60032A3")]
		[Address(RVA = "0xCB5858", Offset = "0xCB5858", VA = "0xCB5858")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850EE4", Offset = "0x850EE4")]
		set
		{
		}
	}

	[Token(Token = "0x17000571")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x850F64", Offset = "0x850F64")]
	[field: Token(Token = "0x4002B26")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850E00", Offset = "0x850E00")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850E00", Offset = "0x850E00")]
	public string name
	{
		[Token(Token = "0x60032A4")]
		[Address(RVA = "0xCB2828", Offset = "0xCB2828", VA = "0xCB2828")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850EF4", Offset = "0x850EF4")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032A5")]
		[Address(RVA = "0xCB5868", Offset = "0xCB5868", VA = "0xCB5868")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850F04", Offset = "0x850F04")]
		set
		{
		}
	}

	[Token(Token = "0x17000572")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x850F74", Offset = "0x850F74")]
	[field: Token(Token = "0x4002B27")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850E3C", Offset = "0x850E3C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850E3C", Offset = "0x850E3C")]
	public string patternListName
	{
		[Token(Token = "0x60032A6")]
		[Address(RVA = "0xCBEB74", Offset = "0xCBEB74", VA = "0xCBEB74")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850F14", Offset = "0x850F14")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032A7")]
		[Address(RVA = "0xCB5878", Offset = "0xCB5878", VA = "0xCB5878")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850F24", Offset = "0x850F24")]
		set
		{
		}
	}

	[Token(Token = "0x17000573")]
	[Attribute(Name = "XmlArrayItemAttribute", RVA = "0x850F84", Offset = "0x850F84")]
	[field: Token(Token = "0x4002B28")]
	[field: FieldOffset(Offset = "0x30")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850E78", Offset = "0x850E78")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850E78", Offset = "0x850E78")]
	public List<string> SymbolList
	{
		[Token(Token = "0x60032A8")]
		[Address(RVA = "0xCB5898", Offset = "0xCB5898", VA = "0xCB5898")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850F34", Offset = "0x850F34")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032A9")]
		[Address(RVA = "0xCBEB6C", Offset = "0xCBEB6C", VA = "0xCBEB6C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850F44", Offset = "0x850F44")]
		set
		{
		}
	}

	[Token(Token = "0x600329F")]
	[Address(RVA = "0xCB5768", Offset = "0xCB5768", VA = "0xCB5768")]
	public Pattern()
	{
	}

	[Token(Token = "0x60032AA")]
	[Address(RVA = "0xCBEB7C", Offset = "0xCBEB7C", VA = "0xCBEB7C", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x60032AB")]
	[Address(RVA = "0xCBEE24", Offset = "0xCBEE24", VA = "0xCBEE24", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x60032AC")]
	[Address(RVA = "0xCBEEFC", Offset = "0xCBEEFC", VA = "0xCBEEFC", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}
}
