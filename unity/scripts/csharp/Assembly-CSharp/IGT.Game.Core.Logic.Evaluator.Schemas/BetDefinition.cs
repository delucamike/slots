using System;
using System.IO;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000866")]
public class BetDefinition : IEquatable<BetDefinition>, ICompactSerializable
{
	[Token(Token = "0x17000550")]
	[field: Token(Token = "0x4002AD7")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FEB0", Offset = "0x84FEB0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84FEB0", Offset = "0x84FEB0")]
	public string betableTypeReference
	{
		[Token(Token = "0x6003215")]
		[Address(RVA = "0xCB24BC", Offset = "0xCB24BC", VA = "0xCB24BC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FFA0", Offset = "0x84FFA0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003216")]
		[Address(RVA = "0xCBA648", Offset = "0xCBA648", VA = "0xCBA648")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FFB0", Offset = "0x84FFB0")]
		set
		{
		}
	}

	[Token(Token = "0x17000551")]
	[field: Token(Token = "0x4002AD8")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FEEC", Offset = "0x84FEEC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84FEEC", Offset = "0x84FEEC")]
	public ulong betAmount
	{
		[Token(Token = "0x6003217")]
		[Address(RVA = "0xCB1520", Offset = "0xCB1520", VA = "0xCB1520")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FFC0", Offset = "0x84FFC0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003218")]
		[Address(RVA = "0xCBA650", Offset = "0xCBA650", VA = "0xCBA650")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FFD0", Offset = "0x84FFD0")]
		set
		{
		}
	}

	[Token(Token = "0x17000552")]
	[field: Token(Token = "0x4002AD9")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FF28", Offset = "0x84FF28")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84FF28", Offset = "0x84FF28")]
	public bool isMaxBet
	{
		[Token(Token = "0x6003219")]
		[Address(RVA = "0xCB243C", Offset = "0xCB243C", VA = "0xCB243C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FFE0", Offset = "0x84FFE0")]
		get
		{
			return default;
		}
		[Token(Token = "0x600321A")]
		[Address(RVA = "0xCBA658", Offset = "0xCBA658", VA = "0xCBA658")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FFF0", Offset = "0x84FFF0")]
		set
		{
		}
	}

	[Token(Token = "0x17000553")]
	[field: Token(Token = "0x4002ADA")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84FF64", Offset = "0x84FF64")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84FF64", Offset = "0x84FF64")]
	public string name
	{
		[Token(Token = "0x600321B")]
		[Address(RVA = "0xCBA664", Offset = "0xCBA664", VA = "0xCBA664")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850000", Offset = "0x850000")]
		get
		{
			return null;
		}
		[Token(Token = "0x600321C")]
		[Address(RVA = "0xCBA66C", Offset = "0xCBA66C", VA = "0xCBA66C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850010", Offset = "0x850010")]
		set
		{
		}
	}

	[Token(Token = "0x6003214")]
	[Address(RVA = "0xCBA640", Offset = "0xCBA640", VA = "0xCBA640")]
	public BetDefinition()
	{
	}

	[Token(Token = "0x600321D")]
	[Address(RVA = "0xCBA674", Offset = "0xCBA674", VA = "0xCBA674", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x600321E")]
	[Address(RVA = "0xCBA830", Offset = "0xCBA830", VA = "0xCBA830", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}

	[Token(Token = "0x600321F")]
	[Address(RVA = "0xCBA704", Offset = "0xCBA704", VA = "0xCBA704", Slot = "4")]
	public bool Equals(BetDefinition other)
	{
		return default;
	}

	[Token(Token = "0x6003220")]
	[Address(RVA = "0xCBA85C", Offset = "0xCBA85C", VA = "0xCBA85C", Slot = "5")]
	private void IGT_002EGame_002ECore_002ECompactSerialization_002EICompactSerializable_002ESerialize(Stream stream)
	{
	}

	[Token(Token = "0x6003221")]
	[Address(RVA = "0xCBA918", Offset = "0xCBA918", VA = "0xCBA918", Slot = "6")]
	private void IGT_002EGame_002ECore_002ECompactSerialization_002EICompactSerializable_002EDeserialize(Stream stream)
	{
	}
}
