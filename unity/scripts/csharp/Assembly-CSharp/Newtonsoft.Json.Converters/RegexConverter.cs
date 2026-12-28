using System;
using System.Text.RegularExpressions;
using Il2CppDummyDll;
using Newtonsoft.Json.Bson;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008C9")]
public class RegexConverter : JsonConverter
{
	[Token(Token = "0x6003563")]
	[Address(RVA = "0xE7B668", Offset = "0xE7B668", VA = "0xE7B668")]
	public RegexConverter()
	{
	}

	[Token(Token = "0x6003564")]
	[Address(RVA = "0xE7B670", Offset = "0xE7B670", VA = "0xE7B670", Slot = "4")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x6003565")]
	[Address(RVA = "0xE7BAE0", Offset = "0xE7BAE0", VA = "0xE7BAE0")]
	private bool HasFlag(RegexOptions options, RegexOptions flag)
	{
		return default;
	}

	[Token(Token = "0x6003566")]
	[Address(RVA = "0xE7B794", Offset = "0xE7B794", VA = "0xE7B794")]
	private void WriteBson(BsonWriter writer, Regex regex)
	{
	}

	[Token(Token = "0x6003567")]
	[Address(RVA = "0xE7B9AC", Offset = "0xE7B9AC", VA = "0xE7B9AC")]
	private void WriteJson(JsonWriter writer, Regex regex)
	{
	}

	[Token(Token = "0x6003568")]
	[Address(RVA = "0xE7BAF0", Offset = "0xE7BAF0", VA = "0xE7BAF0", Slot = "5")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x6003569")]
	[Address(RVA = "0xE7BB7C", Offset = "0xE7BB7C", VA = "0xE7BB7C")]
	private object ReadBson(BsonReader reader)
	{
		return null;
	}

	[Token(Token = "0x600356A")]
	[Address(RVA = "0xE7BD84", Offset = "0xE7BD84", VA = "0xE7BD84")]
	private Regex ReadJson(JsonReader reader)
	{
		return null;
	}

	[Token(Token = "0x600356B")]
	[Address(RVA = "0xE7BF6C", Offset = "0xE7BF6C", VA = "0xE7BF6C", Slot = "6")]
	public override bool CanConvert(Type objectType)
	{
		return default;
	}
}
