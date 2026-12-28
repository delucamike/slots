using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Il2CppDummyDll;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008CA")]
public class StringEnumConverter : JsonConverter
{
	[Token(Token = "0x4002C5A")]
	[FieldOffset(Offset = "0x10")]
	private readonly Dictionary<Type, BidirectionalDictionary<string, string>> _enumMemberNamesPerType;

	[Token(Token = "0x4002C5C")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855A2C", Offset = "0x855A2C")]
	private static Func<EnumMemberAttribute, string> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x1700063B")]
	[field: Token(Token = "0x4002C5B")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8559F0", Offset = "0x8559F0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8559F0", Offset = "0x8559F0")]
	public bool CamelCaseText
	{
		[Token(Token = "0x600356D")]
		[Address(RVA = "0xE7C060", Offset = "0xE7C060", VA = "0xE7C060")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855A3C", Offset = "0x855A3C")]
		get
		{
			return default;
		}
		[Token(Token = "0x600356E")]
		[Address(RVA = "0xE7C068", Offset = "0xE7C068", VA = "0xE7C068")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855A4C", Offset = "0x855A4C")]
		set
		{
		}
	}

	[Token(Token = "0x600356C")]
	[Address(RVA = "0xE7BFF0", Offset = "0xE7BFF0", VA = "0xE7BFF0")]
	public StringEnumConverter()
	{
	}

	[Token(Token = "0x600356F")]
	[Address(RVA = "0xE7C074", Offset = "0xE7C074", VA = "0xE7C074", Slot = "4")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x6003570")]
	[Address(RVA = "0xE7C820", Offset = "0xE7C820", VA = "0xE7C820", Slot = "5")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x6003571")]
	[Address(RVA = "0xE7C2D0", Offset = "0xE7C2D0", VA = "0xE7C2D0")]
	private BidirectionalDictionary<string, string> GetEnumNameMap(Type t)
	{
		return null;
	}

	[Token(Token = "0x6003572")]
	[Address(RVA = "0xE7CC60", Offset = "0xE7CC60", VA = "0xE7CC60", Slot = "6")]
	public override bool CanConvert(Type objectType)
	{
		return default;
	}

	[Token(Token = "0x6003573")]
	[Address(RVA = "0xE7CCB0", Offset = "0xE7CCB0", VA = "0xE7CCB0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855A5C", Offset = "0x855A5C")]
	private static string _003CGetEnumNameMap_003Em__0(EnumMemberAttribute a)
	{
		return null;
	}
}
