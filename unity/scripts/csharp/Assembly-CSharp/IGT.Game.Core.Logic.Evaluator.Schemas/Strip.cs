using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000898")]
[AttributeAttribute(Name = "XmlTypeAttribute", RVA = "0x853EBC", Offset = "0x853EBC")]
public class Strip
{
	[Token(Token = "0x4002BBC")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x853F78", Offset = "0x853F78")]
	private static Func<int, StopType, int> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x170005E3")]
	[AttributeAttribute(Name = "XmlAttributeAttribute", RVA = "0x853FD8", Offset = "0x853FD8")]
	[field: Token(Token = "0x4002BBA")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x853F00", Offset = "0x853F00")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x853F00", Offset = "0x853F00")]
	public string name
	{
		[Token(Token = "0x60033EE")]
		[Address(RVA = "0xCC9440", Offset = "0xCC9440", VA = "0xCC9440")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x853F88", Offset = "0x853F88")]
		get
		{
			return null;
		}
		[Token(Token = "0x60033EF")]
		[Address(RVA = "0xCC9448", Offset = "0xCC9448", VA = "0xCC9448")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x853F98", Offset = "0x853F98")]
		set
		{
		}
	}

	[Token(Token = "0x170005E4")]
	[AttributeAttribute(Name = "XmlElementAttribute", RVA = "0x853FE8", Offset = "0x853FE8")]
	[field: Token(Token = "0x4002BBB")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x853F3C", Offset = "0x853F3C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x853F3C", Offset = "0x853F3C")]
	public List<StopType> Stop
	{
		[Token(Token = "0x60033F0")]
		[Address(RVA = "0xCC9450", Offset = "0xCC9450", VA = "0xCC9450")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x853FA8", Offset = "0x853FA8")]
		get
		{
			return null;
		}
		[Token(Token = "0x60033F1")]
		[Address(RVA = "0xCC9438", Offset = "0xCC9438", VA = "0xCC9438")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x853FB8", Offset = "0x853FB8")]
		set
		{
		}
	}

	[Token(Token = "0x170005E5")]
	public int TotalWeight
	{
		[Token(Token = "0x60033F2")]
		[Address(RVA = "0xCC9458", Offset = "0xCC9458", VA = "0xCC9458")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60033ED")]
	[Address(RVA = "0xCC93C4", Offset = "0xCC93C4", VA = "0xCC93C4")]
	public Strip()
	{
	}

	[Token(Token = "0x60033F3")]
	[Address(RVA = "0xCC9524", Offset = "0xCC9524", VA = "0xCC9524")]
	public int GetStopIndexForWeight(int weight)
	{
		return default;
	}

	[Token(Token = "0x60033F4")]
	[Address(RVA = "0xCC96A0", Offset = "0xCC96A0", VA = "0xCC96A0")]
	public int GetWeightForStopIndex(int physicalStop)
	{
		return default;
	}

	[Token(Token = "0x60033F5")]
	[Address(RVA = "0xCC9954", Offset = "0xCC9954", VA = "0xCC9954")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x853FC8", Offset = "0x853FC8")]
	private static int _003Cget_TotalWeight_003Em__0(int current, StopType stop)
	{
		return default;
	}
}
