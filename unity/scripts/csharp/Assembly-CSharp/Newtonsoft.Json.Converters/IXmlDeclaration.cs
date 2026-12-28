using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008D0")]
internal interface IXmlDeclaration : IXmlNode
{
	[Token(Token = "0x1700064B")]
	string Version
	{
		[Token(Token = "0x60035A6")]
		get;
	}

	[Token(Token = "0x1700064C")]
	string Encoding
	{
		[Token(Token = "0x60035A7")]
		get;
		[Token(Token = "0x60035A8")]
		set;
	}

	[Token(Token = "0x1700064D")]
	string Standalone
	{
		[Token(Token = "0x60035A9")]
		get;
		[Token(Token = "0x60035AA")]
		set;
	}
}
