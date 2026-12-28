using System;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000961")]
internal static class MiscellaneousUtils
{
	[Token(Token = "0x6003CBE")]
	[Address(RVA = "0xBB21B8", Offset = "0xBB21B8", VA = "0xBB21B8")]
	public static bool ValueEquals(object objA, object objB)
	{
		return default;
	}

	[Token(Token = "0x6003CBF")]
	[Address(RVA = "0xBC1958", Offset = "0xBC1958", VA = "0xBC1958")]
	public static ArgumentOutOfRangeException CreateArgumentOutOfRangeException(string paramName, object actualValue, string message)
	{
		return null;
	}

	[Token(Token = "0x6003CC0")]
	public static bool TryAction<T>(Creator<T> creator, out T output)
	{
		return default;
	}

	[Token(Token = "0x6003CC1")]
	[Address(RVA = "0xBC30D8", Offset = "0xBC30D8", VA = "0xBC30D8")]
	public static string ToString(object value)
	{
		return null;
	}

	[Token(Token = "0x6003CC2")]
	[Address(RVA = "0xBC31A0", Offset = "0xBC31A0", VA = "0xBC31A0")]
	public static byte[] HexToBytes(string hex)
	{
		return null;
	}

	[Token(Token = "0x6003CC3")]
	[Address(RVA = "0xBC3350", Offset = "0xBC3350", VA = "0xBC3350")]
	public static string BytesToHex(byte[] bytes)
	{
		return null;
	}

	[Token(Token = "0x6003CC4")]
	[Address(RVA = "0xBC3358", Offset = "0xBC3358", VA = "0xBC3358")]
	public static string BytesToHex(byte[] bytes, bool removeDashes)
	{
		return null;
	}

	[Token(Token = "0x6003CC5")]
	[Address(RVA = "0xBC343C", Offset = "0xBC343C", VA = "0xBC343C")]
	public static int ByteArrayCompare(byte[] a1, byte[] a2)
	{
		return default;
	}

	[Token(Token = "0x6003CC6")]
	[Address(RVA = "0xBC3524", Offset = "0xBC3524", VA = "0xBC3524")]
	public static string GetPrefix(string qualifiedName)
	{
		return null;
	}

	[Token(Token = "0x6003CC7")]
	[Address(RVA = "0xBC3620", Offset = "0xBC3620", VA = "0xBC3620")]
	public static string GetLocalName(string qualifiedName)
	{
		return null;
	}

	[Token(Token = "0x6003CC8")]
	[Address(RVA = "0xBC354C", Offset = "0xBC354C", VA = "0xBC354C")]
	public static void GetQualifiedNameParts(string qualifiedName, out string prefix, out string localName)
	{
	}
}
