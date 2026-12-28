using System.Collections.Specialized;
using Il2CppDummyDll;

namespace DDI.Networking;

[Token(Token = "0x20007E6")]
public class HttpHelperResponse
{
	[Token(Token = "0x400286A")]
	[FieldOffset(Offset = "0x10")]
	public string ContentType;

	[Token(Token = "0x400286B")]
	[FieldOffset(Offset = "0x18")]
	public string RawResult;

	[Token(Token = "0x400286C")]
	[FieldOffset(Offset = "0x20")]
	public short StatusCode;

	[Token(Token = "0x400286D")]
	[FieldOffset(Offset = "0x22")]
	public bool Success;

	[Token(Token = "0x400286E")]
	[FieldOffset(Offset = "0x28")]
	public NameValueCollection Headers;

	[Token(Token = "0x6002CE6")]
	[Address(RVA = "0x9589D0", Offset = "0x9589D0", VA = "0x9589D0")]
	public HttpHelperResponse()
	{
	}
}
[Token(Token = "0x20007E7")]
public class HttpHelperResponse<T> : HttpHelperResponse
{
	[Token(Token = "0x400286F")]
	[FieldOffset(Offset = "0x0")]
	public T Result;

	[Token(Token = "0x6002CE7")]
	public HttpHelperResponse()
	{
	}

	[Token(Token = "0x6002CE8")]
	public HttpHelperResponse(HttpHelperResponse response)
	{
	}
}
