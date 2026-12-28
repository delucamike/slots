using System.IO;
using System.Xml.Serialization;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x200089A")]
[Attribute(Name = "XmlTypeAttribute", RVA = "0x8541B0", Offset = "0x8541B0")]
[Attribute(Name = "XmlRootAttribute", RVA = "0x8541B0", Offset = "0x8541B0")]
public class Trigger : ICompactSerializable
{
	[Token(Token = "0x170005E8")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x8544C4", Offset = "0x8544C4")]
	[field: Token(Token = "0x4002BBF")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854240", Offset = "0x854240")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x854240", Offset = "0x854240")]
	public uint executionPriority
	{
		[Token(Token = "0x60033FD")]
		[Address(RVA = "0xCC9B24", Offset = "0xCC9B24", VA = "0xCC9B24")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8543E4", Offset = "0x8543E4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60033FE")]
		[Address(RVA = "0xCC9B2C", Offset = "0xCC9B2C", VA = "0xCC9B2C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8543F4", Offset = "0x8543F4")]
		set
		{
		}
	}

	[Token(Token = "0x170005E9")]
	[field: Token(Token = "0x4002BC0")]
	[field: FieldOffset(Offset = "0x14")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85427C", Offset = "0x85427C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85427C", Offset = "0x85427C")]
	public uint MaxPlayCount
	{
		[Token(Token = "0x60033FF")]
		[Address(RVA = "0xCC9B34", Offset = "0xCC9B34", VA = "0xCC9B34")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854404", Offset = "0x854404")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003400")]
		[Address(RVA = "0xCC9B3C", Offset = "0xCC9B3C", VA = "0xCC9B3C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854414", Offset = "0x854414")]
		set
		{
		}
	}

	[Token(Token = "0x170005EA")]
	[field: Token(Token = "0x4002BC1")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8542B8", Offset = "0x8542B8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8542B8", Offset = "0x8542B8")]
	public uint MaxRetriggers
	{
		[Token(Token = "0x6003401")]
		[Address(RVA = "0xCC9B44", Offset = "0xCC9B44", VA = "0xCC9B44")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854424", Offset = "0x854424")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003402")]
		[Address(RVA = "0xCC9B4C", Offset = "0xCC9B4C", VA = "0xCC9B4C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854434", Offset = "0x854434")]
		set
		{
		}
	}

	[Token(Token = "0x170005EB")]
	[field: Token(Token = "0x4002BC2")]
	[field: FieldOffset(Offset = "0x1C")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8542F4", Offset = "0x8542F4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8542F4", Offset = "0x8542F4")]
	public uint Multiplier
	{
		[Token(Token = "0x6003403")]
		[Address(RVA = "0xCC9B54", Offset = "0xCC9B54", VA = "0xCC9B54")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854444", Offset = "0x854444")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003404")]
		[Address(RVA = "0xCC9B5C", Offset = "0xCC9B5C", VA = "0xCC9B5C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854454", Offset = "0x854454")]
		set
		{
		}
	}

	[Token(Token = "0x170005EC")]
	[XmlIgnore]
	[field: Token(Token = "0x4002BC3")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854330", Offset = "0x854330")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x854330", Offset = "0x854330")]
	public bool MultiplierSpecified
	{
		[Token(Token = "0x6003405")]
		[Address(RVA = "0xCC9B64", Offset = "0xCC9B64", VA = "0xCC9B64")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854464", Offset = "0x854464")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003406")]
		[Address(RVA = "0xCC9B6C", Offset = "0xCC9B6C", VA = "0xCC9B6C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854474", Offset = "0x854474")]
		set
		{
		}
	}

	[Token(Token = "0x170005ED")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x8544E4", Offset = "0x8544E4")]
	[field: Token(Token = "0x4002BC4")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85436C", Offset = "0x85436C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85436C", Offset = "0x85436C")]
	public string name
	{
		[Token(Token = "0x6003407")]
		[Address(RVA = "0xCC9B78", Offset = "0xCC9B78", VA = "0xCC9B78")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854484", Offset = "0x854484")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003408")]
		[Address(RVA = "0xCC9B80", Offset = "0xCC9B80", VA = "0xCC9B80")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854494", Offset = "0x854494")]
		set
		{
		}
	}

	[Token(Token = "0x170005EE")]
	[field: Token(Token = "0x4002BC5")]
	[field: FieldOffset(Offset = "0x30")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8543A8", Offset = "0x8543A8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8543A8", Offset = "0x8543A8")]
	public uint PlayCount
	{
		[Token(Token = "0x6003409")]
		[Address(RVA = "0xCC9B88", Offset = "0xCC9B88", VA = "0xCC9B88")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8544A4", Offset = "0x8544A4")]
		get
		{
			return default;
		}
		[Token(Token = "0x600340A")]
		[Address(RVA = "0xCC9B90", Offset = "0xCC9B90", VA = "0xCC9B90")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8544B4", Offset = "0x8544B4")]
		set
		{
		}
	}

	[Token(Token = "0x60033FB")]
	[Address(RVA = "0xCC9A18", Offset = "0xCC9A18", VA = "0xCC9A18")]
	public Trigger()
	{
	}

	[Token(Token = "0x60033FC")]
	[Address(RVA = "0xCC9A20", Offset = "0xCC9A20", VA = "0xCC9A20")]
	public Trigger(Trigger other)
	{
	}

	[Token(Token = "0x600340B")]
	[Address(RVA = "0xCC9A50", Offset = "0xCC9A50", VA = "0xCC9A50")]
	private void CopyMembers(Trigger other)
	{
	}

	[Token(Token = "0x600340C")]
	[Address(RVA = "0xCC9B98", Offset = "0xCC9B98", VA = "0xCC9B98", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x600340D")]
	[Address(RVA = "0xCC9E54", Offset = "0xCC9E54", VA = "0xCC9E54", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x600340E")]
	[Address(RVA = "0xCC9F4C", Offset = "0xCC9F4C", VA = "0xCC9F4C", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}
}
