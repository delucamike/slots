using System.Collections.Generic;
using System.IO;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x20008A0")]
public class WinOutcome : ICompactSerializable
{
	[Token(Token = "0x17000602")]
	[field: Token(Token = "0x4002BDA")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854D64", Offset = "0x854D64")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x854D64", Offset = "0x854D64")]
	public string name
	{
		[Token(Token = "0x600343E")]
		[Address(RVA = "0xCCA9F8", Offset = "0xCCA9F8", VA = "0xCCA9F8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854E18", Offset = "0x854E18")]
		get
		{
			return null;
		}
		[Token(Token = "0x600343F")]
		[Address(RVA = "0xCCAA00", Offset = "0xCCAA00", VA = "0xCCAA00")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854E28", Offset = "0x854E28")]
		set
		{
		}
	}

	[Token(Token = "0x17000603")]
	[field: Token(Token = "0x4002BDB")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854DA0", Offset = "0x854DA0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x854DA0", Offset = "0x854DA0")]
	public long totalWinAmount
	{
		[Token(Token = "0x6003440")]
		[Address(RVA = "0xCB2B80", Offset = "0xCB2B80", VA = "0xCB2B80")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854E38", Offset = "0x854E38")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003441")]
		[Address(RVA = "0xCB2B88", Offset = "0xCB2B88", VA = "0xCB2B88")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854E48", Offset = "0x854E48")]
		set
		{
		}
	}

	[Token(Token = "0x17000604")]
	[field: Token(Token = "0x4002BDC")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854DDC", Offset = "0x854DDC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x854DDC", Offset = "0x854DDC")]
	public List<WinOutcomeItem> WinOutcomeItems
	{
		[Token(Token = "0x6003442")]
		[Address(RVA = "0xCB0F30", Offset = "0xCB0F30", VA = "0xCB0F30")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854E58", Offset = "0x854E58")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003443")]
		[Address(RVA = "0xCCA9F0", Offset = "0xCCA9F0", VA = "0xCCA9F0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x854E68", Offset = "0x854E68")]
		set
		{
		}
	}

	[Token(Token = "0x600343D")]
	[Address(RVA = "0xCB40B8", Offset = "0xCB40B8", VA = "0xCB40B8")]
	public WinOutcome()
	{
	}

	[Token(Token = "0x6003444")]
	[Address(RVA = "0xCCAA08", Offset = "0xCCAA08", VA = "0xCCAA08", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6003445")]
	[Address(RVA = "0xCCACFC", Offset = "0xCCACFC", VA = "0xCCACFC", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x6003446")]
	[Address(RVA = "0xCCADAC", Offset = "0xCCADAC", VA = "0xCCADAC", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}
}
