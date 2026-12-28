using System;
using System.Collections.Generic;
using System.IO;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000867")]
public class BetDefinitionList : IEquatable<BetDefinitionList>, ICompactSerializable
{
	[Token(Token = "0x17000554")]
	[field: Token(Token = "0x4002ADB")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850020", Offset = "0x850020")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850020", Offset = "0x850020")]
	public List<BetDefinition> BetDefinition
	{
		[Token(Token = "0x6003223")]
		[Address(RVA = "0xCB1500", Offset = "0xCB1500", VA = "0xCB1500")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8500D4", Offset = "0x8500D4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003224")]
		[Address(RVA = "0xCBAA4C", Offset = "0xCBAA4C", VA = "0xCBAA4C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8500E4", Offset = "0x8500E4")]
		set
		{
		}
	}

	[Token(Token = "0x17000555")]
	[field: Token(Token = "0x4002ADC")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85005C", Offset = "0x85005C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85005C", Offset = "0x85005C")]
	public bool isMax
	{
		[Token(Token = "0x6003225")]
		[Address(RVA = "0xCB2184", Offset = "0xCB2184", VA = "0xCB2184")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8500F4", Offset = "0x8500F4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003226")]
		[Address(RVA = "0xCBAA54", Offset = "0xCBAA54", VA = "0xCBAA54")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850104", Offset = "0x850104")]
		set
		{
		}
	}

	[Token(Token = "0x17000556")]
	[field: Token(Token = "0x4002ADD")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850098", Offset = "0x850098")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850098", Offset = "0x850098")]
	public ulong totalBet
	{
		[Token(Token = "0x6003227")]
		[Address(RVA = "0xCB1C70", Offset = "0xCB1C70", VA = "0xCB1C70")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850114", Offset = "0x850114")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003228")]
		[Address(RVA = "0xCBAA60", Offset = "0xCBAA60", VA = "0xCBAA60")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850124", Offset = "0x850124")]
		set
		{
		}
	}

	[Token(Token = "0x6003222")]
	[Address(RVA = "0xCBA9D8", Offset = "0xCBA9D8", VA = "0xCBA9D8")]
	public BetDefinitionList()
	{
	}

	[Token(Token = "0x6003229")]
	[Address(RVA = "0xCBAA68", Offset = "0xCBAA68", VA = "0xCBAA68", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x600322A")]
	[Address(RVA = "0xCBABC8", Offset = "0xCBABC8", VA = "0xCBABC8", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}

	[Token(Token = "0x600322B")]
	[Address(RVA = "0xCBAAF8", Offset = "0xCBAAF8", VA = "0xCBAAF8", Slot = "4")]
	public bool Equals(BetDefinitionList other)
	{
		return default;
	}

	[Token(Token = "0x600322C")]
	[Address(RVA = "0xCBABF4", Offset = "0xCBABF4", VA = "0xCBABF4", Slot = "5")]
	private void IGT_002EGame_002ECore_002ECompactSerialization_002EICompactSerializable_002ESerialize(Stream stream)
	{
	}

	[Token(Token = "0x600322D")]
	[Address(RVA = "0xCBACA4", Offset = "0xCBACA4", VA = "0xCBACA4", Slot = "6")]
	private void IGT_002EGame_002ECore_002ECompactSerialization_002EICompactSerializable_002EDeserialize(Stream stream)
	{
	}
}
