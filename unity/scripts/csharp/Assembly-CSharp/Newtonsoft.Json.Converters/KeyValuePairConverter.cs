using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008C8")]
public class KeyValuePairConverter : JsonConverter
{
	[Token(Token = "0x600355F")]
	[Address(RVA = "0xE7B0E8", Offset = "0xE7B0E8", VA = "0xE7B0E8")]
	public KeyValuePairConverter()
	{
	}

	[Token(Token = "0x6003560")]
	[Address(RVA = "0xE7B0F0", Offset = "0xE7B0F0", VA = "0xE7B0F0", Slot = "4")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x6003561")]
	[Address(RVA = "0xE7B2A8", Offset = "0xE7B2A8", VA = "0xE7B2A8", Slot = "5")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x6003562")]
	[Address(RVA = "0xE7B588", Offset = "0xE7B588", VA = "0xE7B588", Slot = "6")]
	public override bool CanConvert(Type objectType)
	{
		return default;
	}
}
