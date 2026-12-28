using System.Xml;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008CB")]
internal class XmlDocumentWrapper : XmlNodeWrapper, IXmlDocument, IXmlNode
{
	[Token(Token = "0x4002C5D")]
	[FieldOffset(Offset = "0x18")]
	private XmlDocument _document;

	[Token(Token = "0x1700063C")]
	public IXmlElement DocumentElement
	{
		[Token(Token = "0x6003580")]
		[Address(RVA = "0xE7D5E0", Offset = "0xE7D5E0", VA = "0xE7D5E0", Slot = "25")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6003574")]
	[Address(RVA = "0xE7CE20", Offset = "0xE7CE20", VA = "0xE7CE20")]
	public XmlDocumentWrapper(XmlDocument document)
	{
	}

	[Token(Token = "0x6003575")]
	[Address(RVA = "0xE7CE4C", Offset = "0xE7CE4C", VA = "0xE7CE4C", Slot = "14")]
	public IXmlNode CreateComment(string data)
	{
		return null;
	}

	[Token(Token = "0x6003576")]
	[Address(RVA = "0xE7CEE8", Offset = "0xE7CEE8", VA = "0xE7CEE8", Slot = "15")]
	public IXmlNode CreateTextNode(string text)
	{
		return null;
	}

	[Token(Token = "0x6003577")]
	[Address(RVA = "0xE7CF84", Offset = "0xE7CF84", VA = "0xE7CF84", Slot = "16")]
	public IXmlNode CreateCDataSection(string data)
	{
		return null;
	}

	[Token(Token = "0x6003578")]
	[Address(RVA = "0xE7D020", Offset = "0xE7D020", VA = "0xE7D020", Slot = "17")]
	public IXmlNode CreateWhitespace(string text)
	{
		return null;
	}

	[Token(Token = "0x6003579")]
	[Address(RVA = "0xE7D0BC", Offset = "0xE7D0BC", VA = "0xE7D0BC", Slot = "18")]
	public IXmlNode CreateSignificantWhitespace(string text)
	{
		return null;
	}

	[Token(Token = "0x600357A")]
	[Address(RVA = "0xE7D158", Offset = "0xE7D158", VA = "0xE7D158", Slot = "19")]
	public IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone)
	{
		return null;
	}

	[Token(Token = "0x600357B")]
	[Address(RVA = "0xE7D20C", Offset = "0xE7D20C", VA = "0xE7D20C", Slot = "20")]
	public IXmlNode CreateProcessingInstruction(string target, string data)
	{
		return null;
	}

	[Token(Token = "0x600357C")]
	[Address(RVA = "0xE7D2B0", Offset = "0xE7D2B0", VA = "0xE7D2B0", Slot = "21")]
	public IXmlElement CreateElement(string elementName)
	{
		return null;
	}

	[Token(Token = "0x600357D")]
	[Address(RVA = "0xE7D370", Offset = "0xE7D370", VA = "0xE7D370", Slot = "22")]
	public IXmlElement CreateElement(string qualifiedName, string namespaceURI)
	{
		return null;
	}

	[Token(Token = "0x600357E")]
	[Address(RVA = "0xE7D40C", Offset = "0xE7D40C", VA = "0xE7D40C", Slot = "23")]
	public IXmlNode CreateAttribute(string name, string value)
	{
		return null;
	}

	[Token(Token = "0x600357F")]
	[Address(RVA = "0xE7D50C", Offset = "0xE7D50C", VA = "0xE7D50C", Slot = "24")]
	public IXmlNode CreateAttribute(string qualifiedName, string namespaceURI, string value)
	{
		return null;
	}
}
