using System.Collections.Generic;
using System.IO;
using Il2CppDummyDll;

namespace RestSharp.Extensions.MonoHttp;

[Token(Token = "0x2000027")]
internal class HttpEncoder
{
	[Token(Token = "0x40000C6")]
	[FieldOffset(Offset = "0x0")]
	private static readonly char[] hexChars;

	[Token(Token = "0x40000C7")]
	[FieldOffset(Offset = "0x8")]
	private static readonly object entitiesLock;

	[Token(Token = "0x40000C8")]
	[FieldOffset(Offset = "0x10")]
	private static SortedDictionary<string, char> entities;

	[Token(Token = "0x40000C9")]
	[FieldOffset(Offset = "0x18")]
	private static readonly HttpEncoder defaultEncoder;

	[Token(Token = "0x40000CA")]
	[FieldOffset(Offset = "0x20")]
	private static readonly HttpEncoder currentEncoder;

	[Token(Token = "0x170000B7")]
	private static IDictionary<string, char> Entities
	{
		[Token(Token = "0x600018F")]
		[Address(RVA = "0x173C6F8", Offset = "0x173C6F8", VA = "0x173C6F8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000190")]
	[Address(RVA = "0x1740400", Offset = "0x1740400", VA = "0x1740400")]
	static HttpEncoder()
	{
	}

	[Token(Token = "0x6000191")]
	[Address(RVA = "0x17404D0", Offset = "0x17404D0", VA = "0x17404D0")]
	internal static byte[] UrlEncodeToBytes(byte[] bytes, int offset, int count)
	{
		return null;
	}

	[Token(Token = "0x6000192")]
	[Address(RVA = "0x1740A64", Offset = "0x1740A64", VA = "0x1740A64")]
	internal static string HtmlDecode(string s)
	{
		return null;
	}

	[Token(Token = "0x6000193")]
	[Address(RVA = "0x1741384", Offset = "0x1741384", VA = "0x1741384")]
	internal static int FromHex(char c)
	{
		return default;
	}

	[Token(Token = "0x6000194")]
	[Address(RVA = "0x1741318", Offset = "0x1741318", VA = "0x1741318")]
	internal static bool IsHexDigit(char c)
	{
		return default;
	}

	[Token(Token = "0x6000195")]
	[Address(RVA = "0x1741404", Offset = "0x1741404", VA = "0x1741404")]
	internal static bool NotEncoded(char c)
	{
		return default;
	}

	[Token(Token = "0x6000196")]
	[Address(RVA = "0x17406B8", Offset = "0x17406B8", VA = "0x17406B8")]
	internal static void UrlEncodeChar(char c, Stream result, bool isUnicode)
	{
	}

	[Token(Token = "0x6000197")]
	[Address(RVA = "0x173C828", Offset = "0x173C828", VA = "0x173C828")]
	private static void InitEntities()
	{
	}

	[Token(Token = "0x6000198")]
	[Address(RVA = "0x17404C8", Offset = "0x17404C8", VA = "0x17404C8")]
	public HttpEncoder()
	{
	}
}
