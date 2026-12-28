using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x200080A")]
internal class EngageRequest
{
	[Token(Token = "0x17000501")]
	[field: Token(Token = "0x400292F")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DC00", Offset = "0x84DC00")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84DC00", Offset = "0x84DC00")]
	public string DecisionPoint
	{
		[Token(Token = "0x6002F2C")]
		[Address(RVA = "0xC81370", Offset = "0xC81370", VA = "0xC81370")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DCB4", Offset = "0x84DCB4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002F2D")]
		[Address(RVA = "0xC83B50", Offset = "0xC83B50", VA = "0xC83B50")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DCC4", Offset = "0x84DCC4")]
		private set
		{
		}
	}

	[Token(Token = "0x17000502")]
	[field: Token(Token = "0x4002930")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DC3C", Offset = "0x84DC3C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84DC3C", Offset = "0x84DC3C")]
	public string Flavour
	{
		[Token(Token = "0x6002F2E")]
		[Address(RVA = "0xC81378", Offset = "0xC81378", VA = "0xC81378")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DCD4", Offset = "0x84DCD4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002F2F")]
		[Address(RVA = "0xC7AAB4", Offset = "0xC7AAB4", VA = "0xC7AAB4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DCE4", Offset = "0x84DCE4")]
		set
		{
		}
	}

	[Token(Token = "0x17000503")]
	[field: Token(Token = "0x4002931")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DC78", Offset = "0x84DC78")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84DC78", Offset = "0x84DC78")]
	public Dictionary<string, object> Parameters
	{
		[Token(Token = "0x6002F30")]
		[Address(RVA = "0xC83B58", Offset = "0xC83B58", VA = "0xC83B58")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DCF4", Offset = "0x84DCF4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002F31")]
		[Address(RVA = "0xC7AABC", Offset = "0xC7AABC", VA = "0xC7AABC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DD04", Offset = "0x84DD04")]
		set
		{
		}
	}

	[Token(Token = "0x6002F2B")]
	[Address(RVA = "0xC7AA20", Offset = "0xC7AA20", VA = "0xC7AA20")]
	public EngageRequest(string decisionPoint)
	{
	}

	[Token(Token = "0x6002F32")]
	[Address(RVA = "0xC80AEC", Offset = "0xC80AEC", VA = "0xC80AEC")]
	public string ToJSON()
	{
		return null;
	}

	[Token(Token = "0x6002F33")]
	[Address(RVA = "0xC83B60", Offset = "0xC83B60", VA = "0xC83B60", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
