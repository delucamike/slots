using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json;

[Token(Token = "0x20008E2")]
public class JsonReaderException : Exception
{
	[Token(Token = "0x17000674")]
	[field: Token(Token = "0x4002CA1")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85602C", Offset = "0x85602C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85602C", Offset = "0x85602C")]
	public int LineNumber
	{
		[Token(Token = "0x6003668")]
		[Address(RVA = "0xE8A2A8", Offset = "0xE8A2A8", VA = "0xE8A2A8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8560A4", Offset = "0x8560A4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003669")]
		[Address(RVA = "0xE8A298", Offset = "0xE8A298", VA = "0xE8A298")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8560B4", Offset = "0x8560B4")]
		private set
		{
		}
	}

	[Token(Token = "0x17000675")]
	[field: Token(Token = "0x4002CA2")]
	[field: FieldOffset(Offset = "0x64")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856068", Offset = "0x856068")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x856068", Offset = "0x856068")]
	public int LinePosition
	{
		[Token(Token = "0x600366A")]
		[Address(RVA = "0xE8A2B0", Offset = "0xE8A2B0", VA = "0xE8A2B0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8560C4", Offset = "0x8560C4")]
		get
		{
			return default;
		}
		[Token(Token = "0x600366B")]
		[Address(RVA = "0xE8A2A0", Offset = "0xE8A2A0", VA = "0xE8A2A0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8560D4", Offset = "0x8560D4")]
		private set
		{
		}
	}

	[Token(Token = "0x6003664")]
	[Address(RVA = "0xE8A250", Offset = "0xE8A250", VA = "0xE8A250")]
	public JsonReaderException()
	{
	}

	[Token(Token = "0x6003665")]
	[Address(RVA = "0xE75788", Offset = "0xE75788", VA = "0xE75788")]
	public JsonReaderException(string message)
	{
	}

	[Token(Token = "0x6003666")]
	[Address(RVA = "0xE8A258", Offset = "0xE8A258", VA = "0xE8A258")]
	public JsonReaderException(string message, Exception innerException)
	{
	}

	[Token(Token = "0x6003667")]
	[Address(RVA = "0xE8A260", Offset = "0xE8A260", VA = "0xE8A260")]
	internal JsonReaderException(string message, Exception innerException, int lineNumber, int linePosition)
	{
	}
}
