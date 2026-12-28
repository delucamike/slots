using System;
using System.Collections.Generic;
using System.IO;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x200086B")]
[AttributeAttribute(Name = "XmlTypeAttribute", RVA = "0x850544", Offset = "0x850544")]
public class CellPopulationPopulationEntry : ICompactSerializable, IEquatable<CellPopulationPopulationEntry>
{
	[Token(Token = "0x1700055E")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x850764", Offset = "0x850764")]
	[field: Token(Token = "0x4002AED")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850598", Offset = "0x850598")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850598", Offset = "0x850598")]
	public List<Cell> Cells
	{
		[Token(Token = "0x600325B")]
		[Address(RVA = "0xCBDB78", Offset = "0xCBDB78", VA = "0xCBDB78")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8506C4", Offset = "0x8506C4")]
		get
		{
			return null;
		}
		[Token(Token = "0x600325C")]
		[Address(RVA = "0xCBDBA8", Offset = "0xCBDBA8", VA = "0xCBDBA8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8506D4", Offset = "0x8506D4")]
		set
		{
		}
	}

	[Token(Token = "0x1700055F")]
	[AttributeAttribute(Name = "XmlAttributeAttribute", RVA = "0x85079C", Offset = "0x85079C")]
	[field: Token(Token = "0x4002AEE")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8505D4", Offset = "0x8505D4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8505D4", Offset = "0x8505D4")]
	public string name
	{
		[Token(Token = "0x600325D")]
		[Address(RVA = "0xCBD2B0", Offset = "0xCBD2B0", VA = "0xCBD2B0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8506E4", Offset = "0x8506E4")]
		get
		{
			return null;
		}
		[Token(Token = "0x600325E")]
		[Address(RVA = "0xCBDB80", Offset = "0xCBDB80", VA = "0xCBDB80")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8506F4", Offset = "0x8506F4")]
		set
		{
		}
	}

	[Token(Token = "0x17000560")]
	[AttributeAttribute(Name = "XmlAttributeAttribute", RVA = "0x8507AC", Offset = "0x8507AC")]
	[field: Token(Token = "0x4002AEF")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850610", Offset = "0x850610")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850610", Offset = "0x850610")]
	public uint startPosition
	{
		[Token(Token = "0x600325F")]
		[Address(RVA = "0xCBDB88", Offset = "0xCBDB88", VA = "0xCBDB88")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850704", Offset = "0x850704")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003260")]
		[Address(RVA = "0xCBDB90", Offset = "0xCBDB90", VA = "0xCBDB90")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850714", Offset = "0x850714")]
		set
		{
		}
	}

	[Token(Token = "0x17000561")]
	[AttributeAttribute(Name = "XmlAttributeAttribute", RVA = "0x8507BC", Offset = "0x8507BC")]
	[field: Token(Token = "0x4002AF0")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85064C", Offset = "0x85064C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85064C", Offset = "0x85064C")]
	public string stripName
	{
		[Token(Token = "0x6003261")]
		[Address(RVA = "0xCBDB70", Offset = "0xCBDB70", VA = "0xCBDB70")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850724", Offset = "0x850724")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003262")]
		[Address(RVA = "0xCBDB98", Offset = "0xCBDB98", VA = "0xCBDB98")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850734", Offset = "0x850734")]
		set
		{
		}
	}

	[Token(Token = "0x17000562")]
	[AttributeAttribute(Name = "XmlAttributeAttribute", RVA = "0x8507CC", Offset = "0x8507CC")]
	[field: Token(Token = "0x4002AF1")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850688", Offset = "0x850688")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850688", Offset = "0x850688")]
	public int stripOffsetIndex
	{
		[Token(Token = "0x6003263")]
		[Address(RVA = "0xCBD2B8", Offset = "0xCBD2B8", VA = "0xCBD2B8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850744", Offset = "0x850744")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003264")]
		[Address(RVA = "0xCBDBA0", Offset = "0xCBDBA0", VA = "0xCBDBA0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850754", Offset = "0x850754")]
		set
		{
		}
	}

	[Token(Token = "0x6003259")]
	[Address(RVA = "0xCBDB68", Offset = "0xCBDB68", VA = "0xCBDB68")]
	public CellPopulationPopulationEntry()
	{
	}

	[Token(Token = "0x600325A")]
	[Address(RVA = "0xCBB980", Offset = "0xCBB980", VA = "0xCBB980")]
	public CellPopulationPopulationEntry(CellPopulationPopulationEntry entryToCopy)
	{
	}

	[Token(Token = "0x6003265")]
	[Address(RVA = "0xCBDBB0", Offset = "0xCBDBB0", VA = "0xCBDBB0", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}

	[Token(Token = "0x6003266")]
	[Address(RVA = "0xCBDC54", Offset = "0xCBDC54", VA = "0xCBDC54", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x6003267")]
	[Address(RVA = "0xCBDCF4", Offset = "0xCBDCF4", VA = "0xCBDCF4", Slot = "6")]
	public bool Equals(CellPopulationPopulationEntry other)
	{
		return default;
	}

	[Token(Token = "0x6003268")]
	[Address(RVA = "0xCBDE58", Offset = "0xCBDE58", VA = "0xCBDE58", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x6003269")]
	[Address(RVA = "0xCBDF30", Offset = "0xCBDF30", VA = "0xCBDF30", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}
}
