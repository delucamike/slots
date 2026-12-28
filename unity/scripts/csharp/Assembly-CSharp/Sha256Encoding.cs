using Il2CppDummyDll;

[Token(Token = "0x200066D")]
public class Sha256Encoding
{
	[Token(Token = "0x60024FA")]
	[Address(RVA = "0x97F040", Offset = "0x97F040", VA = "0x97F040")]
	public Sha256Encoding()
	{
	}

	[Token(Token = "0x60024FB")]
	[Address(RVA = "0x97F048", Offset = "0x97F048", VA = "0x97F048")]
	public static string EncodeToSha256ToString(string input)
	{
		return null;
	}

	[Token(Token = "0x60024FC")]
	[Address(RVA = "0x97F22C", Offset = "0x97F22C", VA = "0x97F22C")]
	public static byte[] EncodeToSha256ToByte(string input)
	{
		return null;
	}

	[Token(Token = "0x60024FD")]
	[Address(RVA = "0x97F32C", Offset = "0x97F32C", VA = "0x97F32C")]
	public static string ByteArrayToStringUsingUT8(byte[] inputArray)
	{
		return null;
	}

	[Token(Token = "0x60024FE")]
	[Address(RVA = "0x97F3B8", Offset = "0x97F3B8", VA = "0x97F3B8")]
	public static byte[] StringToByteArrayUsingUT8(string inputString)
	{
		return null;
	}

	[Token(Token = "0x60024FF")]
	[Address(RVA = "0x97F440", Offset = "0x97F440", VA = "0x97F440")]
	public static bool CompareByteArrays(byte[] lValue, byte[] rValue)
	{
		return default;
	}

	[Token(Token = "0x6002500")]
	[Address(RVA = "0x97F500", Offset = "0x97F500", VA = "0x97F500")]
	public static byte[] HashHMAC256(string key, string message)
	{
		return null;
	}

	[Token(Token = "0x6002501")]
	[Address(RVA = "0x97F628", Offset = "0x97F628", VA = "0x97F628")]
	public static string HashHMACHex(string keyHex, string message)
	{
		return null;
	}

	[Token(Token = "0x6002502")]
	[Address(RVA = "0x97F85C", Offset = "0x97F85C", VA = "0x97F85C")]
	public static string HashSHAHex(string innerKeyHex, string outerKeyHex, string message)
	{
		return null;
	}

	[Token(Token = "0x6002503")]
	[Address(RVA = "0x97F5A8", Offset = "0x97F5A8", VA = "0x97F5A8")]
	public static byte[] HashHMAC(byte[] key, byte[] message)
	{
		return null;
	}

	[Token(Token = "0x6002504")]
	[Address(RVA = "0x97FAB8", Offset = "0x97FAB8", VA = "0x97FAB8")]
	public static string GenerateEncodedKey(string message, string secretKey)
	{
		return null;
	}

	[Token(Token = "0x6002505")]
	[Address(RVA = "0x97FC7C", Offset = "0x97FC7C", VA = "0x97FC7C")]
	public static string GenerateEncodedKeyByte(byte[] message, string secretKey)
	{
		return null;
	}

	[Token(Token = "0x6002506")]
	[Address(RVA = "0x97F8B4", Offset = "0x97F8B4", VA = "0x97F8B4")]
	private static byte[] HashSHA(byte[] innerKey, byte[] outerKey, byte[] message)
	{
		return null;
	}

	[Token(Token = "0x6002507")]
	[Address(RVA = "0x97F534", Offset = "0x97F534", VA = "0x97F534")]
	private static byte[] StringEncode(string text)
	{
		return null;
	}

	[Token(Token = "0x6002508")]
	[Address(RVA = "0x97F780", Offset = "0x97F780", VA = "0x97F780")]
	private static string HashEncode(byte[] hash)
	{
		return null;
	}

	[Token(Token = "0x6002509")]
	[Address(RVA = "0x97F664", Offset = "0x97F664", VA = "0x97F664")]
	private static byte[] HexDecode(string hex)
	{
		return null;
	}
}
