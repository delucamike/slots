using System.Collections;
using System.Collections.Specialized;
using System.Text;
using Il2CppDummyDll;

namespace RestSharp.Extensions.MonoHttp;

[Token(Token = "0x2000028")]
public sealed class HttpUtility
{
	[Token(Token = "0x2000029")]
	private sealed class HttpQsCollection : NameValueCollection
	{
		[Token(Token = "0x60001A5")]
		[Address(RVA = "0x1742298", Offset = "0x1742298", VA = "0x1742298", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		[Token(Token = "0x60001A6")]
		[Address(RVA = "0x174208C", Offset = "0x174208C", VA = "0x174208C")]
		public HttpQsCollection()
		{
		}
	}

	[Token(Token = "0x6000199")]
	[Address(RVA = "0x1741444", Offset = "0x1741444", VA = "0x1741444")]
	public static string UrlDecode(string str)
	{
		return null;
	}

	[Token(Token = "0x600019A")]
	[Address(RVA = "0x174173C", Offset = "0x174173C", VA = "0x174173C")]
	private static void WriteCharBytes(IList buf, char ch, Encoding e)
	{
	}

	[Token(Token = "0x600019B")]
	[Address(RVA = "0x17414B8", Offset = "0x17414B8", VA = "0x17414B8")]
	public static string UrlDecode(string s, Encoding e)
	{
		return null;
	}

	[Token(Token = "0x600019C")]
	[Address(RVA = "0x1741A48", Offset = "0x1741A48", VA = "0x1741A48")]
	private static int GetInt(byte b)
	{
		return default;
	}

	[Token(Token = "0x600019D")]
	[Address(RVA = "0x1741978", Offset = "0x1741978", VA = "0x1741978")]
	private static int GetChar(string str, int offset, int length)
	{
		return default;
	}

	[Token(Token = "0x600019E")]
	[Address(RVA = "0x1741A98", Offset = "0x1741A98", VA = "0x1741A98")]
	public static string UrlEncode(string str)
	{
		return null;
	}

	[Token(Token = "0x600019F")]
	[Address(RVA = "0x1741B0C", Offset = "0x1741B0C", VA = "0x1741B0C")]
	public static string UrlEncode(string s, Encoding enc)
	{
		return null;
	}

	[Token(Token = "0x60001A0")]
	[Address(RVA = "0x1741DB0", Offset = "0x1741DB0", VA = "0x1741DB0")]
	public static byte[] UrlEncodeToBytes(byte[] bytes, int offset, int count)
	{
		return null;
	}

	[Token(Token = "0x60001A1")]
	[Address(RVA = "0x1741E44", Offset = "0x1741E44", VA = "0x1741E44")]
	public static string HtmlDecode(string s)
	{
		return null;
	}

	[Token(Token = "0x60001A2")]
	[Address(RVA = "0x1741EA8", Offset = "0x1741EA8", VA = "0x1741EA8")]
	public static NameValueCollection ParseQueryString(string query)
	{
		return null;
	}

	[Token(Token = "0x60001A3")]
	[Address(RVA = "0x1741F1C", Offset = "0x1741F1C", VA = "0x1741F1C")]
	public static NameValueCollection ParseQueryString(string query, Encoding encoding)
	{
		return null;
	}

	[Token(Token = "0x60001A4")]
	[Address(RVA = "0x1742094", Offset = "0x1742094", VA = "0x1742094")]
	internal static void ParseQueryString(string query, Encoding encoding, NameValueCollection result)
	{
	}
}
