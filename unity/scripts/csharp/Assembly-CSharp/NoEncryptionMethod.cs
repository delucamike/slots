using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x2000508")]
public class NoEncryptionMethod : IEncryptionMethod
{
	[Token(Token = "0x6001F2D")]
	[Address(RVA = "0xBC98D4", Offset = "0xBC98D4", VA = "0xBC98D4")]
	public NoEncryptionMethod()
	{
	}

	[Token(Token = "0x6001F2E")]
	[Address(RVA = "0xBC98DC", Offset = "0xBC98DC", VA = "0xBC98DC", Slot = "4")]
	public string Encode(string data, [Optional] string parameters)
	{
		return null;
	}

	[Token(Token = "0x6001F2F")]
	[Address(RVA = "0xBC98E4", Offset = "0xBC98E4", VA = "0xBC98E4", Slot = "5")]
	public string Decode(string data, [Optional] string parameters)
	{
		return null;
	}
}
