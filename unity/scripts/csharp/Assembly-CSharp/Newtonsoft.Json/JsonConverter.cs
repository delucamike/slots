using System;
using Il2CppDummyDll;
using Newtonsoft.Json.Schema;

namespace Newtonsoft.Json;

[Token(Token = "0x20008DA")]
public abstract class JsonConverter
{
	[Token(Token = "0x17000660")]
	public virtual bool CanRead
	{
		[Token(Token = "0x6003628")]
		[Address(RVA = "0xE88D8C", Offset = "0xE88D8C", VA = "0xE88D8C", Slot = "8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000661")]
	public virtual bool CanWrite
	{
		[Token(Token = "0x6003629")]
		[Address(RVA = "0xE88D94", Offset = "0xE88D94", VA = "0xE88D94", Slot = "9")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6003623")]
	[Address(RVA = "0xE798A4", Offset = "0xE798A4", VA = "0xE798A4")]
	protected JsonConverter()
	{
	}

	[Token(Token = "0x6003624")]
	public abstract void WriteJson(JsonWriter writer, object value, JsonSerializer serializer);

	[Token(Token = "0x6003625")]
	public abstract object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer);

	[Token(Token = "0x6003626")]
	public abstract bool CanConvert(Type objectType);

	[Token(Token = "0x6003627")]
	[Address(RVA = "0xE88D84", Offset = "0xE88D84", VA = "0xE88D84", Slot = "7")]
	public virtual JsonSchema GetSchema()
	{
		return null;
	}
}
