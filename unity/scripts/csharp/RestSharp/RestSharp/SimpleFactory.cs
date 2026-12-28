using Il2CppDummyDll;

namespace RestSharp;

[Token(Token = "0x2000013")]
public class SimpleFactory<T> : IHttpFactory where T : IHttp, new()
{
	[Token(Token = "0x60000E8")]
	public IHttp Create()
	{
		return null;
	}

	[Token(Token = "0x60000E9")]
	public SimpleFactory()
	{
	}
}
