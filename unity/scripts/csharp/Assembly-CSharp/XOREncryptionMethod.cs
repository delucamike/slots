using System.Runtime.InteropServices;
using System.Text;
using Il2CppDummyDll;

[Token(Token = "0x200050A")]
public class XOREncryptionMethod : IEncryptionMethod
{
	[Token(Token = "0x4001E35")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private byte[] _outputBytes;

	[Token(Token = "0x4001E36")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private StringBuilder _outputString;

	[Token(Token = "0x6001F36")]
	[Address(RVA = "0x17683AC", Offset = "0x17683AC", VA = "0x17683AC")]
	public XOREncryptionMethod()
	{
	}

	[Token(Token = "0x6001F37")]
	[Address(RVA = "0x1768438", Offset = "0x1768438", VA = "0x1768438", Slot = "4")]
	public string Encode(string data, [Optional] string parameters)
	{
		return null;
	}

	[Token(Token = "0x6001F38")]
	[Address(RVA = "0x17685E8", Offset = "0x17685E8", VA = "0x17685E8", Slot = "5")]
	public string Decode(string data, [Optional] string parameters)
	{
		return null;
	}

	[Token(Token = "0x6001F39")]
	[Address(RVA = "0x1768448", Offset = "0x1768448", VA = "0x1768448")]
	private string XOR(string key, string inputString)
	{
		return null;
	}

	[Token(Token = "0x6001F3A")]
	[Address(RVA = "0x1768674", Offset = "0x1768674", VA = "0x1768674")]
	private string XOR(string key, byte[] inputString)
	{
		return null;
	}
}
