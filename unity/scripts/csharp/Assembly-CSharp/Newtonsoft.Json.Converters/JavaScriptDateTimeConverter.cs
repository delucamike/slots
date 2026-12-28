using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008C6")]
public class JavaScriptDateTimeConverter : DateTimeConverterBase
{
	[Token(Token = "0x600355C")]
	[Address(RVA = "0xE7A780", Offset = "0xE7A780", VA = "0xE7A780")]
	public JavaScriptDateTimeConverter()
	{
	}

	[Token(Token = "0x600355D")]
	[Address(RVA = "0xE7A788", Offset = "0xE7A788", VA = "0xE7A788", Slot = "4")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x600355E")]
	[Address(RVA = "0xE7A9E8", Offset = "0xE7A9E8", VA = "0xE7A9E8", Slot = "5")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}
}
