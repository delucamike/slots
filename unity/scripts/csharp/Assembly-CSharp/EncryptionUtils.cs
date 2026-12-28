using System.Security.Cryptography;
using Il2CppDummyDll;

[Token(Token = "0x2000666")]
public static class EncryptionUtils
{
	[Token(Token = "0x40024CC")]
	private const string _kSalt = "tu89geji340t89u2";

	[Token(Token = "0x40024CD")]
	private const int _kSize = 256;

	[Token(Token = "0x40024CE")]
	private const int _kPassLenght = 8;

	[Token(Token = "0x60024D0")]
	[Address(RVA = "0x939330", Offset = "0x939330", VA = "0x939330")]
	public static string GeneratePassPhrase(string plainText)
	{
		return null;
	}

	[Token(Token = "0x60024D1")]
	[Address(RVA = "0x9394C0", Offset = "0x9394C0", VA = "0x9394C0")]
	public static string Encrypt(string toEncrypt, string pass)
	{
		return null;
	}

	[Token(Token = "0x60024D2")]
	[Address(RVA = "0x939920", Offset = "0x939920", VA = "0x939920")]
	public static string Decrypt(string toDecrypt, string pass)
	{
		return null;
	}

	[Token(Token = "0x60024D3")]
	[Address(RVA = "0x9397C4", Offset = "0x9397C4", VA = "0x9397C4")]
	private static ICryptoTransform CreateCryptoTransform(string pass, bool encrypt)
	{
		return null;
	}

	[Token(Token = "0x60024D4")]
	[Address(RVA = "0x939400", Offset = "0x939400", VA = "0x939400")]
	private static string ToBase64(string plainText)
	{
		return null;
	}

	[Token(Token = "0x60024D5")]
	[Address(RVA = "0x939C3C", Offset = "0x939C3C", VA = "0x939C3C")]
	private static string FromBase64(string encodedText)
	{
		return null;
	}
}
