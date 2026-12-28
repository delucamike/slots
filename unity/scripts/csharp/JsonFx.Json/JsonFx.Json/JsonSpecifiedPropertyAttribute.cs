using System;
using System.Reflection;
using Il2CppDummyDll;

namespace JsonFx.Json;

[Token(Token = "0x200000A")]
[AttributeAttribute(Name = "AttributeUsageAttribute", RVA = "0x8107A8", Offset = "0x8107A8")]
public class JsonSpecifiedPropertyAttribute : Attribute
{
	[Token(Token = "0x400000A")]
	[FieldOffset(Offset = "0x10")]
	private string specifiedProperty;

	[Token(Token = "0x17000003")]
	public string SpecifiedProperty
	{
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x17A8360", Offset = "0x17A8360", VA = "0x17A8360")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x17A8368", Offset = "0x17A8368", VA = "0x17A8368")]
	public static string GetJsonSpecifiedProperty(MemberInfo memberInfo)
	{
		return null;
	}
}
