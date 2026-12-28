using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Schema;

[Token(Token = "0x2000920")]
internal class JsonSchemaWriter
{
	[Token(Token = "0x4002DF4")]
	[FieldOffset(Offset = "0x10")]
	private readonly JsonWriter _writer;

	[Token(Token = "0x4002DF5")]
	[FieldOffset(Offset = "0x18")]
	private readonly JsonSchemaResolver _resolver;

	[Token(Token = "0x4002DF6")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858A68", Offset = "0x858A68")]
	private static Func<JsonSchemaType, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x6003A51")]
	[Address(RVA = "0xDF9A74", Offset = "0xDF9A74", VA = "0xDF9A74")]
	public JsonSchemaWriter(JsonWriter writer, JsonSchemaResolver resolver)
	{
	}

	[Token(Token = "0x6003A52")]
	[Address(RVA = "0xE035C4", Offset = "0xE035C4", VA = "0xE035C4")]
	private void ReferenceOrWriteSchema(JsonSchema schema)
	{
	}

	[Token(Token = "0x6003A53")]
	[Address(RVA = "0xDF9AF0", Offset = "0xDF9AF0", VA = "0xDF9AF0")]
	public void WriteSchema(JsonSchema schema)
	{
	}

	[Token(Token = "0x6003A54")]
	[Address(RVA = "0xE03D64", Offset = "0xE03D64", VA = "0xE03D64")]
	private void WriteSchemaDictionaryIfNotNull(JsonWriter writer, string propertyName, IDictionary<string, JsonSchema> properties)
	{
	}

	[Token(Token = "0x6003A55")]
	[Address(RVA = "0xE0407C", Offset = "0xE0407C", VA = "0xE0407C")]
	private void WriteItems(JsonSchema schema)
	{
	}

	[Token(Token = "0x6003A56")]
	[Address(RVA = "0xE03760", Offset = "0xE03760", VA = "0xE03760")]
	private void WriteType(string propertyName, JsonWriter writer, JsonSchemaType type)
	{
	}

	[Token(Token = "0x6003A57")]
	[Address(RVA = "0xE036E8", Offset = "0xE036E8", VA = "0xE036E8")]
	private void WritePropertyIfNotNull(JsonWriter writer, string propertyName, object value)
	{
	}

	[Token(Token = "0x6003A58")]
	[Address(RVA = "0xE04490", Offset = "0xE04490", VA = "0xE04490")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858A78", Offset = "0x858A78")]
	private static bool _003CWriteType_003Em__0(JsonSchemaType v)
	{
		return default;
	}
}
