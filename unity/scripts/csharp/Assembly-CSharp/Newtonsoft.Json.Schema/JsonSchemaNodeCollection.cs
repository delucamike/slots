using System.Collections.ObjectModel;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Schema;

[Token(Token = "0x200091D")]
internal class JsonSchemaNodeCollection : KeyedCollection<string, JsonSchemaNode>
{
	[Token(Token = "0x6003A4B")]
	[Address(RVA = "0xE01D78", Offset = "0xE01D78", VA = "0xE01D78")]
	public JsonSchemaNodeCollection()
	{
	}

	[Token(Token = "0x6003A4C")]
	[Address(RVA = "0xE03438", Offset = "0xE03438", VA = "0xE03438", Slot = "37")]
	protected override string GetKeyForItem(JsonSchemaNode item)
	{
		return null;
	}
}
