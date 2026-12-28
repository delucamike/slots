using Il2CppDummyDll;
using Newtonsoft.Json.Linq;

namespace Newtonsoft.Json.Schema;

[Token(Token = "0x2000921")]
public static class SchemaExtensions
{
	[Token(Token = "0x6003A59")]
	[Address(RVA = "0xE0449C", Offset = "0xE0449C", VA = "0xE0449C")]
	public static bool IsValid(this JToken source, JsonSchema schema)
	{
		return default;
	}

	[Token(Token = "0x6003A5A")]
	[Address(RVA = "0xE04734", Offset = "0xE04734", VA = "0xE04734")]
	public static void Validate(this JToken source, JsonSchema schema)
	{
	}

	[Token(Token = "0x6003A5B")]
	[Address(RVA = "0xE04570", Offset = "0xE04570", VA = "0xE04570")]
	public static void Validate(this JToken source, JsonSchema schema, ValidationEventHandler validationEventHandler)
	{
	}
}
