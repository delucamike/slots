using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x2000811")]
internal class HttpRequest
{
	[Token(Token = "0x2000812")]
	internal enum HTTPMethodType
	{
		[Token(Token = "0x4002957")]
		GET,
		[Token(Token = "0x4002958")]
		POST
	}

	[Token(Token = "0x4002951")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<string, string> headers;

	[Token(Token = "0x17000506")]
	[field: Token(Token = "0x4002952")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DFA4", Offset = "0x84DFA4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84DFA4", Offset = "0x84DFA4")]
	internal string URL
	{
		[Token(Token = "0x6002F65")]
		[Address(RVA = "0xC89168", Offset = "0xC89168", VA = "0xC89168")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E094", Offset = "0x84E094")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002F66")]
		[Address(RVA = "0xC89158", Offset = "0xC89158", VA = "0xC89158")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E0A4", Offset = "0x84E0A4")]
		private set
		{
		}
	}

	[Token(Token = "0x17000507")]
	[field: Token(Token = "0x4002953")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84DFE0", Offset = "0x84DFE0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84DFE0", Offset = "0x84DFE0")]
	internal HTTPMethodType HTTPMethod
	{
		[Token(Token = "0x6002F67")]
		[Address(RVA = "0xC89170", Offset = "0xC89170", VA = "0xC89170")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E0B4", Offset = "0x84E0B4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F68")]
		[Address(RVA = "0xC7E61C", Offset = "0xC7E61C", VA = "0xC7E61C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E0C4", Offset = "0x84E0C4")]
		set
		{
		}
	}

	[Token(Token = "0x17000508")]
	[field: Token(Token = "0x4002954")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E01C", Offset = "0x84E01C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E01C", Offset = "0x84E01C")]
	internal string HTTPBody
	{
		[Token(Token = "0x6002F69")]
		[Address(RVA = "0xC89178", Offset = "0xC89178", VA = "0xC89178")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E0D4", Offset = "0x84E0D4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002F6A")]
		[Address(RVA = "0xC7E624", Offset = "0xC7E624", VA = "0xC7E624")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E0E4", Offset = "0x84E0E4")]
		set
		{
		}
	}

	[Token(Token = "0x17000509")]
	[field: Token(Token = "0x4002955")]
	[field: FieldOffset(Offset = "0x30")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E058", Offset = "0x84E058")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E058", Offset = "0x84E058")]
	internal int TimeoutSeconds
	{
		[Token(Token = "0x6002F6B")]
		[Address(RVA = "0xC89180", Offset = "0xC89180", VA = "0xC89180")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E0F4", Offset = "0x84E0F4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002F6C")]
		[Address(RVA = "0xC80F6C", Offset = "0xC80F6C", VA = "0xC80F6C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E104", Offset = "0x84E104")]
		set
		{
		}
	}

	[Token(Token = "0x6002F64")]
	[Address(RVA = "0xC7E544", Offset = "0xC7E544", VA = "0xC7E544")]
	internal HttpRequest(string url)
	{
	}

	[Token(Token = "0x6002F6D")]
	[Address(RVA = "0xC89188", Offset = "0xC89188", VA = "0xC89188")]
	internal Dictionary<string, string> getHeaders()
	{
		return null;
	}

	[Token(Token = "0x6002F6E")]
	[Address(RVA = "0xC7E62C", Offset = "0xC7E62C", VA = "0xC7E62C")]
	internal void setHeader(string field, string value)
	{
	}

	[Token(Token = "0x6002F6F")]
	[Address(RVA = "0xC89190", Offset = "0xC89190", VA = "0xC89190", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
