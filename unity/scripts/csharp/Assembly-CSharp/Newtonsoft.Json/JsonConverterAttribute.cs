using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json;

[Token(Token = "0x20008DB")]
[AttributeAttribute(Name = "AttributeUsageAttribute", RVA = "0x855E28", Offset = "0x855E28")]
public sealed class JsonConverterAttribute : Attribute
{
	[Token(Token = "0x4002C7F")]
	[FieldOffset(Offset = "0x10")]
	private readonly Type _converterType;

	[Token(Token = "0x17000662")]
	public Type ConverterType
	{
		[Token(Token = "0x600362B")]
		[Address(RVA = "0xE88E3C", Offset = "0xE88E3C", VA = "0xE88E3C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600362A")]
	[Address(RVA = "0xE88D9C", Offset = "0xE88D9C", VA = "0xE88D9C")]
	public JsonConverterAttribute(Type converterType)
	{
	}

	[Token(Token = "0x600362C")]
	[Address(RVA = "0xE88E44", Offset = "0xE88E44", VA = "0xE88E44")]
	internal static JsonConverter CreateJsonConverterInstance(Type converterType)
	{
		return null;
	}
}
