using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x200086C")]
[AttributeAttribute(Name = "XmlTypeAttribute", RVA = "0x8507DC", Offset = "0x8507DC")]
[AttributeAttribute(Name = "XmlRootAttribute", RVA = "0x8507DC", Offset = "0x8507DC")]
public class Cluster : ICompactSerializable
{
	[Token(Token = "0x4002AF4")]
	public const string ClusterPattern = "\\[([^\\[^\\]]*)\\]";

	[Token(Token = "0x4002AF5")]
	private const string ClusterFormat = "[{0}]";

	[Token(Token = "0x4002AF6")]
	private const string CellSeparator = " ";

	[Token(Token = "0x4002AF7")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8508E4", Offset = "0x8508E4")]
	private static Func<Cell, string> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002AF8")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8508F4", Offset = "0x8508F4")]
	private static Func<Match, Cell> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x17000563")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x850964", Offset = "0x850964")]
	[field: Token(Token = "0x4002AF2")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85086C", Offset = "0x85086C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85086C", Offset = "0x85086C")]
	public List<Cell> Cells
	{
		[Token(Token = "0x600326D")]
		[Address(RVA = "0xCB277C", Offset = "0xCB277C", VA = "0xCB277C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850904", Offset = "0x850904")]
		get
		{
			return null;
		}
		[Token(Token = "0x600326E")]
		[Address(RVA = "0xCBE008", Offset = "0xCBE008", VA = "0xCBE008")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850914", Offset = "0x850914")]
		set
		{
		}
	}

	[Token(Token = "0x17000564")]
	[AttributeAttribute(Name = "XmlAttributeAttribute", RVA = "0x85099C", Offset = "0x85099C")]
	[field: Token(Token = "0x4002AF3")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8508A8", Offset = "0x8508A8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8508A8", Offset = "0x8508A8")]
	public string name
	{
		[Token(Token = "0x600326F")]
		[Address(RVA = "0xCB37E8", Offset = "0xCB37E8", VA = "0xCB37E8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850924", Offset = "0x850924")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003270")]
		[Address(RVA = "0xCBE40C", Offset = "0xCBE40C", VA = "0xCBE40C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850934", Offset = "0x850934")]
		set
		{
		}
	}

	[Token(Token = "0x600326A")]
	[Address(RVA = "0xCB57DC", Offset = "0xCB57DC", VA = "0xCB57DC")]
	public Cluster()
	{
	}

	[Token(Token = "0x600326B")]
	[Address(RVA = "0xCBE010", Offset = "0xCBE010", VA = "0xCBE010")]
	public Cluster(string formattedCluster)
	{
	}

	[Token(Token = "0x600326C")]
	[Address(RVA = "0xCBE0A0", Offset = "0xCBE0A0", VA = "0xCBE0A0")]
	internal Cluster(Match clusterMatch)
	{
	}

	[Token(Token = "0x6003271")]
	[Address(RVA = "0xCBE414", Offset = "0xCBE414", VA = "0xCBE414", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6003272")]
	[Address(RVA = "0xCBE5FC", Offset = "0xCBE5FC", VA = "0xCBE5FC", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x6003273")]
	[Address(RVA = "0xCBE698", Offset = "0xCBE698", VA = "0xCBE698", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}

	[Token(Token = "0x6003274")]
	[Address(RVA = "0xCBE240", Offset = "0xCBE240", VA = "0xCBE240")]
	private IEnumerable<Cell> GetCells(string formattedCells, Regex cellRegex)
	{
		return null;
	}

	[Token(Token = "0x6003275")]
	[Address(RVA = "0xCBE734", Offset = "0xCBE734", VA = "0xCBE734")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850944", Offset = "0x850944")]
	private static string _003CToString_003Em__0(Cell cell)
	{
		return null;
	}

	[Token(Token = "0x6003276")]
	[Address(RVA = "0xCBE764", Offset = "0xCBE764", VA = "0xCBE764")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850954", Offset = "0x850954")]
	private static Cell _003CGetCells_003Em__1(Match cellMatch)
	{
		return null;
	}
}
