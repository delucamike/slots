using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008C3")]
public abstract class CustomCreationConverter<T> : JsonConverter
{
	[Token(Token = "0x17000637")]
	public override bool CanWrite
	{
		[Token(Token = "0x6003550")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600354B")]
	protected CustomCreationConverter()
	{
	}

	[Token(Token = "0x600354C")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x600354D")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x600354E")]
	public abstract T Create(Type objectType);

	[Token(Token = "0x600354F")]
	public override bool CanConvert(Type objectType)
	{
		return default;
	}
}
