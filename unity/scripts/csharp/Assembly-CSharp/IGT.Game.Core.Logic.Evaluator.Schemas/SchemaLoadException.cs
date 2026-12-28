using System;
using System.Runtime.Serialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Serializable]
[Token(Token = "0x2000875")]
public class SchemaLoadException : Exception
{
	[Token(Token = "0x4002B17")]
	private const string PaytableVersionFormat = "No schemas could be loaded from the embedded assembly resources.\nPaytable Version: {0}";

	[Token(Token = "0x4002B18")]
	private const string PaytableVersionWithMessageFormat = "No schemas could be loaded from the embedded assembly resources.\nPaytable Version: {0}\nMessage: {1}";

	[Token(Token = "0x4002B19")]
	private const string SchemaNameFormat = "A schema could not be loaded from the embedded assembly resources.\nPaytable Version: {0}\nSchema Name: {1}";

	[Token(Token = "0x4002B1A")]
	private const string SchemaNameWithMessageFormat = "A schema could not be loaded from the embedded assembly resources.\nPaytable Version: {0}\nSchema Name: {1}\nMessage: {2}";

	[Token(Token = "0x17000567")]
	[field: Token(Token = "0x4002B1B")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850A64", Offset = "0x850A64")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850A64", Offset = "0x850A64")]
	public PaytableVersion PaytableVersion
	{
		[Token(Token = "0x6003289")]
		[Address(RVA = "0xCC92B0", Offset = "0xCC92B0", VA = "0xCC92B0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850ADC", Offset = "0x850ADC")]
		get
		{
			return default;
		}
		[Token(Token = "0x600328A")]
		[Address(RVA = "0xCC9128", Offset = "0xCC9128", VA = "0xCC9128")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850AEC", Offset = "0x850AEC")]
		private set
		{
		}
	}

	[Token(Token = "0x17000568")]
	[field: Token(Token = "0x4002B1C")]
	[field: FieldOffset(Offset = "0x68")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850AA0", Offset = "0x850AA0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x850AA0", Offset = "0x850AA0")]
	public string SchemaName
	{
		[Token(Token = "0x600328B")]
		[Address(RVA = "0xCC92B8", Offset = "0xCC92B8", VA = "0xCC92B8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850AFC", Offset = "0x850AFC")]
		get
		{
			return null;
		}
		[Token(Token = "0x600328C")]
		[Address(RVA = "0xCC92A0", Offset = "0xCC92A0", VA = "0xCC92A0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x850B0C", Offset = "0x850B0C")]
		private set
		{
		}
	}

	[Token(Token = "0x6003284")]
	[Address(RVA = "0xCC7228", Offset = "0xCC7228", VA = "0xCC7228")]
	public SchemaLoadException(PaytableVersion paytableVersion, string message)
	{
	}

	[Token(Token = "0x6003285")]
	[Address(RVA = "0xCC9130", Offset = "0xCC9130", VA = "0xCC9130")]
	public SchemaLoadException(PaytableVersion paytableVersion, Exception innerException)
	{
	}

	[Token(Token = "0x6003286")]
	[Address(RVA = "0xCC6E6C", Offset = "0xCC6E6C", VA = "0xCC6E6C")]
	public SchemaLoadException(PaytableVersion paytableVersion, string schemaName, string message)
	{
	}

	[Token(Token = "0x6003287")]
	[Address(RVA = "0xCC7068", Offset = "0xCC7068", VA = "0xCC7068")]
	public SchemaLoadException(PaytableVersion paytableVersion, string schemaName, Exception innerException)
	{
	}

	[Token(Token = "0x6003288")]
	[Address(RVA = "0xCC92A8", Offset = "0xCC92A8", VA = "0xCC92A8")]
	protected SchemaLoadException(SerializationInfo serializationInfo, StreamingContext context)
	{
	}
}
