using System;
using System.Collections.Generic;
using System.IO;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000869")]
[AttributeAttribute(Name = "XmlTypeAttribute", RVA = "0x8502BC", Offset = "0x8502BC")]
[AttributeAttribute(Name = "XmlRootAttribute", RVA = "0x8502BC", Offset = "0x8502BC")]
public class CellPopulation : ICompactSerializable, IEquatable<CellPopulation>
{
	[Token(Token = "0x1700055A")]
	[field: Token(Token = "0x4002AE7")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85034C", Offset = "0x85034C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85034C", Offset = "0x85034C")]
	public string name
	{
		[Token(Token = "0x6003241")]
		[Address(RVA = "0xCBB968", Offset = "0xCBB968", VA = "0xCBB968")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8503C4", Offset = "0x8503C4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003242")]
		[Address(RVA = "0xCBB978", Offset = "0xCBB978", VA = "0xCBB978")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8503D4", Offset = "0x8503D4")]
		set
		{
		}
	}

	[Token(Token = "0x1700055B")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x850404", Offset = "0x850404")]
	[field: Token(Token = "0x4002AE8")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850388", Offset = "0x850388")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850388", Offset = "0x850388")]
	public List<CellPopulationPopulationEntry> PopulationEntry
	{
		[Token(Token = "0x6003243")]
		[Address(RVA = "0xCBB970", Offset = "0xCBB970", VA = "0xCBB970")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8503E4", Offset = "0x8503E4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003244")]
		[Address(RVA = "0xCBBBBC", Offset = "0xCBBBBC", VA = "0xCBBBBC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8503F4", Offset = "0x8503F4")]
		set
		{
		}
	}

	[Token(Token = "0x600323F")]
	[Address(RVA = "0xCBB738", Offset = "0xCBB738", VA = "0xCBB738")]
	public CellPopulation()
	{
	}

	[Token(Token = "0x6003240")]
	[Address(RVA = "0xCBB740", Offset = "0xCBB740", VA = "0xCBB740")]
	public CellPopulation(CellPopulation populationToCopy)
	{
	}

	[Token(Token = "0x6003245")]
	[Address(RVA = "0xCBBBC4", Offset = "0xCBBBC4", VA = "0xCBBBC4", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x6003246")]
	[Address(RVA = "0xCBBC64", Offset = "0xCBBC64", VA = "0xCBBC64", Slot = "6")]
	public bool Equals(CellPopulation other)
	{
		return default;
	}

	[Token(Token = "0x6003247")]
	[Address(RVA = "0xCBBD54", Offset = "0xCBBD54", VA = "0xCBBD54", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}

	[Token(Token = "0x6003248")]
	[Address(RVA = "0xCBBDAC", Offset = "0xCBBDAC", VA = "0xCBBDAC", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x6003249")]
	[Address(RVA = "0xCBBE48", Offset = "0xCBBE48", VA = "0xCBBE48", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}
}
