using System;
using Il2CppDummyDll;

namespace JsonFx.Json;

[Token(Token = "0x2000003")]
[AttributeAttribute(Name = "AttributeUsageAttribute", RVA = "0x810730", Offset = "0x810730")]
public sealed class JsonIgnoreAttribute : Attribute
{
	[Token(Token = "0x6000002")]
	[Address(RVA = "0x17A50D4", Offset = "0x17A50D4", VA = "0x17A50D4")]
	public static bool IsJsonIgnore(object value)
	{
		return default;
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x17A52A4", Offset = "0x17A52A4", VA = "0x17A52A4")]
	public static bool IsXmlIgnore(object value)
	{
		return default;
	}
}
