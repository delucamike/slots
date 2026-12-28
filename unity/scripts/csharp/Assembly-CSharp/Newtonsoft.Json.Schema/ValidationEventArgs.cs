using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Schema;

[Token(Token = "0x2000923")]
public class ValidationEventArgs : EventArgs
{
	[Token(Token = "0x4002DFB")]
	[FieldOffset(Offset = "0x10")]
	private readonly JsonSchemaException _ex;

	[Token(Token = "0x17000734")]
	public JsonSchemaException Exception
	{
		[Token(Token = "0x6003A5D")]
		[Address(RVA = "0xE047DC", Offset = "0xE047DC", VA = "0xE047DC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000735")]
	public string Message
	{
		[Token(Token = "0x6003A5E")]
		[Address(RVA = "0xE047E4", Offset = "0xE047E4", VA = "0xE047E4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6003A5C")]
	[Address(RVA = "0xE04744", Offset = "0xE04744", VA = "0xE04744")]
	internal ValidationEventArgs(JsonSchemaException ex)
	{
	}
}
