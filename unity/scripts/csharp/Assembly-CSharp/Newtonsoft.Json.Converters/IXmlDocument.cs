using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008CF")]
internal interface IXmlDocument : IXmlNode
{
	[Token(Token = "0x1700064A")]
	IXmlElement DocumentElement
	{
		[Token(Token = "0x60035A5")]
		get;
	}

	[Token(Token = "0x600359A")]
	IXmlNode CreateComment(string text);

	[Token(Token = "0x600359B")]
	IXmlNode CreateTextNode(string text);

	[Token(Token = "0x600359C")]
	IXmlNode CreateCDataSection(string data);

	[Token(Token = "0x600359D")]
	IXmlNode CreateWhitespace(string text);

	[Token(Token = "0x600359E")]
	IXmlNode CreateSignificantWhitespace(string text);

	[Token(Token = "0x600359F")]
	IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone);

	[Token(Token = "0x60035A0")]
	IXmlNode CreateProcessingInstruction(string target, string data);

	[Token(Token = "0x60035A1")]
	IXmlElement CreateElement(string elementName);

	[Token(Token = "0x60035A2")]
	IXmlElement CreateElement(string qualifiedName, string namespaceURI);

	[Token(Token = "0x60035A3")]
	IXmlNode CreateAttribute(string name, string value);

	[Token(Token = "0x60035A4")]
	IXmlNode CreateAttribute(string qualifiedName, string namespaceURI, string value);
}
