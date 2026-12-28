using System;
using System.IO;
using System.Text.RegularExpressions;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000868")]
[AttributeAttribute(Name = "XmlTypeAttribute", RVA = "0x850134", Offset = "0x850134")]
public class Cell : ICompactSerializable, IEquatable<Cell>
{
	[Token(Token = "0x4002ADE")]
	private const string CellFormat = "(L{0}R{1}C{2})";

	[Token(Token = "0x4002ADF")]
	public const string CellPattern = "\\(L?(?<layer>\\d*)R(?<row>\\d+)C(?<column>\\d+)\\)";

	[Token(Token = "0x4002AE0")]
	private const int DefaultLayerValue = 0;

	[Token(Token = "0x4002AE1")]
	private const string RowGroup = "row";

	[Token(Token = "0x4002AE2")]
	private const string ColumnGroup = "column";

	[Token(Token = "0x4002AE3")]
	private const string LayerGroup = "layer";

	[Token(Token = "0x17000557")]
	[AttributeAttribute(Name = "XmlAttributeAttribute", RVA = "0x85028C", Offset = "0x85028C")]
	[field: Token(Token = "0x4002AE4")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850178", Offset = "0x850178")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850178", Offset = "0x850178")]
	public uint column
	{
		[Token(Token = "0x6003233")]
		[Address(RVA = "0xCBB2AC", Offset = "0xCBB2AC", VA = "0xCBB2AC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85022C", Offset = "0x85022C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003234")]
		[Address(RVA = "0xCBB08C", Offset = "0xCBB08C", VA = "0xCBB08C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85023C", Offset = "0x85023C")]
		set
		{
		}
	}

	[Token(Token = "0x17000558")]
	[AttributeAttribute(Name = "XmlAttributeAttribute", RVA = "0x85029C", Offset = "0x85029C")]
	[field: Token(Token = "0x4002AE5")]
	[field: FieldOffset(Offset = "0x14")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8501B4", Offset = "0x8501B4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8501B4", Offset = "0x8501B4")]
	public uint layer
	{
		[Token(Token = "0x6003235")]
		[Address(RVA = "0xCBB2B4", Offset = "0xCBB2B4", VA = "0xCBB2B4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85024C", Offset = "0x85024C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003236")]
		[Address(RVA = "0xCBB094", Offset = "0xCBB094", VA = "0xCBB094")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85025C", Offset = "0x85025C")]
		set
		{
		}
	}

	[Token(Token = "0x17000559")]
	[AttributeAttribute(Name = "XmlAttributeAttribute", RVA = "0x8502AC", Offset = "0x8502AC")]
	[field: Token(Token = "0x4002AE6")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8501F0", Offset = "0x8501F0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8501F0", Offset = "0x8501F0")]
	public uint row
	{
		[Token(Token = "0x6003237")]
		[Address(RVA = "0xCBB2A4", Offset = "0xCBB2A4", VA = "0xCBB2A4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85026C", Offset = "0x85026C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003238")]
		[Address(RVA = "0xCBB084", Offset = "0xCBB084", VA = "0xCBB084")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85027C", Offset = "0x85027C")]
		set
		{
		}
	}

	[Token(Token = "0x600322E")]
	[Address(RVA = "0xCBAD58", Offset = "0xCBAD58", VA = "0xCBAD58")]
	public Cell()
	{
	}

	[Token(Token = "0x600322F")]
	[Address(RVA = "0xCBAD60", Offset = "0xCBAD60", VA = "0xCBAD60")]
	internal Cell(Match cellMatch)
	{
	}

	[Token(Token = "0x6003230")]
	[Address(RVA = "0xCBB09C", Offset = "0xCBB09C", VA = "0xCBB09C")]
	public Cell(string formattedCell)
	{
	}

	[Token(Token = "0x6003231")]
	[Address(RVA = "0xCBB1B0", Offset = "0xCBB1B0", VA = "0xCBB1B0")]
	public Cell(uint layer, uint row, uint column)
	{
	}

	[Token(Token = "0x6003232")]
	[Address(RVA = "0xCBB1F0", Offset = "0xCBB1F0", VA = "0xCBB1F0")]
	public Cell(Cell copy)
	{
	}

	[Token(Token = "0x6003239")]
	[Address(RVA = "0xCBB2BC", Offset = "0xCBB2BC", VA = "0xCBB2BC", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x600323A")]
	[Address(RVA = "0xCBB34C", Offset = "0xCBB34C", VA = "0xCBB34C", Slot = "6")]
	public bool Equals(Cell other)
	{
		return default;
	}

	[Token(Token = "0x600323B")]
	[Address(RVA = "0xCBB3CC", Offset = "0xCBB3CC", VA = "0xCBB3CC", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}

	[Token(Token = "0x600323C")]
	[Address(RVA = "0xCBB3E4", Offset = "0xCBB3E4", VA = "0xCBB3E4", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x600323D")]
	[Address(RVA = "0xCBB5E8", Offset = "0xCBB5E8", VA = "0xCBB5E8", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x600323E")]
	[Address(RVA = "0xCBB690", Offset = "0xCBB690", VA = "0xCBB690", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}
}
