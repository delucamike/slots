using System;
using System.Collections.Generic;
using System.IO;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000966")]
internal static class StringUtils
{
	[Token(Token = "0x2000967")]
	private delegate void ActionLine(TextWriter textWriter, string line);

	[Token(Token = "0x4002EA3")]
	public const string CarriageReturnLineFeed = "\r\n";

	[Token(Token = "0x4002EA4")]
	public const string Empty = "";

	[Token(Token = "0x4002EA5")]
	public const char CarriageReturn = '\r';

	[Token(Token = "0x4002EA6")]
	public const char LineFeed = '\n';

	[Token(Token = "0x4002EA7")]
	public const char Tab = '\t';

	[Token(Token = "0x6003D1E")]
	[Address(RVA = "0xBA7860", Offset = "0xBA7860", VA = "0xBA7860")]
	public static string FormatWith(this string format, IFormatProvider provider, params object[] args)
	{
		return null;
	}

	[Token(Token = "0x6003D1F")]
	[Address(RVA = "0xBC6068", Offset = "0xBC6068", VA = "0xBC6068")]
	public static bool ContainsWhiteSpace(string s)
	{
		return default;
	}

	[Token(Token = "0x6003D20")]
	[Address(RVA = "0xBC616C", Offset = "0xBC616C", VA = "0xBC616C")]
	public static bool IsWhiteSpace(string s)
	{
		return default;
	}

	[Token(Token = "0x6003D21")]
	[Address(RVA = "0xBC6284", Offset = "0xBC6284", VA = "0xBC6284")]
	public static string EnsureEndsWith(string target, string value)
	{
		return null;
	}

	[Token(Token = "0x6003D22")]
	[Address(RVA = "0xBC64C0", Offset = "0xBC64C0", VA = "0xBC64C0")]
	public static bool IsNullOrEmptyOrWhiteSpace(string s)
	{
		return default;
	}

	[Token(Token = "0x6003D23")]
	[Address(RVA = "0xBC654C", Offset = "0xBC654C", VA = "0xBC654C")]
	public static void IfNotNullOrEmpty(string value, Action<string> action)
	{
	}

	[Token(Token = "0x6003D24")]
	[Address(RVA = "0xBC6554", Offset = "0xBC6554", VA = "0xBC6554")]
	private static void IfNotNullOrEmpty(string value, Action<string> trueAction, Action<string> falseAction)
	{
	}

	[Token(Token = "0x6003D25")]
	[Address(RVA = "0xBC661C", Offset = "0xBC661C", VA = "0xBC661C")]
	public static string Indent(string s, int indentation)
	{
		return null;
	}

	[Token(Token = "0x6003D26")]
	[Address(RVA = "0xBC6624", Offset = "0xBC6624", VA = "0xBC6624")]
	public static string Indent(string s, int indentation, char indentChar)
	{
		return null;
	}

	[Token(Token = "0x6003D27")]
	[Address(RVA = "0xBC680C", Offset = "0xBC680C", VA = "0xBC680C")]
	private static void ActionTextReaderLine(TextReader textReader, TextWriter textWriter, ActionLine lineAction)
	{
	}

	[Token(Token = "0x6003D28")]
	[Address(RVA = "0xBC6C78", Offset = "0xBC6C78", VA = "0xBC6C78")]
	public static string NumberLines(string s)
	{
		return null;
	}

	[Token(Token = "0x6003D29")]
	[Address(RVA = "0xBC6DF8", Offset = "0xBC6DF8", VA = "0xBC6DF8")]
	public static string NullEmptyString(string s)
	{
		return null;
	}

	[Token(Token = "0x6003D2A")]
	[Address(RVA = "0xBC6E70", Offset = "0xBC6E70", VA = "0xBC6E70")]
	public static string ReplaceNewLines(string s, string replacement)
	{
		return null;
	}

	[Token(Token = "0x6003D2B")]
	[Address(RVA = "0xBC6F7C", Offset = "0xBC6F7C", VA = "0xBC6F7C")]
	public static string Truncate(string s, int maximumLength)
	{
		return null;
	}

	[Token(Token = "0x6003D2C")]
	[Address(RVA = "0xBC6FDC", Offset = "0xBC6FDC", VA = "0xBC6FDC")]
	public static string Truncate(string s, int maximumLength, string suffix)
	{
		return null;
	}

	[Token(Token = "0x6003D2D")]
	[Address(RVA = "0xBC2A74", Offset = "0xBC2A74", VA = "0xBC2A74")]
	public static StringWriter CreateStringWriter(int capacity)
	{
		return null;
	}

	[Token(Token = "0x6003D2E")]
	[Address(RVA = "0xBC29F0", Offset = "0xBC29F0", VA = "0xBC29F0")]
	public static int? GetLength(string value)
	{
		return null;
	}

	[Token(Token = "0x6003D2F")]
	[Address(RVA = "0xBC26DC", Offset = "0xBC26DC", VA = "0xBC26DC")]
	public static string ToCharAsUnicode(char c)
	{
		return null;
	}

	[Token(Token = "0x6003D30")]
	[Address(RVA = "0xBC7188", Offset = "0xBC7188", VA = "0xBC7188")]
	public static void WriteCharAsUnicode(TextWriter writer, char c)
	{
	}

	[Token(Token = "0x6003D31")]
	public static TSource ForgivingCaseSensitiveFind<TSource>(this IEnumerable<TSource> source, Func<TSource, string> valueSelector, string testValue)
	{
		//IL_0002: Expected VT, but got Obj
		return (TSource)null;
	}

	[Token(Token = "0x6003D32")]
	[Address(RVA = "0xBC730C", Offset = "0xBC730C", VA = "0xBC730C")]
	public static string ToCamelCase(string s)
	{
		return null;
	}
}
