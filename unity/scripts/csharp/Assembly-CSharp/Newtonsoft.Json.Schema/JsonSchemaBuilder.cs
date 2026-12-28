using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Schema;

[Token(Token = "0x2000915")]
internal class JsonSchemaBuilder
{
	[Token(Token = "0x4002D9B")]
	[FieldOffset(Offset = "0x10")]
	private JsonReader _reader;

	[Token(Token = "0x4002D9C")]
	[FieldOffset(Offset = "0x18")]
	private readonly IList<JsonSchema> _stack;

	[Token(Token = "0x4002D9D")]
	[FieldOffset(Offset = "0x20")]
	private readonly JsonSchemaResolver _resolver;

	[Token(Token = "0x4002D9E")]
	[FieldOffset(Offset = "0x28")]
	private JsonSchema _currentSchema;

	[Token(Token = "0x4002D9F")]
	[FieldOffset(Offset = "0x0")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x857EB4", Offset = "0x857EB4")]
	private static Dictionary<string, int> _003C_003Ef__switch_0024map6;

	[Token(Token = "0x17000712")]
	private JsonSchema CurrentSchema
	{
		[Token(Token = "0x60039D4")]
		[Address(RVA = "0xDFAD38", Offset = "0xDFAD38", VA = "0xDFAD38")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60039D1")]
	[Address(RVA = "0xDF975C", Offset = "0xDF975C", VA = "0xDF975C")]
	public JsonSchemaBuilder(JsonSchemaResolver resolver)
	{
	}

	[Token(Token = "0x60039D2")]
	[Address(RVA = "0xDFAA88", Offset = "0xDFAA88", VA = "0xDFAA88")]
	private void Push(JsonSchema value)
	{
	}

	[Token(Token = "0x60039D3")]
	[Address(RVA = "0xDFABD8", Offset = "0xDFABD8", VA = "0xDFABD8")]
	private JsonSchema Pop()
	{
		return null;
	}

	[Token(Token = "0x60039D5")]
	[Address(RVA = "0xDF97DC", Offset = "0xDF97DC", VA = "0xDF97DC")]
	internal JsonSchema Parse(JsonReader reader)
	{
		return null;
	}

	[Token(Token = "0x60039D6")]
	[Address(RVA = "0xDFAD40", Offset = "0xDFAD40", VA = "0xDFAD40")]
	private JsonSchema BuildSchema()
	{
		return null;
	}

	[Token(Token = "0x60039D7")]
	[Address(RVA = "0xDFB3C0", Offset = "0xDFB3C0", VA = "0xDFB3C0")]
	private void ProcessSchemaProperty(string propertyName)
	{
	}

	[Token(Token = "0x60039D8")]
	[Address(RVA = "0xDFE89C", Offset = "0xDFE89C", VA = "0xDFE89C")]
	private void ProcessExtends()
	{
	}

	[Token(Token = "0x60039D9")]
	[Address(RVA = "0xDFE5E0", Offset = "0xDFE5E0", VA = "0xDFE5E0")]
	private void ProcessEnum()
	{
	}

	[Token(Token = "0x60039DA")]
	[Address(RVA = "0xDFDDC0", Offset = "0xDFDDC0", VA = "0xDFDDC0")]
	private void ProcessOptions()
	{
	}

	[Token(Token = "0x60039DB")]
	[Address(RVA = "0xDFDD8C", Offset = "0xDFDD8C", VA = "0xDFDD8C")]
	private void ProcessDefault()
	{
	}

	[Token(Token = "0x60039DC")]
	[Address(RVA = "0xDFD8C0", Offset = "0xDFD8C0", VA = "0xDFD8C0")]
	private void ProcessIdentity()
	{
	}

	[Token(Token = "0x60039DD")]
	[Address(RVA = "0xDFD468", Offset = "0xDFD468", VA = "0xDFD468")]
	private void ProcessAdditionalProperties()
	{
	}

	[Token(Token = "0x60039DE")]
	[Address(RVA = "0xDFD594", Offset = "0xDFD594", VA = "0xDFD594")]
	private void ProcessPatternProperties()
	{
	}

	[Token(Token = "0x60039DF")]
	[Address(RVA = "0xDFD100", Offset = "0xDFD100", VA = "0xDFD100")]
	private void ProcessItems()
	{
	}

	[Token(Token = "0x60039E0")]
	[Address(RVA = "0xDFCC74", Offset = "0xDFCC74", VA = "0xDFCC74")]
	private void ProcessProperties()
	{
	}

	[Token(Token = "0x60039E1")]
	[Address(RVA = "0xDFC844", Offset = "0xDFC844", VA = "0xDFC844")]
	private JsonSchemaType? ProcessType()
	{
		return null;
	}

	[Token(Token = "0x60039E2")]
	[Address(RVA = "0xDFE8CC", Offset = "0xDFE8CC", VA = "0xDFE8CC")]
	internal static JsonSchemaType MapType(string type)
	{
		return default;
	}

	[Token(Token = "0x60039E3")]
	[Address(RVA = "0xDFEACC", Offset = "0xDFEACC", VA = "0xDFEACC")]
	internal static string MapType(JsonSchemaType type)
	{
		return null;
	}
}
