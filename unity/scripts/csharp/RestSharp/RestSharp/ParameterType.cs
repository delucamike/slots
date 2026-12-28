using Il2CppDummyDll;

namespace RestSharp;

[Token(Token = "0x2000008")]
public enum ParameterType
{
	[Token(Token = "0x4000045")]
	Cookie,
	[Token(Token = "0x4000046")]
	GetOrPost,
	[Token(Token = "0x4000047")]
	UrlSegment,
	[Token(Token = "0x4000048")]
	HttpHeader,
	[Token(Token = "0x4000049")]
	RequestBody,
	[Token(Token = "0x400004A")]
	QueryString
}
