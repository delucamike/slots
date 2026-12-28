using System.IO;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000032")]
public static class fsJsonPrinter
{
	[Token(Token = "0x6000107")]
	[Address(RVA = "0xD25328", Offset = "0xD25328", VA = "0xD25328")]
	private static void InsertSpacing(TextWriter stream, int count)
	{
	}

	[Token(Token = "0x6000108")]
	[Address(RVA = "0xD253AC", Offset = "0xD253AC", VA = "0xD253AC")]
	private static string EscapeString(string str)
	{
		return null;
	}

	[Token(Token = "0x6000109")]
	[Address(RVA = "0xD2575C", Offset = "0xD2575C", VA = "0xD2575C")]
	private static void BuildCompressedString(fsData data, TextWriter stream)
	{
	}

	[Token(Token = "0x600010A")]
	[Address(RVA = "0xD25DD8", Offset = "0xD25DD8", VA = "0xD25DD8")]
	private static void BuildPrettyString(fsData data, TextWriter stream, int depth)
	{
	}

	[Token(Token = "0x600010B")]
	[Address(RVA = "0xD26404", Offset = "0xD26404", VA = "0xD26404")]
	public static void PrettyJson(fsData data, TextWriter outputStream)
	{
	}

	[Token(Token = "0x600010C")]
	[Address(RVA = "0xD2640C", Offset = "0xD2640C", VA = "0xD2640C")]
	public static string PrettyJson(fsData data)
	{
		return null;
	}

	[Token(Token = "0x600010D")]
	[Address(RVA = "0xD26564", Offset = "0xD26564", VA = "0xD26564")]
	public static void CompressedJson(fsData data, StreamWriter outputStream)
	{
	}

	[Token(Token = "0x600010E")]
	[Address(RVA = "0xD223AC", Offset = "0xD223AC", VA = "0xD223AC")]
	public static string CompressedJson(fsData data)
	{
		return null;
	}

	[Token(Token = "0x600010F")]
	[Address(RVA = "0xD25C1C", Offset = "0xD25C1C", VA = "0xD25C1C")]
	private static string ConvertDoubleToString(double d)
	{
		return null;
	}
}
