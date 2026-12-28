using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Schema;

[Token(Token = "0x2000917")]
public class JsonSchemaException : Exception
{
	[Token(Token = "0x17000713")]
	[field: Token(Token = "0x4002DC2")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x857ED4", Offset = "0x857ED4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x857ED4", Offset = "0x857ED4")]
	public int LineNumber
	{
		[Token(Token = "0x60039E9")]
		[Address(RVA = "0xDFEF0C", Offset = "0xDFEF0C", VA = "0xDFEF0C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x857F4C", Offset = "0x857F4C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60039EA")]
		[Address(RVA = "0xDFEEFC", Offset = "0xDFEEFC", VA = "0xDFEEFC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x857F5C", Offset = "0x857F5C")]
		private set
		{
		}
	}

	[Token(Token = "0x17000714")]
	[field: Token(Token = "0x4002DC3")]
	[field: FieldOffset(Offset = "0x64")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x857F10", Offset = "0x857F10")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x857F10", Offset = "0x857F10")]
	public int LinePosition
	{
		[Token(Token = "0x60039EB")]
		[Address(RVA = "0xDFEF14", Offset = "0xDFEF14", VA = "0xDFEF14")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x857F6C", Offset = "0x857F6C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60039EC")]
		[Address(RVA = "0xDFEF04", Offset = "0xDFEF04", VA = "0xDFEF04")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x857F7C", Offset = "0x857F7C")]
		private set
		{
		}
	}

	[Token(Token = "0x60039E5")]
	[Address(RVA = "0xDFEEAC", Offset = "0xDFEEAC", VA = "0xDFEEAC")]
	public JsonSchemaException()
	{
	}

	[Token(Token = "0x60039E6")]
	[Address(RVA = "0xDFEEB4", Offset = "0xDFEEB4", VA = "0xDFEEB4")]
	public JsonSchemaException(string message)
	{
	}

	[Token(Token = "0x60039E7")]
	[Address(RVA = "0xDFEEBC", Offset = "0xDFEEBC", VA = "0xDFEEBC")]
	public JsonSchemaException(string message, Exception innerException)
	{
	}

	[Token(Token = "0x60039E8")]
	[Address(RVA = "0xDFEEC4", Offset = "0xDFEEC4", VA = "0xDFEEC4")]
	internal JsonSchemaException(string message, Exception innerException, int lineNumber, int linePosition)
	{
	}
}
