using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Schema;

[Token(Token = "0x200091E")]
public class JsonSchemaResolver
{
	[Token(Token = "0x17000733")]
	[field: Token(Token = "0x4002DE9")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8589EC", Offset = "0x8589EC")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8589EC", Offset = "0x8589EC")]
	public IList<JsonSchema> LoadedSchemas
	{
		[Token(Token = "0x6003A4E")]
		[Address(RVA = "0xDFABD0", Offset = "0xDFABD0", VA = "0xDFABD0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x858A28", Offset = "0x858A28")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003A4F")]
		[Address(RVA = "0xE03460", Offset = "0xE03460", VA = "0xE03460")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x858A38", Offset = "0x858A38")]
		protected set
		{
		}
	}

	[Token(Token = "0x6003A4D")]
	[Address(RVA = "0xDF9638", Offset = "0xDF9638", VA = "0xDF9638")]
	public JsonSchemaResolver()
	{
	}

	[Token(Token = "0x6003A50")]
	[Address(RVA = "0xE03468", Offset = "0xE03468", VA = "0xE03468", Slot = "4")]
	public virtual JsonSchema GetSchema(string id)
	{
		return null;
	}
}
