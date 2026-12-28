using System.Collections.Generic;
using System.Xml;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008D2")]
internal interface IXmlNode
{
	[Token(Token = "0x1700064E")]
	XmlNodeType NodeType
	{
		[Token(Token = "0x60035AD")]
		get;
	}

	[Token(Token = "0x1700064F")]
	string LocalName
	{
		[Token(Token = "0x60035AE")]
		get;
	}

	[Token(Token = "0x17000650")]
	IList<IXmlNode> ChildNodes
	{
		[Token(Token = "0x60035AF")]
		get;
	}

	[Token(Token = "0x17000651")]
	IList<IXmlNode> Attributes
	{
		[Token(Token = "0x60035B0")]
		get;
	}

	[Token(Token = "0x17000652")]
	IXmlNode ParentNode
	{
		[Token(Token = "0x60035B1")]
		get;
	}

	[Token(Token = "0x17000653")]
	string Value
	{
		[Token(Token = "0x60035B2")]
		get;
		[Token(Token = "0x60035B3")]
		set;
	}

	[Token(Token = "0x17000654")]
	string NamespaceURI
	{
		[Token(Token = "0x60035B5")]
		get;
	}

	[Token(Token = "0x17000655")]
	object WrappedNode
	{
		[Token(Token = "0x60035B6")]
		get;
	}

	[Token(Token = "0x60035B4")]
	IXmlNode AppendChild(IXmlNode newChild);
}
