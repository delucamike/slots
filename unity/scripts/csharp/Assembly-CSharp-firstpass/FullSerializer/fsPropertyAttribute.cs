using System;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000036")]
[AttributeAttribute(Name = "AttributeUsageAttribute", RVA = "0x817620", Offset = "0x817620")]
public sealed class fsPropertyAttribute : Attribute
{
	[Token(Token = "0x4000048")]
	[FieldOffset(Offset = "0x10")]
	public string Name;

	[Token(Token = "0x4000049")]
	[FieldOffset(Offset = "0x18")]
	public Type Converter;

	[Token(Token = "0x6000119")]
	[Address(RVA = "0xD28584", Offset = "0xD28584", VA = "0xD28584")]
	public fsPropertyAttribute()
	{
	}

	[Token(Token = "0x600011A")]
	[Address(RVA = "0xD28600", Offset = "0xD28600", VA = "0xD28600")]
	public fsPropertyAttribute(string name)
	{
	}
}
