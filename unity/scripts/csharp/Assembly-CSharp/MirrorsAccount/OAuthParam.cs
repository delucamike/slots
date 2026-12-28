using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace MirrorsAccount;

[Token(Token = "0x2000627")]
public class OAuthParam
{
	[Token(Token = "0x40023B5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public string Token;

	[Token(Token = "0x40023B6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public string Uid;

	[Token(Token = "0x40023B7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public string Authorize_callback;

	[Token(Token = "0x6002353")]
	[Address(RVA = "0x18B7718", Offset = "0x18B7718", VA = "0x18B7718")]
	public OAuthParam()
	{
	}

	[Token(Token = "0x6002354")]
	[Address(RVA = "0x18B77B4", Offset = "0x18B77B4", VA = "0x18B77B4")]
	public OAuthParam(string token, string callback, [Optional] string uid)
	{
	}
}
