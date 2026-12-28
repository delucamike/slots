using System.IO;
using IGT.Game.Core.CompactSerialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000877")]
public class OutcomeCell : ICompactSerializable
{
	[Token(Token = "0x1700056B")]
	[field: Token(Token = "0x4002B20")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850BD4", Offset = "0x850BD4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850BD4", Offset = "0x850BD4")]
	public Cell Cell
	{
		[Token(Token = "0x6003294")]
		[Address(RVA = "0xCB5890", Offset = "0xCB5890", VA = "0xCB5890")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850CC4", Offset = "0x850CC4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003295")]
		[Address(RVA = "0xCBC8C8", Offset = "0xCBC8C8", VA = "0xCBC8C8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850CD4", Offset = "0x850CD4")]
		set
		{
		}
	}

	[Token(Token = "0x1700056C")]
	[field: Token(Token = "0x4002B21")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850C10", Offset = "0x850C10")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850C10", Offset = "0x850C10")]
	public uint stop
	{
		[Token(Token = "0x6003296")]
		[Address(RVA = "0xCBC8B8", Offset = "0xCBC8B8", VA = "0xCBC8B8")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850CE4", Offset = "0x850CE4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003297")]
		[Address(RVA = "0xCBC8C0", Offset = "0xCBC8C0", VA = "0xCBC8C0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850CF4", Offset = "0x850CF4")]
		set
		{
		}
	}

	[Token(Token = "0x1700056D")]
	[field: Token(Token = "0x4002B22")]
	[field: FieldOffset(Offset = "0x1C")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850C4C", Offset = "0x850C4C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850C4C", Offset = "0x850C4C")]
	public bool stopSpecified
	{
		[Token(Token = "0x6003298")]
		[Address(RVA = "0xCBC8A4", Offset = "0xCBC8A4", VA = "0xCBC8A4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850D04", Offset = "0x850D04")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003299")]
		[Address(RVA = "0xCBC8AC", Offset = "0xCBC8AC", VA = "0xCBC8AC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850D14", Offset = "0x850D14")]
		set
		{
		}
	}

	[Token(Token = "0x1700056E")]
	[field: Token(Token = "0x4002B23")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850C88", Offset = "0x850C88")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850C88", Offset = "0x850C88")]
	public string symbolID
	{
		[Token(Token = "0x600329A")]
		[Address(RVA = "0xCB58A0", Offset = "0xCB58A0", VA = "0xCB58A0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850D24", Offset = "0x850D24")]
		get
		{
			return null;
		}
		[Token(Token = "0x600329B")]
		[Address(RVA = "0xCBC89C", Offset = "0xCBC89C", VA = "0xCBC89C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x850D34", Offset = "0x850D34")]
		set
		{
		}
	}

	[Token(Token = "0x6003293")]
	[Address(RVA = "0xCBC894", Offset = "0xCBC894", VA = "0xCBC894")]
	public OutcomeCell()
	{
	}

	[Token(Token = "0x600329C")]
	[Address(RVA = "0xCBE7CC", Offset = "0xCBE7CC", VA = "0xCBE7CC", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x600329D")]
	[Address(RVA = "0xCBE9E8", Offset = "0xCBE9E8", VA = "0xCBE9E8", Slot = "4")]
	public void Serialize(Stream stream)
	{
	}

	[Token(Token = "0x600329E")]
	[Address(RVA = "0xCBEAA4", Offset = "0xCBEAA4", VA = "0xCBEAA4", Slot = "5")]
	public void Deserialize(Stream stream)
	{
	}
}
