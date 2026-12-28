using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008D1")]
internal interface IXmlElement : IXmlNode
{
	[Token(Token = "0x60035AB")]
	void SetAttributeNode(IXmlNode attribute);

	[Token(Token = "0x60035AC")]
	string GetPrefixOfNamespace(string namespaceURI);
}
