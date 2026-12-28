using System.Xml;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008CC")]
internal class XmlElementWrapper : XmlNodeWrapper, IXmlElement, IXmlNode
{
	[Token(Token = "0x4002C5E")]
	[FieldOffset(Offset = "0x18")]
	private XmlElement _element;

	[Token(Token = "0x6003581")]
	[Address(RVA = "0xE7D344", Offset = "0xE7D344", VA = "0xE7D344")]
	public XmlElementWrapper(XmlElement element)
	{
	}

	[Token(Token = "0x6003582")]
	[Address(RVA = "0xE7D684", Offset = "0xE7D684", VA = "0xE7D684", Slot = "14")]
	public void SetAttributeNode(IXmlNode attribute)
	{
	}

	[Token(Token = "0x6003583")]
	[Address(RVA = "0xE7D7E8", Offset = "0xE7D7E8", VA = "0xE7D7E8", Slot = "15")]
	public string GetPrefixOfNamespace(string namespaceURI)
	{
		return null;
	}
}
