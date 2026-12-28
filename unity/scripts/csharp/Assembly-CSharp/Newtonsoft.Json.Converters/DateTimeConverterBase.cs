using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008C4")]
public abstract class DateTimeConverterBase : JsonConverter
{
	[Token(Token = "0x6003551")]
	[Address(RVA = "0xE79CBC", Offset = "0xE79CBC", VA = "0xE79CBC")]
	protected DateTimeConverterBase()
	{
	}

	[Token(Token = "0x6003552")]
	[Address(RVA = "0xE79CC4", Offset = "0xE79CC4", VA = "0xE79CC4", Slot = "6")]
	public override bool CanConvert(Type objectType)
	{
		return default;
	}
}
