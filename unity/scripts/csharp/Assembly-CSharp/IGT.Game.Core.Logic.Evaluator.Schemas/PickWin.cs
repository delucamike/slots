using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x200088B")]
[Attribute(Name = "XmlTypeAttribute", RVA = "0x852444", Offset = "0x852444")]
public class PickWin : ICompactSerializable
{
	[Token(Token = "0x170005AA")]
	[Attribute(Name = "XmlElementAttribute", RVA = "0x852654", Offset = "0x852654")]
	[field: Token(Token = "0x4002B81")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852488", Offset = "0x852488")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x852488", Offset = "0x852488")]
	public List<string> ProgressiveLevel
	{
		[Token(Token = "0x6003366")]
		[Address(RVA = "0xCC8148", Offset = "0xCC8148", VA = "0xCC8148")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8525B4", Offset = "0x8525B4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003367")]
		[Address(RVA = "0xCC8150", Offset = "0xCC8150", VA = "0xCC8150")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8525C4", Offset = "0x8525C4")]
		set
		{
		}
	}

	[Token(Token = "0x170005AB")]
	[Attribute(Name = "XmlElementAttribute", RVA = "0x85268C", Offset = "0x85268C")]
	[field: Token(Token = "0x4002B82")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8524C4", Offset = "0x8524C4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8524C4", Offset = "0x8524C4")]
	public List<Trigger> Trigger
	{
		[Token(Token = "0x6003368")]
		[Address(RVA = "0xCC8158", Offset = "0xCC8158", VA = "0xCC8158")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8525D4", Offset = "0x8525D4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003369")]
		[Address(RVA = "0xCC8160", Offset = "0xCC8160", VA = "0xCC8160")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8525E4", Offset = "0x8525E4")]
		set
		{
		}
	}

	[Token(Token = "0x170005AC")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x8526C4", Offset = "0x8526C4")]
	[field: Token(Token = "0x4002B83")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852500", Offset = "0x852500")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x852500", Offset = "0x852500")]
	public long value
	{
		[Token(Token = "0x600336A")]
		[Address(RVA = "0xCC8168", Offset = "0xCC8168", VA = "0xCC8168")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8525F4", Offset = "0x8525F4")]
		get
		{
			return default;
		}
		[Token(Token = "0x600336B")]
		[Address(RVA = "0xCC8170", Offset = "0xCC8170", VA = "0xCC8170")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852604", Offset = "0x852604")]
		set
		{
		}
	}

	[Token(Token = "0x170005AD")]
	[XmlIgnore]
	[field: Token(Token = "0x4002B84")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85253C", Offset = "0x85253C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85253C", Offset = "0x85253C")]
	public bool valueSpecified
	{
		[Token(Token = "0x600336C")]
		[Address(RVA = "0xCC8178", Offset = "0xCC8178", VA = "0xCC8178")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852614", Offset = "0x852614")]
		get
		{
			return default;
		}
		[Token(Token = "0x600336D")]
		[Address(RVA = "0xCC8180", Offset = "0xCC8180", VA = "0xCC8180")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852624", Offset = "0x852624")]
		set
		{
		}
	}

	[Token(Token = "0x170005AE")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x8526E4", Offset = "0x8526E4")]
	[field: Token(Token = "0x4002B85")]
	[field: FieldOffset(Offset = "0x2C")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852578", Offset = "0x852578")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x852578", Offset = "0x852578")]
	public uint winLevelIndex
	{
		[Token(Token = "0x600336E")]
		[Address(RVA = "0xCC818C", Offset = "0xCC818C", VA = "0xCC818C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852634", Offset = "0x852634")]
		get
		{
			return default;
		}
		[Token(Token = "0x600336F")]
		[Address(RVA = "0xCC8194", Offset = "0xCC8194", VA = "0xCC8194")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852644", Offset = "0x852644")]
		set
		{
		}
	}

	[Token(Token = "0x6003364")]
	[Address(RVA = "0xCC805C", Offset = "0xCC805C", VA = "0xCC805C")]
	public PickWin()
	{
	}

	[Token(Token = "0x6003365")]
	[Address(RVA = "0xCC7680", Offset = "0xCC7680", VA = "0xCC7680")]
	public PickWin(PickWin other)
	{
	}

	[Token(Token = "0x6003370")]
	[Address(RVA = "0xCC8064", Offset = "0xCC8064", VA = "0xCC8064")]
	private void CopyMembers(PickWin other)
	{
	}

	[Token(Token = "0x6003371")]
	[Address(RVA = "0xCC819C", Offset = "0xCC819C", VA = "0xCC819C", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x6003372")]
	[Address(RVA = "0xCC8280", Offset = "0xCC8280", VA = "0xCC8280", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}
}
