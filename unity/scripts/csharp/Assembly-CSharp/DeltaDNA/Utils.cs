using System.Collections;
using System.Collections.Generic;
using System.IO;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x2000818")]
public static class Utils
{
	[Token(Token = "0x6002FA2")]
	public static Dictionary<K, V> HashtableToDictionary<K, V>(Hashtable table)
	{
		return null;
	}

	[Token(Token = "0x6002FA3")]
	public static Dictionary<K, V> HashtableToDictionary<K, V>(Dictionary<K, V> dictionary)
	{
		return null;
	}

	[Token(Token = "0x6002FA4")]
	[Address(RVA = "0x91CBB0", Offset = "0x91CBB0", VA = "0x91CBB0")]
	public static byte[] ComputeMD5Hash(byte[] buffer)
	{
		return null;
	}

	[Token(Token = "0x6002FA5")]
	[Address(RVA = "0x91CC20", Offset = "0x91CC20", VA = "0x91CC20")]
	public static bool IsDirectoryWritable(string path)
	{
		return default;
	}

	[Token(Token = "0x6002FA6")]
	[Address(RVA = "0x91CF4C", Offset = "0x91CF4C", VA = "0x91CF4C")]
	public static bool FileExists(string path)
	{
		return default;
	}

	[Token(Token = "0x6002FA7")]
	[Address(RVA = "0x91CDC8", Offset = "0x91CDC8", VA = "0x91CDC8")]
	public static bool DirectoryExists(string path)
	{
		return default;
	}

	[Token(Token = "0x6002FA8")]
	[Address(RVA = "0x91CE8C", Offset = "0x91CE8C", VA = "0x91CE8C")]
	public static void CreateDirectory(string path)
	{
	}

	[Token(Token = "0x6002FA9")]
	[Address(RVA = "0x91D010", Offset = "0x91D010", VA = "0x91D010")]
	public static Stream CreateStream(string path)
	{
		return null;
	}

	[Token(Token = "0x6002FAA")]
	[Address(RVA = "0x91D178", Offset = "0x91D178", VA = "0x91D178")]
	public static Stream OpenStream(string path)
	{
		return null;
	}

	[Token(Token = "0x6002FAB")]
	[Address(RVA = "0x91D2E0", Offset = "0x91D2E0", VA = "0x91D2E0")]
	public static string FixURL(string url)
	{
		return null;
	}

	[Token(Token = "0x6002FAC")]
	public static T GetOrDefault<T, K>(this IDictionary<K, object> dict, K key, T def)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}
}
