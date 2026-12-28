using System.IO;
using Il2CppDummyDll;

namespace RestSharp.Extensions;

[Token(Token = "0x2000025")]
public static class MiscExtensions
{
	[Token(Token = "0x600018C")]
	[Address(RVA = "0x173C40C", Offset = "0x173C40C", VA = "0x173C40C")]
	public static byte[] ReadAsBytes(this Stream input)
	{
		return null;
	}

	[Token(Token = "0x600018D")]
	[Address(RVA = "0x173C5CC", Offset = "0x173C5CC", VA = "0x173C5CC")]
	public static string AsString(this byte[] buffer)
	{
		return null;
	}
}
