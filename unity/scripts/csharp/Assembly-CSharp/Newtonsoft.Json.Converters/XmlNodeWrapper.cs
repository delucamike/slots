using System.Collections.Generic;
using System.Xml;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008CE")]
internal class XmlNodeWrapper : IXmlNode
{
	[Token(Token = "0x4002C60")]
	[FieldOffset(Offset = "0x10")]
	private readonly XmlNode _node;

	[Token(Token = "0x17000640")]
	public object WrappedNode
	{
		[Token(Token = "0x600358B")]
		[Address(RVA = "0xE7D7E0", Offset = "0xE7D7E0", VA = "0xE7D7E0", Slot = "13")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000641")]
	public XmlNodeType NodeType
	{
		[Token(Token = "0x600358C")]
		[Address(RVA = "0xE8429C", Offset = "0xE8429C", VA = "0xE8429C", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000642")]
	public string Name
	{
		[Token(Token = "0x600358D")]
		[Address(RVA = "0xE842D0", Offset = "0xE842D0", VA = "0xE842D0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000643")]
	public string LocalName
	{
		[Token(Token = "0x600358E")]
		[Address(RVA = "0xE84304", Offset = "0xE84304", VA = "0xE84304", Slot = "5")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000644")]
	public IList<IXmlNode> ChildNodes
	{
		[Token(Token = "0x600358F")]
		[Address(RVA = "0xE84338", Offset = "0xE84338", VA = "0xE84338", Slot = "6")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000645")]
	public IList<IXmlNode> Attributes
	{
		[Token(Token = "0x6003591")]
		[Address(RVA = "0xE845D0", Offset = "0xE845D0", VA = "0xE845D0", Slot = "7")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000646")]
	public IXmlNode ParentNode
	{
		[Token(Token = "0x6003592")]
		[Address(RVA = "0xE846E8", Offset = "0xE846E8", VA = "0xE846E8", Slot = "8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000647")]
	public string Value
	{
		[Token(Token = "0x6003593")]
		[Address(RVA = "0xE8480C", Offset = "0xE8480C", VA = "0xE8480C", Slot = "9")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003594")]
		[Address(RVA = "0xE7D4D0", Offset = "0xE7D4D0", VA = "0xE7D4D0", Slot = "10")]
		set
		{
		}
	}

	[Token(Token = "0x17000648")]
	public string Prefix
	{
		[Token(Token = "0x6003596")]
		[Address(RVA = "0xE84934", Offset = "0xE84934", VA = "0xE84934")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000649")]
	public string NamespaceURI
	{
		[Token(Token = "0x6003597")]
		[Address(RVA = "0xE84968", Offset = "0xE84968", VA = "0xE84968", Slot = "12")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600358A")]
	[Address(RVA = "0xE7CD08", Offset = "0xE7CD08", VA = "0xE7CD08")]
	public XmlNodeWrapper(XmlNode node)
	{
	}

	[Token(Token = "0x6003590")]
	[Address(RVA = "0xE84424", Offset = "0xE84424", VA = "0xE84424")]
	private IXmlNode WrapNode(XmlNode node)
	{
		return null;
	}

	[Token(Token = "0x6003595")]
	[Address(RVA = "0xE84840", Offset = "0xE84840", VA = "0xE84840", Slot = "11")]
	public IXmlNode AppendChild(IXmlNode newChild)
	{
		return null;
	}

	[Token(Token = "0x6003598")]
	[Address(RVA = "0xE8499C", Offset = "0xE8499C", VA = "0xE8499C")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855A6C", Offset = "0x855A6C")]
	private IXmlNode _003Cget_ChildNodes_003Em__0(XmlNode n)
	{
		return null;
	}

	[Token(Token = "0x6003599")]
	[Address(RVA = "0xE849A0", Offset = "0xE849A0", VA = "0xE849A0")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x855A7C", Offset = "0x855A7C")]
	private IXmlNode _003Cget_Attributes_003Em__1(XmlAttribute a)
	{
		return null;
	}
}
