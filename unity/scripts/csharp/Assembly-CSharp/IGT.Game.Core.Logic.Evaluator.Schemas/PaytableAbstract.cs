using System.Collections.Generic;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x200087C")]
public class PaytableAbstract
{
	[Token(Token = "0x1700057E")]
	[field: Token(Token = "0x4002B36")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8515AC", Offset = "0x8515AC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8515AC", Offset = "0x8515AC")]
	public string gameID
	{
		[Token(Token = "0x60032CF")]
		[Address(RVA = "0xCC0AB4", Offset = "0xCC0AB4", VA = "0xCC0AB4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851714", Offset = "0x851714")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032D0")]
		[Address(RVA = "0xCBF878", Offset = "0xCBF878", VA = "0xCBF878")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851724", Offset = "0x851724")]
		set
		{
		}
	}

	[Token(Token = "0x1700057F")]
	[field: Token(Token = "0x4002B37")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8515E8", Offset = "0x8515E8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8515E8", Offset = "0x8515E8")]
	public decimal MaxPaybackPercentage
	{
		[Token(Token = "0x60032D1")]
		[Address(RVA = "0xCC0ABC", Offset = "0xCC0ABC", VA = "0xCC0ABC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851734", Offset = "0x851734")]
		get
		{
			return 0m;
		}
		[Token(Token = "0x60032D2")]
		[Address(RVA = "0xCC0AC8", Offset = "0xCC0AC8", VA = "0xCC0AC8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851744", Offset = "0x851744")]
		set
		{
		}
	}

	[Token(Token = "0x17000580")]
	[field: Token(Token = "0x4002B38")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851624", Offset = "0x851624")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851624", Offset = "0x851624")]
	public decimal MinPaybackPercentage
	{
		[Token(Token = "0x60032D3")]
		[Address(RVA = "0xCC0AD0", Offset = "0xCC0AD0", VA = "0xCC0AD0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851754", Offset = "0x851754")]
		get
		{
			return 0m;
		}
		[Token(Token = "0x60032D4")]
		[Address(RVA = "0xCC0ADC", Offset = "0xCC0ADC", VA = "0xCC0ADC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851764", Offset = "0x851764")]
		set
		{
		}
	}

	[Token(Token = "0x17000581")]
	[field: Token(Token = "0x4002B39")]
	[field: FieldOffset(Offset = "0x38")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851660", Offset = "0x851660")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851660", Offset = "0x851660")]
	public decimal MinPaybackPercentageWithoutProgressiveContributions
	{
		[Token(Token = "0x60032D5")]
		[Address(RVA = "0xCC0AE4", Offset = "0xCC0AE4", VA = "0xCC0AE4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851774", Offset = "0x851774")]
		get
		{
			return 0m;
		}
		[Token(Token = "0x60032D6")]
		[Address(RVA = "0xCC0AF0", Offset = "0xCC0AF0", VA = "0xCC0AF0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851784", Offset = "0x851784")]
		set
		{
		}
	}

	[Token(Token = "0x17000582")]
	[field: Token(Token = "0x4002B3A")]
	[field: FieldOffset(Offset = "0x48")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85169C", Offset = "0x85169C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85169C", Offset = "0x85169C")]
	public bool MinPaybackPercentageWithoutProgressiveContributionsSpecified
	{
		[Token(Token = "0x60032D7")]
		[Address(RVA = "0xCC0AF8", Offset = "0xCC0AF8", VA = "0xCC0AF8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851794", Offset = "0x851794")]
		get
		{
			return default;
		}
		[Token(Token = "0x60032D8")]
		[Address(RVA = "0xCC0B00", Offset = "0xCC0B00", VA = "0xCC0B00")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8517A4", Offset = "0x8517A4")]
		set
		{
		}
	}

	[Token(Token = "0x17000583")]
	[field: Token(Token = "0x4002B3B")]
	[field: FieldOffset(Offset = "0x50")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8516D8", Offset = "0x8516D8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8516D8", Offset = "0x8516D8")]
	public List<WinLevel> WinLevels
	{
		[Token(Token = "0x60032D9")]
		[Address(RVA = "0xCC0B0C", Offset = "0xCC0B0C", VA = "0xCC0B0C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8517B4", Offset = "0x8517B4")]
		get
		{
			return null;
		}
		[Token(Token = "0x60032DA")]
		[Address(RVA = "0xCC0B14", Offset = "0xCC0B14", VA = "0xCC0B14")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8517C4", Offset = "0x8517C4")]
		set
		{
		}
	}

	[Token(Token = "0x60032CE")]
	[Address(RVA = "0xCBF82C", Offset = "0xCBF82C", VA = "0xCBF82C")]
	public PaytableAbstract()
	{
	}
}
