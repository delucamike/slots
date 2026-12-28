using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000969")]
internal static class ValidationUtils
{
	[Token(Token = "0x4002EAB")]
	public const string EmailAddressRegex = "^([a-zA-Z0-9_'+*$%\\^&!\\.\\-])+\\@(([a-zA-Z0-9\\-])+\\.)+([a-zA-Z0-9:]{2,4})+$";

	[Token(Token = "0x4002EAC")]
	public const string CurrencyRegex = "(^\\$?(?!0,?\\d)\\d{1,3}(,?\\d{3})*(\\.\\d\\d)?)$";

	[Token(Token = "0x4002EAD")]
	public const string DateRegex = "^(((0?[1-9]|[12]\\d|3[01])[\\.\\-\\/](0?[13578]|1[02])[\\.\\-\\/]((1[6-9]|[2-9]\\d)?\\d{2}|\\d))|((0?[1-9]|[12]\\d|30)[\\.\\-\\/](0?[13456789]|1[012])[\\.\\-\\/]((1[6-9]|[2-9]\\d)?\\d{2}|\\d))|((0?[1-9]|1\\d|2[0-8])[\\.\\-\\/]0?2[\\.\\-\\/]((1[6-9]|[2-9]\\d)?\\d{2}|\\d))|(29[\\.\\-\\/]0?2[\\.\\-\\/]((1[6-9]|[2-9]\\d)?(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|00|[048])))$";

	[Token(Token = "0x4002EAE")]
	public const string NumericRegex = "\\d*";

	[Token(Token = "0x6003D3A")]
	[Address(RVA = "0xBC7710", Offset = "0xBC7710", VA = "0xBC7710")]
	public static void ArgumentNotNullOrEmpty(string value, string parameterName)
	{
	}

	[Token(Token = "0x6003D3B")]
	[Address(RVA = "0xBC789C", Offset = "0xBC789C", VA = "0xBC789C")]
	public static void ArgumentNotNullOrEmptyOrWhitespace(string value, string parameterName)
	{
	}

	[Token(Token = "0x6003D3C")]
	[Address(RVA = "0xBC79F4", Offset = "0xBC79F4", VA = "0xBC79F4")]
	public static void ArgumentTypeIsEnum(Type enumType, string parameterName)
	{
	}

	[Token(Token = "0x6003D3D")]
	public static void ArgumentNotNullOrEmpty<T>(ICollection<T> collection, string parameterName)
	{
	}

	[Token(Token = "0x6003D3E")]
	public static void ArgumentNotNullOrEmpty<T>(ICollection<T> collection, string parameterName, string message)
	{
	}

	[Token(Token = "0x6003D3F")]
	[Address(RVA = "0xBC7B64", Offset = "0xBC7B64", VA = "0xBC7B64")]
	public static void ArgumentNotNullOrEmpty(ICollection collection, string parameterName)
	{
	}

	[Token(Token = "0x6003D40")]
	[Address(RVA = "0xBC7C6C", Offset = "0xBC7C6C", VA = "0xBC7C6C")]
	public static void ArgumentNotNullOrEmpty(ICollection collection, string parameterName, string message)
	{
	}

	[Token(Token = "0x6003D41")]
	[Address(RVA = "0xBA9308", Offset = "0xBA9308", VA = "0xBA9308")]
	public static void ArgumentNotNull(object value, string parameterName)
	{
	}

	[Token(Token = "0x6003D42")]
	[Address(RVA = "0xBC7DA0", Offset = "0xBC7DA0", VA = "0xBC7DA0")]
	public static void ArgumentNotNegative(int value, string parameterName)
	{
	}

	[Token(Token = "0x6003D43")]
	[Address(RVA = "0xBC7E40", Offset = "0xBC7E40", VA = "0xBC7E40")]
	public static void ArgumentNotNegative(int value, string parameterName, string message)
	{
	}

	[Token(Token = "0x6003D44")]
	[Address(RVA = "0xBC7EDC", Offset = "0xBC7EDC", VA = "0xBC7EDC")]
	public static void ArgumentNotZero(int value, string parameterName)
	{
	}

	[Token(Token = "0x6003D45")]
	[Address(RVA = "0xBC7F78", Offset = "0xBC7F78", VA = "0xBC7F78")]
	public static void ArgumentNotZero(int value, string parameterName, string message)
	{
	}

	[Token(Token = "0x6003D46")]
	public static void ArgumentIsPositive<T>(T value, string parameterName) where T : struct, IComparable<T>
	{
	}

	[Token(Token = "0x6003D47")]
	[Address(RVA = "0xBC8010", Offset = "0xBC8010", VA = "0xBC8010")]
	public static void ArgumentIsPositive(int value, string parameterName, string message)
	{
	}

	[Token(Token = "0x6003D48")]
	[Address(RVA = "0xBC80AC", Offset = "0xBC80AC", VA = "0xBC80AC")]
	public static void ObjectNotDisposed(bool disposed, Type objectType)
	{
	}

	[Token(Token = "0x6003D49")]
	[Address(RVA = "0xBC5320", Offset = "0xBC5320", VA = "0xBC5320")]
	public static void ArgumentConditionTrue(bool condition, string parameterName, string message)
	{
	}
}
