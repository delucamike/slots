using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000957")]
internal static class EnumUtils
{
	[Token(Token = "0x4002E95")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A358", Offset = "0x85A358")]
	private static Func<FieldInfo, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002E96")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A368", Offset = "0x85A368")]
	private static Func<FieldInfo, bool> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x6003C7B")]
	public static T Parse<T>(string enumMemberName) where T : struct
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003C7C")]
	public static T Parse<T>(string enumMemberName, bool ignoreCase) where T : struct
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x6003C7D")]
	public static bool TryParse<T>(string enumMemberName, bool ignoreCase, out T value) where T : struct
	{
		return default;
	}

	[Token(Token = "0x6003C7E")]
	public static IList<T> GetFlagsValues<T>(T value) where T : struct
	{
		return null;
	}

	[Token(Token = "0x6003C7F")]
	public static EnumValues<ulong> GetNamesAndValues<T>() where T : struct
	{
		return null;
	}

	[Token(Token = "0x6003C80")]
	public static EnumValues<TUnderlyingType> GetNamesAndValues<TEnum, TUnderlyingType>() where TEnum : struct where TUnderlyingType : struct
	{
		return null;
	}

	[Token(Token = "0x6003C81")]
	public static EnumValues<TUnderlyingType> GetNamesAndValues<TUnderlyingType>(Type enumType) where TUnderlyingType : struct
	{
		return null;
	}

	[Token(Token = "0x6003C82")]
	public static IList<T> GetValues<T>()
	{
		return null;
	}

	[Token(Token = "0x6003C83")]
	[Address(RVA = "0xBC1AE4", Offset = "0xBC1AE4", VA = "0xBC1AE4")]
	public static IList<object> GetValues(Type enumType)
	{
		return null;
	}

	[Token(Token = "0x6003C84")]
	public static IList<string> GetNames<T>()
	{
		return null;
	}

	[Token(Token = "0x6003C85")]
	[Address(RVA = "0xBC1F10", Offset = "0xBC1F10", VA = "0xBC1F10")]
	public static IList<string> GetNames(Type enumType)
	{
		return null;
	}

	[Token(Token = "0x6003C86")]
	public static TEnumType GetMaximumValue<TEnumType>(Type enumType) where TEnumType : IConvertible, IComparable<TEnumType>
	{
		//IL_0002: Expected VT, but got Obj
		return (TEnumType)null;
	}

	[Token(Token = "0x6003C87")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A378", Offset = "0x85A378")]
	private static bool _003CGetFlagsValues_00601_003Em__0<T>(EnumValue<ulong> v) where T : struct
	{
		return default;
	}

	[Token(Token = "0x6003C88")]
	[Address(RVA = "0xBC232C", Offset = "0xBC232C", VA = "0xBC232C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A388", Offset = "0x85A388")]
	private static bool _003CGetValues_003Em__1(FieldInfo field)
	{
		return default;
	}

	[Token(Token = "0x6003C89")]
	[Address(RVA = "0xBC2358", Offset = "0xBC2358", VA = "0xBC2358")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A398", Offset = "0x85A398")]
	private static bool _003CGetNames_003Em__2(FieldInfo field)
	{
		return default;
	}
}
