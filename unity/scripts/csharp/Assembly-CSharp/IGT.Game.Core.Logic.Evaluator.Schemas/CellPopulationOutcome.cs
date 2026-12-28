using System;
using System.Collections.Generic;
using System.IO;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x200086A")]
public class CellPopulationOutcome : ICompactSerializable
{
	[NonSerialized]
	[Token(Token = "0x4002AEB")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<Cell, OutcomeCell> cellMap;

	[Token(Token = "0x4002AEC")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8504B4", Offset = "0x8504B4")]
	private static Func<PopulationEntry, IEnumerable<OutcomeCell>> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x1700055C")]
	[field: Token(Token = "0x4002AE9")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85043C", Offset = "0x85043C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85043C", Offset = "0x85043C")]
	public string name
	{
		[Token(Token = "0x600324B")]
		[Address(RVA = "0xCB4134", Offset = "0xCB4134", VA = "0xCB4134")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8504C4", Offset = "0x8504C4")]
		get
		{
			return null;
		}
		[Token(Token = "0x600324C")]
		[Address(RVA = "0xCB3764", Offset = "0xCB3764", VA = "0xCB3764")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8504D4", Offset = "0x8504D4")]
		set
		{
		}
	}

	[Token(Token = "0x1700055D")]
	[field: Token(Token = "0x4002AEA")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850478", Offset = "0x850478")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850478", Offset = "0x850478")]
	public List<PopulationEntry> PopulationEntryList
	{
		[Token(Token = "0x600324D")]
		[Address(RVA = "0xCB3A70", Offset = "0xCB3A70", VA = "0xCB3A70")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8504E4", Offset = "0x8504E4")]
		get
		{
			return null;
		}
		[Token(Token = "0x600324E")]
		[Address(RVA = "0xCBBEE4", Offset = "0xCBBEE4", VA = "0xCBBEE4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8504F4", Offset = "0x8504F4")]
		set
		{
		}
	}

	[Token(Token = "0x600324A")]
	[Address(RVA = "0xCB36F0", Offset = "0xCB36F0", VA = "0xCB36F0")]
	public CellPopulationOutcome()
	{
	}

	[Token(Token = "0x600324F")]
	[Address(RVA = "0xCBBEEC", Offset = "0xCBBEEC", VA = "0xCBBEEC")]
	private void BuildCellMap()
	{
	}

	[Token(Token = "0x6003250")]
	[Address(RVA = "0xCB3800", Offset = "0xCB3800", VA = "0xCB3800")]
	public OutcomeCell GetOutcomeCellByCell(Cell cell)
	{
		return null;
	}

	[Token(Token = "0x6003251")]
	[Address(RVA = "0xCBC270", Offset = "0xCBC270", VA = "0xCBC270")]
	public void CloneCellLayer(uint sourceLayer, uint destinationLayer)
	{
	}

	[Token(Token = "0x6003252")]
	[Address(RVA = "0xCBC8D0", Offset = "0xCBC8D0", VA = "0xCBC8D0")]
	public List<uint> GetStops(int row)
	{
		return null;
	}

	[Token(Token = "0x6003253")]
	[Address(RVA = "0xCBC8D8", Offset = "0xCBC8D8", VA = "0xCBC8D8")]
	public List<uint> GetStops(int row, int layer)
	{
		return null;
	}

	[Token(Token = "0x6003254")]
	[Address(RVA = "0xCBCE30", Offset = "0xCBCE30", VA = "0xCBCE30")]
	public List<uint> GetStopsForWindow(CellPopulation window)
	{
		return null;
	}

	[Token(Token = "0x6003255")]
	[Address(RVA = "0xCBD2C0", Offset = "0xCBD2C0", VA = "0xCBD2C0", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x6003256")]
	[Address(RVA = "0xCBD35C", Offset = "0xCBD35C", VA = "0xCBD35C", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}

	[Token(Token = "0x6003257")]
	[Address(RVA = "0xCBD3F8", Offset = "0xCBD3F8", VA = "0xCBD3F8", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6003258")]
	[Address(RVA = "0xCBD9DC", Offset = "0xCBD9DC", VA = "0xCBD9DC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850504", Offset = "0x850504")]
	private static IEnumerable<OutcomeCell> _003CBuildCellMap_003Em__0(PopulationEntry popuationEntry)
	{
		return null;
	}
}
