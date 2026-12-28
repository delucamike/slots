using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace IO.Swagger.Client;

[Token(Token = "0x20007EC")]
public class ApiException : Exception
{
	[Token(Token = "0x170004A9")]
	[field: Token(Token = "0x4002878")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BAEC", Offset = "0x84BAEC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84BAEC", Offset = "0x84BAEC")]
	public int ErrorCode
	{
		[Token(Token = "0x6002D07")]
		[Address(RVA = "0x9028E4", Offset = "0x9028E4", VA = "0x9028E4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BB64", Offset = "0x84BB64")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002D08")]
		[Address(RVA = "0x9028D4", Offset = "0x9028D4", VA = "0x9028D4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BB74", Offset = "0x84BB74")]
		set
		{
		}
	}

	[Token(Token = "0x170004AA")]
	[field: Token(Token = "0x4002879")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BB28", Offset = "0x84BB28")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84BB28", Offset = "0x84BB28")]
	public object ErrorContent
	{
		[Token(Token = "0x6002D09")]
		[Address(RVA = "0x9028EC", Offset = "0x9028EC", VA = "0x9028EC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BB84", Offset = "0x84BB84")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002D0A")]
		[Address(RVA = "0x9028DC", Offset = "0x9028DC", VA = "0x9028DC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BB94", Offset = "0x84BB94")]
		private set
		{
		}
	}

	[Token(Token = "0x6002D04")]
	[Address(RVA = "0x902898", Offset = "0x902898", VA = "0x902898")]
	public ApiException()
	{
	}

	[Token(Token = "0x6002D05")]
	[Address(RVA = "0x9028A0", Offset = "0x9028A0", VA = "0x9028A0")]
	public ApiException(int errorCode, string message)
	{
	}

	[Token(Token = "0x6002D06")]
	[Address(RVA = "0x900C5C", Offset = "0x900C5C", VA = "0x900C5C")]
	public ApiException(int errorCode, string message, [Optional] object errorContent)
	{
	}
}
