using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x2000507")]
public interface IEncryptionMethod
{
	[Token(Token = "0x6001F2B")]
	string Encode(string data, [Optional] string parameters);

	[Token(Token = "0x6001F2C")]
	string Decode(string data, [Optional] string parameters);
}
