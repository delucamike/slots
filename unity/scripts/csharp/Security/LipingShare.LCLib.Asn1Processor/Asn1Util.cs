using System.IO;
using Il2CppDummyDll;

namespace LipingShare.LCLib.Asn1Processor;

[Token(Token = "0x2000014")]
internal class Asn1Util
{
	[Token(Token = "0x4000039")]
	[FieldOffset(Offset = "0x0")]
	private static char[] hexDigits;

	[Token(Token = "0x6000072")]
	[Address(RVA = "0x17B5E60", Offset = "0x17B5E60", VA = "0x17B5E60")]
	public static string FormatString(string inStr, int lineLen, int groupLen)
	{
		return null;
	}

	[Token(Token = "0x6000073")]
	[Address(RVA = "0x17B2D84", Offset = "0x17B2D84", VA = "0x17B2D84")]
	public static string GenStr(int len, char xch)
	{
		return null;
	}

	[Token(Token = "0x6000074")]
	[Address(RVA = "0x17B5A10", Offset = "0x17B5A10", VA = "0x17B5A10")]
	public static long BytesToLong(byte[] bytes)
	{
		return default;
	}

	[Token(Token = "0x6000075")]
	[Address(RVA = "0x17B5888", Offset = "0x17B5888", VA = "0x17B5888")]
	public static string BytesToString(byte[] bytes)
	{
		return null;
	}

	[Token(Token = "0x6000076")]
	[Address(RVA = "0x17B2358", Offset = "0x17B2358", VA = "0x17B2358")]
	public static string ToHexString(byte[] bytes)
	{
		return null;
	}

	[Token(Token = "0x6000077")]
	[Address(RVA = "0x17B70D4", Offset = "0x17B70D4", VA = "0x17B70D4")]
	public static int BytePrecision(ulong value)
	{
		return default;
	}

	[Token(Token = "0x6000078")]
	[Address(RVA = "0x17B325C", Offset = "0x17B325C", VA = "0x17B325C")]
	public static int DERLengthEncode(Stream xdata, ulong length)
	{
		return default;
	}

	[Token(Token = "0x6000079")]
	[Address(RVA = "0x17B6944", Offset = "0x17B6944", VA = "0x17B6944")]
	public static long DerLengthDecode(Stream bt, ref bool isIndefiniteLength)
	{
		return default;
	}

	[Token(Token = "0x600007A")]
	[Address(RVA = "0x17B36D0", Offset = "0x17B36D0", VA = "0x17B36D0")]
	public static string GetTagName(byte tag)
	{
		return null;
	}
}
