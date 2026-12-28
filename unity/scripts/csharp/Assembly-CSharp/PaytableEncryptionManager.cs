using Il2CppDummyDll;

[Token(Token = "0x2000509")]
public class PaytableEncryptionManager
{
	[Token(Token = "0x4001E32")]
	[FieldOffset(Offset = "0x0")]
	private static PaytableEncryptionManager _sInstance;

	[Token(Token = "0x4001E33")]
	[FieldOffset(Offset = "0x10")]
	private IEncryptionMethod _currentEncryptionMethod;

	[Token(Token = "0x4001E34")]
	[FieldOffset(Offset = "0x18")]
	private string _name;

	[Token(Token = "0x170002BE")]
	public static PaytableEncryptionManager Instance
	{
		[Token(Token = "0x6001F31")]
		[Address(RVA = "0x186CD88", Offset = "0x186CD88", VA = "0x186CD88")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001F30")]
	[Address(RVA = "0x186D674", Offset = "0x186D674", VA = "0x186D674")]
	public PaytableEncryptionManager()
	{
	}

	[Token(Token = "0x6001F32")]
	[Address(RVA = "0x186D67C", Offset = "0x186D67C", VA = "0x186D67C")]
	private IEncryptionMethod GetEncryptionMethod()
	{
		return null;
	}

	[Token(Token = "0x6001F33")]
	[Address(RVA = "0x186D6E8", Offset = "0x186D6E8", VA = "0x186D6E8")]
	public string GetName()
	{
		return null;
	}

	[Token(Token = "0x6001F34")]
	[Address(RVA = "0x186D798", Offset = "0x186D798", VA = "0x186D798")]
	public string Encode(string data, string parameters)
	{
		return null;
	}

	[Token(Token = "0x6001F35")]
	[Address(RVA = "0x186CE08", Offset = "0x186CE08", VA = "0x186CE08")]
	public string Decode(string data, string parameters)
	{
		return null;
	}
}
