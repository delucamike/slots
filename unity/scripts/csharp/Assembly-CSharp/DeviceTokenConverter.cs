using Il2CppDummyDll;

[Token(Token = "0x2000615")]
public static class DeviceTokenConverter
{
	[Token(Token = "0x2000616")]
	public enum Mode
	{
		[Token(Token = "0x400238F")]
		UTF7,
		[Token(Token = "0x4002390")]
		UTF8,
		[Token(Token = "0x4002391")]
		UTF32,
		[Token(Token = "0x4002392")]
		Unicode,
		[Token(Token = "0x4002393")]
		ASCII,
		[Token(Token = "0x4002394")]
		Hexadecimal
	}

	[Token(Token = "0x6002319")]
	[Address(RVA = "0x92B19C", Offset = "0x92B19C", VA = "0x92B19C")]
	public static string Convert(byte[] token, Mode convertMode = Mode.Hexadecimal)
	{
		return null;
	}

	[Token(Token = "0x600231A")]
	[Address(RVA = "0x92B49C", Offset = "0x92B49C", VA = "0x92B49C")]
	public static byte[] Convert(string token)
	{
		return null;
	}

	[Token(Token = "0x600231B")]
	[Address(RVA = "0x92B370", Offset = "0x92B370", VA = "0x92B370")]
	private static string ConvertToHexString(byte[] token)
	{
		return null;
	}

	[Token(Token = "0x600231C")]
	[Address(RVA = "0x92B4A0", Offset = "0x92B4A0", VA = "0x92B4A0")]
	private static byte[] ConvertToByteArray(string token)
	{
		return null;
	}

	[Token(Token = "0x600231D")]
	[Address(RVA = "0x92B694", Offset = "0x92B694", VA = "0x92B694")]
	private static void ByteToHexString(byte b, ref char[] buffer)
	{
	}

	[Token(Token = "0x600231E")]
	[Address(RVA = "0x92B720", Offset = "0x92B720", VA = "0x92B720")]
	private static void HexStringToByte(char[] buffer, ref byte b)
	{
	}

	[Token(Token = "0x600231F")]
	[Address(RVA = "0x92B7E8", Offset = "0x92B7E8", VA = "0x92B7E8")]
	private static char HexValueToString(byte value)
	{
		return default;
	}

	[Token(Token = "0x6002320")]
	[Address(RVA = "0x92B89C", Offset = "0x92B89C", VA = "0x92B89C")]
	private static int HexCharToInt(char value)
	{
		return default;
	}
}
