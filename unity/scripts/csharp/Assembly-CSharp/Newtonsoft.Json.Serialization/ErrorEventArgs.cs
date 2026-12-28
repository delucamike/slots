using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x200092D")]
public class ErrorEventArgs : EventArgs
{
	[Token(Token = "0x1700073E")]
	[field: Token(Token = "0x4002E17")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858DF0", Offset = "0x858DF0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x858DF0", Offset = "0x858DF0")]
	public object CurrentObject
	{
		[Token(Token = "0x6003AB1")]
		[Address(RVA = "0xBA7D64", Offset = "0xBA7D64", VA = "0xBA7D64")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858E68", Offset = "0x858E68")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003AB2")]
		[Address(RVA = "0xBA7D54", Offset = "0xBA7D54", VA = "0xBA7D54")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858E78", Offset = "0x858E78")]
		private set
		{
		}
	}

	[Token(Token = "0x1700073F")]
	[field: Token(Token = "0x4002E18")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858E2C", Offset = "0x858E2C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x858E2C", Offset = "0x858E2C")]
	public ErrorContext ErrorContext
	{
		[Token(Token = "0x6003AB3")]
		[Address(RVA = "0xBA7D6C", Offset = "0xBA7D6C", VA = "0xBA7D6C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858E88", Offset = "0x858E88")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003AB4")]
		[Address(RVA = "0xBA7D5C", Offset = "0xBA7D5C", VA = "0xBA7D5C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858E98", Offset = "0x858E98")]
		private set
		{
		}
	}

	[Token(Token = "0x6003AB0")]
	[Address(RVA = "0xBA7CD4", Offset = "0xBA7CD4", VA = "0xBA7CD4")]
	public ErrorEventArgs(object currentObject, ErrorContext errorContext)
	{
	}
}
