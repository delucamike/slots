using System.Xml;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008CD")]
internal class XmlDeclarationWrapper : XmlNodeWrapper, IXmlDeclaration, IXmlNode
{
	[Token(Token = "0x4002C5F")]
	[FieldOffset(Offset = "0x18")]
	private XmlDeclaration _declaration;

	[Token(Token = "0x1700063D")]
	public string Version
	{
		[Token(Token = "0x6003585")]
		[Address(RVA = "0xE7CD34", Offset = "0xE7CD34", VA = "0xE7CD34", Slot = "14")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700063E")]
	public string Encoding
	{
		[Token(Token = "0x6003586")]
		[Address(RVA = "0xE7CD60", Offset = "0xE7CD60", VA = "0xE7CD60", Slot = "15")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003587")]
		[Address(RVA = "0xE7CD8C", Offset = "0xE7CD8C", VA = "0xE7CD8C", Slot = "16")]
		set
		{
		}
	}

	[Token(Token = "0x1700063F")]
	public string Standalone
	{
		[Token(Token = "0x6003588")]
		[Address(RVA = "0xE7CDC0", Offset = "0xE7CDC0", VA = "0xE7CDC0", Slot = "17")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003589")]
		[Address(RVA = "0xE7CDEC", Offset = "0xE7CDEC", VA = "0xE7CDEC", Slot = "18")]
		set
		{
		}
	}

	[Token(Token = "0x6003584")]
	[Address(RVA = "0xE7CCDC", Offset = "0xE7CCDC", VA = "0xE7CCDC")]
	public XmlDeclarationWrapper(XmlDeclaration declaration)
	{
	}
}
