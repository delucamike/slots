using System;
using System.Collections.Generic;
using System.Xml;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20008D3")]
public class XmlNodeConverter : JsonConverter
{
	[Token(Token = "0x4002C61")]
	private const string TextName = "#text";

	[Token(Token = "0x4002C62")]
	private const string CommentName = "#comment";

	[Token(Token = "0x4002C63")]
	private const string CDataName = "#cdata-section";

	[Token(Token = "0x4002C64")]
	private const string WhitespaceName = "#whitespace";

	[Token(Token = "0x4002C65")]
	private const string SignificantWhitespaceName = "#significant-whitespace";

	[Token(Token = "0x4002C66")]
	private const string DeclarationName = "?xml";

	[Token(Token = "0x4002C67")]
	private const string JsonNamespaceUri = "http://james.newtonking.com/projects/json";

	[Token(Token = "0x4002C6B")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855B40", Offset = "0x855B40")]
	private static Func<IXmlNode, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002C6C")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855B50", Offset = "0x855B50")]
	private static Func<IXmlNode, bool> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x17000656")]
	[field: Token(Token = "0x4002C68")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855A8C", Offset = "0x855A8C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x855A8C", Offset = "0x855A8C")]
	public string DeserializeRootElementName
	{
		[Token(Token = "0x60035B8")]
		[Address(RVA = "0xE7D82C", Offset = "0xE7D82C", VA = "0xE7D82C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855B60", Offset = "0x855B60")]
		get
		{
			return null;
		}
		[Token(Token = "0x60035B9")]
		[Address(RVA = "0xE7D834", Offset = "0xE7D834", VA = "0xE7D834")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855B70", Offset = "0x855B70")]
		set
		{
		}
	}

	[Token(Token = "0x17000657")]
	[field: Token(Token = "0x4002C69")]
	[field: FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855AC8", Offset = "0x855AC8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x855AC8", Offset = "0x855AC8")]
	public bool WriteArrayAttribute
	{
		[Token(Token = "0x60035BA")]
		[Address(RVA = "0xE7D83C", Offset = "0xE7D83C", VA = "0xE7D83C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855B80", Offset = "0x855B80")]
		get
		{
			return default;
		}
		[Token(Token = "0x60035BB")]
		[Address(RVA = "0xE7D844", Offset = "0xE7D844", VA = "0xE7D844")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855B90", Offset = "0x855B90")]
		set
		{
		}
	}

	[Token(Token = "0x17000658")]
	[field: Token(Token = "0x4002C6A")]
	[field: FieldOffset(Offset = "0x19")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855B04", Offset = "0x855B04")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x855B04", Offset = "0x855B04")]
	public bool OmitRootObject
	{
		[Token(Token = "0x60035BC")]
		[Address(RVA = "0xE7D850", Offset = "0xE7D850", VA = "0xE7D850")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855BA0", Offset = "0x855BA0")]
		get
		{
			return default;
		}
		[Token(Token = "0x60035BD")]
		[Address(RVA = "0xE7D858", Offset = "0xE7D858", VA = "0xE7D858")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855BB0", Offset = "0x855BB0")]
		set
		{
		}
	}

	[Token(Token = "0x60035B7")]
	[Address(RVA = "0xE7D824", Offset = "0xE7D824", VA = "0xE7D824")]
	public XmlNodeConverter()
	{
	}

	[Token(Token = "0x60035BE")]
	[Address(RVA = "0xE7D864", Offset = "0xE7D864", VA = "0xE7D864", Slot = "4")]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
	}

	[Token(Token = "0x60035BF")]
	[Address(RVA = "0xE7D904", Offset = "0xE7D904", VA = "0xE7D904")]
	private IXmlNode WrapXml(object value)
	{
		return null;
	}

	[Token(Token = "0x60035C0")]
	[Address(RVA = "0xE7D980", Offset = "0xE7D980", VA = "0xE7D980")]
	private void PushParentNamespaces(IXmlNode node, XmlNamespaceManager manager)
	{
	}

	[Token(Token = "0x60035C1")]
	[Address(RVA = "0xE7FC9C", Offset = "0xE7FC9C", VA = "0xE7FC9C")]
	private string ResolveFullName(IXmlNode node, XmlNamespaceManager manager)
	{
		return null;
	}

	[Token(Token = "0x60035C2")]
	[Address(RVA = "0xE80060", Offset = "0xE80060", VA = "0xE80060")]
	private string GetPropertyName(IXmlNode node, XmlNamespaceManager manager)
	{
		return null;
	}

	[Token(Token = "0x60035C3")]
	[Address(RVA = "0xE804C8", Offset = "0xE804C8", VA = "0xE804C8")]
	private bool IsArray(IXmlNode node)
	{
		return default;
	}

	[Token(Token = "0x60035C4")]
	[Address(RVA = "0xE80738", Offset = "0xE80738", VA = "0xE80738")]
	private void SerializeGroupedNodes(JsonWriter writer, IXmlNode node, XmlNamespaceManager manager, bool writePropertyName)
	{
	}

	[Token(Token = "0x60035C5")]
	[Address(RVA = "0xE7E10C", Offset = "0xE7E10C", VA = "0xE7E10C")]
	private void SerializeNode(JsonWriter writer, IXmlNode node, XmlNamespaceManager manager, bool writePropertyName)
	{
	}

	[Token(Token = "0x60035C6")]
	[Address(RVA = "0xE80DA8", Offset = "0xE80DA8", VA = "0xE80DA8", Slot = "5")]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return null;
	}

	[Token(Token = "0x60035C7")]
	[Address(RVA = "0xE822A4", Offset = "0xE822A4", VA = "0xE822A4")]
	private void DeserializeValue(JsonReader reader, IXmlDocument document, XmlNamespaceManager manager, string propertyName, IXmlNode currentNode)
	{
	}

	[Token(Token = "0x60035C8")]
	[Address(RVA = "0xE80E90", Offset = "0xE80E90", VA = "0xE80E90")]
	private void ReadElement(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string propertyName, XmlNamespaceManager manager)
	{
	}

	[Token(Token = "0x60035C9")]
	[Address(RVA = "0xE82EF0", Offset = "0xE82EF0", VA = "0xE82EF0")]
	private void ReadArrayElements(JsonReader reader, IXmlDocument document, string propertyName, IXmlNode currentNode, XmlNamespaceManager manager)
	{
	}

	[Token(Token = "0x60035CA")]
	[Address(RVA = "0xE839C8", Offset = "0xE839C8", VA = "0xE839C8")]
	private void AddJsonArrayAttribute(IXmlElement element, IXmlDocument document)
	{
	}

	[Token(Token = "0x60035CB")]
	[Address(RVA = "0xE831E8", Offset = "0xE831E8", VA = "0xE831E8")]
	private Dictionary<string, string> ReadAttributeElements(JsonReader reader, XmlNamespaceManager manager)
	{
		return null;
	}

	[Token(Token = "0x60035CC")]
	[Address(RVA = "0xE8293C", Offset = "0xE8293C", VA = "0xE8293C")]
	private void CreateInstruction(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string propertyName)
	{
	}

	[Token(Token = "0x60035CD")]
	[Address(RVA = "0xE8380C", Offset = "0xE8380C", VA = "0xE8380C")]
	private IXmlElement CreateElement(string elementName, IXmlDocument document, string elementPrefix, XmlNamespaceManager manager)
	{
		return null;
	}

	[Token(Token = "0x60035CE")]
	[Address(RVA = "0xE81B98", Offset = "0xE81B98", VA = "0xE81B98")]
	private void DeserializeNode(JsonReader reader, IXmlDocument document, XmlNamespaceManager manager, IXmlNode currentNode)
	{
	}

	[Token(Token = "0x60035CF")]
	[Address(RVA = "0xE83B34", Offset = "0xE83B34", VA = "0xE83B34")]
	private bool IsNamespaceAttribute(string attributeName, out string prefix)
	{
		return default;
	}

	[Token(Token = "0x60035D0")]
	[Address(RVA = "0xE80CE4", Offset = "0xE80CE4", VA = "0xE80CE4")]
	private IEnumerable<IXmlNode> ValueAttributes(IEnumerable<IXmlNode> c)
	{
		return null;
	}

	[Token(Token = "0x60035D1")]
	[Address(RVA = "0xE83C80", Offset = "0xE83C80", VA = "0xE83C80", Slot = "6")]
	public override bool CanConvert(Type valueType)
	{
		return default;
	}

	[Token(Token = "0x60035D2")]
	[Address(RVA = "0xE83C88", Offset = "0xE83C88", VA = "0xE83C88")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855BC0", Offset = "0x855BC0")]
	private static bool _003CIsArray_003Em__0(IXmlNode a)
	{
		return default;
	}

	[Token(Token = "0x60035D3")]
	[Address(RVA = "0xE83E44", Offset = "0xE83E44", VA = "0xE83E44")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x855BD0", Offset = "0x855BD0")]
	private static bool _003CValueAttributes_003Em__1(IXmlNode a)
	{
		return default;
	}
}
