using System.Collections.Generic;
using System.Reflection;
using System.Xml.Linq;
using System.Xml.Schema;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000885")]
public class PaytableValidator
{
	[Token(Token = "0x4002B71")]
	private const string XsdPatternFormat = ".*\\.{0}\\..+\\.xsd$";

	[Token(Token = "0x4002B72")]
	[FieldOffset(Offset = "0x10")]
	private readonly XmlSchemaSet schemaSet;

	[Token(Token = "0x1700059D")]
	[field: Token(Token = "0x4002B73")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851EA8", Offset = "0x851EA8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851EA8", Offset = "0x851EA8")]
	public PaytableVersion Version
	{
		[Token(Token = "0x600332F")]
		[Address(RVA = "0xCC1258", Offset = "0xCC1258", VA = "0xCC1258")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851EE4", Offset = "0x851EE4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003330")]
		[Address(RVA = "0xCC6320", Offset = "0xCC6320", VA = "0xCC6320")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851EF4", Offset = "0x851EF4")]
		private set
		{
		}
	}

	[Token(Token = "0x600332E")]
	[Address(RVA = "0xCC62A8", Offset = "0xCC62A8", VA = "0xCC62A8")]
	private PaytableValidator(PaytableVersion version, XmlSchemaSet schemaSet)
	{
	}

	[Token(Token = "0x6003331")]
	[Address(RVA = "0xCC11DC", Offset = "0xCC11DC", VA = "0xCC11DC")]
	public static PaytableValidator Create(PaytableVersion version)
	{
		return null;
	}

	[Token(Token = "0x6003332")]
	[Address(RVA = "0xCC30A4", Offset = "0xCC30A4", VA = "0xCC30A4")]
	public void Validate(XDocument paytableDocument, ValidationEventHandler validationEventHandler)
	{
	}

	[Token(Token = "0x6003333")]
	[Address(RVA = "0xCC6328", Offset = "0xCC6328", VA = "0xCC6328")]
	private static XmlSchemaSet LoadSchemasForVersion(PaytableVersion version)
	{
		return null;
	}

	[Token(Token = "0x6003334")]
	[Address(RVA = "0xCC6880", Offset = "0xCC6880", VA = "0xCC6880")]
	private static IEnumerable<string> GetSchemaNamesForVersion(PaytableVersion version, Assembly assembly)
	{
		return null;
	}

	[Token(Token = "0x6003335")]
	[Address(RVA = "0xCC73D4", Offset = "0xCC73D4", VA = "0xCC73D4")]
	private static string GetFileName(string resourcePath)
	{
		return null;
	}
}
