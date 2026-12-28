using System.Collections.Generic;
using System.IO;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x200088C")]
public class PopulationEntry : ICompactSerializable
{
	[Token(Token = "0x170005AF")]
	[field: Token(Token = "0x4002B86")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8526F4", Offset = "0x8526F4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8526F4", Offset = "0x8526F4")]
	public string name
	{
		[Token(Token = "0x6003374")]
		[Address(RVA = "0xCB6BE4", Offset = "0xCB6BE4", VA = "0xCB6BE4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85276C", Offset = "0x85276C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003375")]
		[Address(RVA = "0xCB37F0", Offset = "0xCB37F0", VA = "0xCB37F0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85277C", Offset = "0x85277C")]
		set
		{
		}
	}

	[Token(Token = "0x170005B0")]
	[field: Token(Token = "0x4002B87")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x852730", Offset = "0x852730")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x852730", Offset = "0x852730")]
	public List<OutcomeCell> OutcomeCellList
	{
		[Token(Token = "0x6003376")]
		[Address(RVA = "0xCB37F8", Offset = "0xCB37F8", VA = "0xCB37F8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85278C", Offset = "0x85278C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003377")]
		[Address(RVA = "0xCC835C", Offset = "0xCC835C", VA = "0xCC835C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85279C", Offset = "0x85279C")]
		set
		{
		}
	}

	[Token(Token = "0x6003373")]
	[Address(RVA = "0xCB3774", Offset = "0xCB3774", VA = "0xCB3774")]
	public PopulationEntry()
	{
	}

	[Token(Token = "0x6003378")]
	[Address(RVA = "0xCC8364", Offset = "0xCC8364", VA = "0xCC8364", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6003379")]
	[Address(RVA = "0xCC8600", Offset = "0xCC8600", VA = "0xCC8600", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x600337A")]
	[Address(RVA = "0xCC869C", Offset = "0xCC869C", VA = "0xCC869C", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}
}
