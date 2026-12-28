using System.Collections.Generic;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x200089D")]
public class Way
{
	[Token(Token = "0x170005F1")]
	[field: Token(Token = "0x4002BC9")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8545EC", Offset = "0x8545EC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8545EC", Offset = "0x8545EC")]
	public List<OutcomeCell> Cells
	{
		[Token(Token = "0x6003418")]
		[Address(RVA = "0xCB58D0", Offset = "0xCB58D0", VA = "0xCB58D0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854664", Offset = "0x854664")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003419")]
		[Address(RVA = "0xCCA40C", Offset = "0xCCA40C", VA = "0xCCA40C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854674", Offset = "0x854674")]
		private set
		{
		}
	}

	[Token(Token = "0x170005F2")]
	[field: Token(Token = "0x4002BCA")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854628", Offset = "0x854628")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x854628", Offset = "0x854628")]
	public Dictionary<string, int> SymbolCounts
	{
		[Token(Token = "0x600341A")]
		[Address(RVA = "0xCB5940", Offset = "0xCB5940", VA = "0xCB5940")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854684", Offset = "0x854684")]
		get
		{
			return null;
		}
		[Token(Token = "0x600341B")]
		[Address(RVA = "0xCCA414", Offset = "0xCCA414", VA = "0xCCA414")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854694", Offset = "0x854694")]
		private set
		{
		}
	}

	[Token(Token = "0x6003416")]
	[Address(RVA = "0xCB4C64", Offset = "0xCB4C64", VA = "0xCB4C64")]
	public Way()
	{
	}

	[Token(Token = "0x6003417")]
	[Address(RVA = "0xCB5D0C", Offset = "0xCB5D0C", VA = "0xCB5D0C")]
	public Way(Way baseWay, OutcomeCell cell)
	{
	}

	[Token(Token = "0x600341C")]
	[Address(RVA = "0xCCA41C", Offset = "0xCCA41C", VA = "0xCCA41C", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
