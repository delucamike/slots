using System;
using System.IO;
using IGT.Game.Core.CompactSerialization;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator;

[Serializable]
[Token(Token = "0x200085D")]
public class EvaluationResult : ICompactSerializable
{
	[Token(Token = "0x17000547")]
	[field: Token(Token = "0x4002ABE")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F7C0", Offset = "0x84F7C0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84F7C0", Offset = "0x84F7C0")]
	public WinOutcome WinOutcome
	{
		[Token(Token = "0x60031CD")]
		[Address(RVA = "0xCB2CBC", Offset = "0xCB2CBC", VA = "0xCB2CBC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F8FC", Offset = "0x84F8FC")]
		get
		{
			return null;
		}
		[Token(Token = "0x60031CC")]
		[Address(RVA = "0xCB2BF0", Offset = "0xCB2BF0", VA = "0xCB2BF0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F8EC", Offset = "0x84F8EC")]
		set
		{
		}
	}

	[Token(Token = "0x17000548")]
	[field: Token(Token = "0x4002ABF")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F7FC", Offset = "0x84F7FC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84F7FC", Offset = "0x84F7FC")]
	public CellPopulationOutcome SymbolWindow
	{
		[Token(Token = "0x60031CF")]
		[Address(RVA = "0xCB2CC4", Offset = "0xCB2CC4", VA = "0xCB2CC4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F91C", Offset = "0x84F91C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60031CE")]
		[Address(RVA = "0xCB2BF8", Offset = "0xCB2BF8", VA = "0xCB2BF8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F90C", Offset = "0x84F90C")]
		set
		{
		}
	}

	[Token(Token = "0x17000549")]
	[field: Token(Token = "0x4002AC0")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F838", Offset = "0x84F838")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84F838", Offset = "0x84F838")]
	public string Name
	{
		[Token(Token = "0x60031D1")]
		[Address(RVA = "0xCB2CCC", Offset = "0xCB2CCC", VA = "0xCB2CCC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F93C", Offset = "0x84F93C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60031D0")]
		[Address(RVA = "0xCB2C54", Offset = "0xCB2C54", VA = "0xCB2C54")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F92C", Offset = "0x84F92C")]
		set
		{
		}
	}

	[Token(Token = "0x1700054A")]
	[field: Token(Token = "0x4002AC1")]
	[field: FieldOffset(Offset = "0x28")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F874", Offset = "0x84F874")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84F874", Offset = "0x84F874")]
	public string PayTableSectionName
	{
		[Token(Token = "0x60031D2")]
		[Address(RVA = "0xCB2CD4", Offset = "0xCB2CD4", VA = "0xCB2CD4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F94C", Offset = "0x84F94C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60031D3")]
		[Address(RVA = "0xCB2BE8", Offset = "0xCB2BE8", VA = "0xCB2BE8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F95C", Offset = "0x84F95C")]
		set
		{
		}
	}

	[Token(Token = "0x1700054B")]
	[field: Token(Token = "0x4002AC2")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F8B0", Offset = "0x84F8B0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84F8B0", Offset = "0x84F8B0")]
	public EvaluationCategory Category
	{
		[Token(Token = "0x60031D4")]
		[Address(RVA = "0xCB2CDC", Offset = "0xCB2CDC", VA = "0xCB2CDC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F96C", Offset = "0x84F96C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60031D5")]
		[Address(RVA = "0xCB2C5C", Offset = "0xCB2C5C", VA = "0xCB2C5C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F97C", Offset = "0x84F97C")]
		set
		{
		}
	}

	[Token(Token = "0x1700054C")]
	public virtual long TotalWin
	{
		[Token(Token = "0x60031D6")]
		[Address(RVA = "0xCB2CE4", Offset = "0xCB2CE4", VA = "0xCB2CE4", Slot = "6")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60031C8")]
	[Address(RVA = "0xCB2BA8", Offset = "0xCB2BA8", VA = "0xCB2BA8")]
	public EvaluationResult(string payTableSectionName, WinOutcome winOutcome, CellPopulationOutcome symbolWindow)
	{
	}

	[Token(Token = "0x60031C9")]
	[Address(RVA = "0xCB2C00", Offset = "0xCB2C00", VA = "0xCB2C00")]
	public EvaluationResult(string name, EvaluationCategory category, string payTableSectionName, WinOutcome winOutcome, CellPopulationOutcome symbolWindow)
	{
	}

	[Token(Token = "0x60031CA")]
	[Address(RVA = "0xCB2C64", Offset = "0xCB2C64", VA = "0xCB2C64")]
	public EvaluationResult(EvaluationCategory category, string payTableSectionName, WinOutcome winOutcome, CellPopulationOutcome symbolWindow)
	{
	}

	[Token(Token = "0x60031CB")]
	[Address(RVA = "0xCB2CB4", Offset = "0xCB2CB4", VA = "0xCB2CB4")]
	public EvaluationResult()
	{
	}

	[Token(Token = "0x60031D7")]
	[Address(RVA = "0xCB2DCC", Offset = "0xCB2DCC", VA = "0xCB2DCC", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x60031D8")]
	[Address(RVA = "0xCB3090", Offset = "0xCB3090", VA = "0xCB3090", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x60031D9")]
	[Address(RVA = "0xCB3160", Offset = "0xCB3160", VA = "0xCB3160", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}
}
