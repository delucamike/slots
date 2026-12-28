using System;
using System.Collections.ObjectModel;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x200093A")]
public class JsonPropertyCollection : KeyedCollection<string, JsonProperty>
{
	[Token(Token = "0x4002E4E")]
	[FieldOffset(Offset = "0x38")]
	private readonly Type _type;

	[Token(Token = "0x6003B3A")]
	[Address(RVA = "0xBAAD38", Offset = "0xBAAD38", VA = "0xBAAD38")]
	public JsonPropertyCollection(Type type)
	{
	}

	[Token(Token = "0x6003B3B")]
	[Address(RVA = "0xBAAF70", Offset = "0xBAAF70", VA = "0xBAAF70", Slot = "37")]
	protected override string GetKeyForItem(JsonProperty item)
	{
		return null;
	}

	[Token(Token = "0x6003B3C")]
	[Address(RVA = "0xBAAF98", Offset = "0xBAAF98", VA = "0xBAAF98")]
	public void AddProperty(JsonProperty property)
	{
	}

	[Token(Token = "0x6003B3D")]
	[Address(RVA = "0xBAB1BC", Offset = "0xBAB1BC", VA = "0xBAB1BC")]
	public JsonProperty GetClosestMatchProperty(string propertyName)
	{
		return null;
	}

	[Token(Token = "0x6003B3E")]
	[Address(RVA = "0xBAB200", Offset = "0xBAB200", VA = "0xBAB200")]
	public JsonProperty GetProperty(string propertyName, StringComparison comparisonType)
	{
		return null;
	}
}
