using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008C2")]
public class BsonObjectIdConverter : JsonConverter
{
	[Token(Token = "0x6003547")]
	[Address(RVA = "0xE7989C", Offset = "0xE7989C", VA = "0xE7989C")]
	public BsonObjectIdConverter()
	{
	}

	[Token(Token = "0x6003548")]
	[Address(RVA = "0xE798AC", Offset = "0xE798AC", VA = "0xE798AC", Slot = "4")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x6003549")]
	[Address(RVA = "0xE799F4", Offset = "0xE799F4", VA = "0xE799F4", Slot = "5")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x600354A")]
	[Address(RVA = "0xE79C38", Offset = "0xE79C38", VA = "0xE79C38", Slot = "6")]
	public override bool CanConvert(Type objectType)
	{
		return default;
	}
}
