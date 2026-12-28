using System;
using Il2CppDummyDll;

namespace JsonFx.Json;

[Token(Token = "0x2000004")]
[AttributeAttribute(Name = "AttributeUsageAttribute", RVA = "0x81076C", Offset = "0x81076C")]
public class JsonNameAttribute : Attribute
{
	[Token(Token = "0x4000001")]
	[FieldOffset(Offset = "0x10")]
	private string jsonName;

	[Token(Token = "0x17000001")]
	public string Name
	{
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x17A53B4", Offset = "0x17A53B4", VA = "0x17A53B4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x17A53BC", Offset = "0x17A53BC", VA = "0x17A53BC")]
	public static string GetJsonName(object value)
	{
		return null;
	}
}
