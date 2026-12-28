using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;

namespace Newtonsoft.Json;

[Token(Token = "0x20008EA")]
public class JsonValidatingReader : JsonReader, IJsonLineInfo
{
	[Token(Token = "0x20008EB")]
	private class SchemaScope
	{
		[Token(Token = "0x4002CFB")]
		[FieldOffset(Offset = "0x10")]
		private readonly JTokenType _tokenType;

		[Token(Token = "0x4002CFC")]
		[FieldOffset(Offset = "0x18")]
		private readonly IList<JsonSchemaModel> _schemas;

		[Token(Token = "0x4002CFD")]
		[FieldOffset(Offset = "0x20")]
		private readonly Dictionary<string, bool> _requiredProperties;

		[Token(Token = "0x4002D00")]
		[FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856788", Offset = "0x856788")]
		private static Func<string, string> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x4002D01")]
		[FieldOffset(Offset = "0x8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856798", Offset = "0x856798")]
		private static Func<string, bool> _003C_003Ef__am_0024cache1;

		[Token(Token = "0x4002D02")]
		[FieldOffset(Offset = "0x10")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8567A8", Offset = "0x8567A8")]
		private static Func<KeyValuePair<string, JsonSchemaModel>, bool> _003C_003Ef__am_0024cache2;

		[Token(Token = "0x4002D03")]
		[FieldOffset(Offset = "0x18")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8567B8", Offset = "0x8567B8")]
		private static Func<KeyValuePair<string, JsonSchemaModel>, string> _003C_003Ef__am_0024cache3;

		[Token(Token = "0x170006A6")]
		[field: Token(Token = "0x4002CFE")]
		[field: FieldOffset(Offset = "0x28")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856710", Offset = "0x856710")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x856710", Offset = "0x856710")]
		public string CurrentPropertyName
		{
			[Token(Token = "0x600373F")]
			[Address(RVA = "0xE9369C", Offset = "0xE9369C", VA = "0xE9369C")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8567C8", Offset = "0x8567C8")]
			get
			{
				return null;
			}
			[Token(Token = "0x6003740")]
			[Address(RVA = "0xE98868", Offset = "0xE98868", VA = "0xE98868")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8567D8", Offset = "0x8567D8")]
			set
			{
			}
		}

		[Token(Token = "0x170006A7")]
		[field: Token(Token = "0x4002CFF")]
		[field: FieldOffset(Offset = "0x30")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85674C", Offset = "0x85674C")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85674C", Offset = "0x85674C")]
		public int ArrayItemCount
		{
			[Token(Token = "0x6003741")]
			[Address(RVA = "0xE936A4", Offset = "0xE936A4", VA = "0xE936A4")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8567E8", Offset = "0x8567E8")]
			get
			{
				return default;
			}
			[Token(Token = "0x6003742")]
			[Address(RVA = "0xE98444", Offset = "0xE98444", VA = "0xE98444")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8567F8", Offset = "0x8567F8")]
			set
			{
			}
		}

		[Token(Token = "0x170006A8")]
		public IList<JsonSchemaModel> Schemas
		{
			[Token(Token = "0x6003743")]
			[Address(RVA = "0xE924E0", Offset = "0xE924E0", VA = "0xE924E0")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170006A9")]
		public Dictionary<string, bool> RequiredProperties
		{
			[Token(Token = "0x6003744")]
			[Address(RVA = "0xE98220", Offset = "0xE98220", VA = "0xE98220")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170006AA")]
		public JTokenType TokenType
		{
			[Token(Token = "0x6003745")]
			[Address(RVA = "0xE93694", Offset = "0xE93694", VA = "0xE93694")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x600373E")]
		[Address(RVA = "0xE95BC4", Offset = "0xE95BC4", VA = "0xE95BC4")]
		public SchemaScope(JTokenType tokenType, IList<JsonSchemaModel> schemas)
		{
		}

		[Token(Token = "0x6003746")]
		[Address(RVA = "0xE98BB0", Offset = "0xE98BB0", VA = "0xE98BB0")]
		private IEnumerable<string> GetRequiredProperties(JsonSchemaModel schema)
		{
			return null;
		}

		[Token(Token = "0x6003747")]
		[Address(RVA = "0xE98D34", Offset = "0xE98D34", VA = "0xE98D34")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856808", Offset = "0x856808")]
		private static string _003CSchemaScope_003Em__0(string p)
		{
			return null;
		}

		[Token(Token = "0x6003748")]
		[Address(RVA = "0xE98D3C", Offset = "0xE98D3C", VA = "0xE98D3C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856818", Offset = "0x856818")]
		private static bool _003CSchemaScope_003Em__1(string p)
		{
			return default;
		}

		[Token(Token = "0x6003749")]
		[Address(RVA = "0xE98D44", Offset = "0xE98D44", VA = "0xE98D44")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856828", Offset = "0x856828")]
		private static bool _003CGetRequiredProperties_003Em__2(KeyValuePair<string, JsonSchemaModel> p)
		{
			return default;
		}

		[Token(Token = "0x600374A")]
		[Address(RVA = "0xE98DB8", Offset = "0xE98DB8", VA = "0xE98DB8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856838", Offset = "0x856838")]
		private static string _003CGetRequiredProperties_003Em__3(KeyValuePair<string, JsonSchemaModel> p)
		{
			return null;
		}
	}

	[Token(Token = "0x4002CF3")]
	[FieldOffset(Offset = "0x48")]
	private readonly JsonReader _reader;

	[Token(Token = "0x4002CF4")]
	[FieldOffset(Offset = "0x50")]
	private readonly Stack<SchemaScope> _stack;

	[Token(Token = "0x4002CF5")]
	[FieldOffset(Offset = "0x58")]
	private JsonSchema _schema;

	[Token(Token = "0x4002CF6")]
	[FieldOffset(Offset = "0x60")]
	private JsonSchemaModel _model;

	[Token(Token = "0x4002CF7")]
	[FieldOffset(Offset = "0x68")]
	private SchemaScope _currentScope;

	[Token(Token = "0x4002CF8")]
	[FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856694", Offset = "0x856694")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x856694", Offset = "0x856694")]
	private ValidationEventHandler m_ValidationEventHandler;

	[Token(Token = "0x4002CF9")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8566D0", Offset = "0x8566D0")]
	private static Func<KeyValuePair<string, bool>, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002CFA")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8566E0", Offset = "0x8566E0")]
	private static Func<KeyValuePair<string, bool>, string> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x1700069B")]
	private int Newtonsoft_002EJson_002EIJsonLineInfo_002ELineNumber
	{
		[Token(Token = "0x600373A")]
		[Address(RVA = "0xE98960", Offset = "0xE98960", VA = "0xE98960", Slot = "19")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700069C")]
	private int Newtonsoft_002EJson_002EIJsonLineInfo_002ELinePosition
	{
		[Token(Token = "0x600373B")]
		[Address(RVA = "0xE98A2C", Offset = "0xE98A2C", VA = "0xE98A2C", Slot = "20")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700069D")]
	public override object Value
	{
		[Token(Token = "0x6003715")]
		[Address(RVA = "0xE92284", Offset = "0xE92284", VA = "0xE92284", Slot = "8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700069E")]
	public override int Depth
	{
		[Token(Token = "0x6003716")]
		[Address(RVA = "0xE922B4", Offset = "0xE922B4", VA = "0xE922B4", Slot = "10")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700069F")]
	public override char QuoteChar
	{
		[Token(Token = "0x6003717")]
		[Address(RVA = "0xE922E4", Offset = "0xE922E4", VA = "0xE922E4", Slot = "5")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003718")]
		[Address(RVA = "0xE92314", Offset = "0xE92314", VA = "0xE92314", Slot = "6")]
		protected internal set
		{
		}
	}

	[Token(Token = "0x170006A0")]
	public override JsonToken TokenType
	{
		[Token(Token = "0x6003719")]
		[Address(RVA = "0xE92318", Offset = "0xE92318", VA = "0xE92318", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170006A1")]
	public override Type ValueType
	{
		[Token(Token = "0x600371A")]
		[Address(RVA = "0xE92348", Offset = "0xE92348", VA = "0xE92348", Slot = "9")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006A2")]
	private IEnumerable<JsonSchemaModel> CurrentSchemas
	{
		[Token(Token = "0x600371D")]
		[Address(RVA = "0xE924B8", Offset = "0xE924B8", VA = "0xE924B8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006A3")]
	private IEnumerable<JsonSchemaModel> CurrentMemberSchemas
	{
		[Token(Token = "0x600371E")]
		[Address(RVA = "0xE924E8", Offset = "0xE924E8", VA = "0xE924E8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170006A4")]
	public JsonSchema Schema
	{
		[Token(Token = "0x6003721")]
		[Address(RVA = "0xE93B8C", Offset = "0xE93B8C", VA = "0xE93B8C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003722")]
		[Address(RVA = "0xE93B94", Offset = "0xE93B94", VA = "0xE93B94")]
		set
		{
		}
	}

	[Token(Token = "0x170006A5")]
	public JsonReader Reader
	{
		[Token(Token = "0x6003723")]
		[Address(RVA = "0xE93C38", Offset = "0xE93C38", VA = "0xE93C38")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1400011E")]
	public event ValidationEventHandler ValidationEventHandler
	{
		[Token(Token = "0x6003713")]
		[Address(RVA = "0xE920B4", Offset = "0xE920B4", VA = "0xE920B4")]
		add
		{
		}
		[Token(Token = "0x6003714")]
		[Address(RVA = "0xE9219C", Offset = "0xE9219C", VA = "0xE9219C")]
		remove
		{
		}
	}

	[Token(Token = "0x6003712")]
	[Address(RVA = "0xE92018", Offset = "0xE92018", VA = "0xE92018")]
	public JsonValidatingReader(JsonReader reader)
	{
	}

	[Token(Token = "0x600371B")]
	[Address(RVA = "0xE92378", Offset = "0xE92378", VA = "0xE92378")]
	private void Push(SchemaScope scope)
	{
	}

	[Token(Token = "0x600371C")]
	[Address(RVA = "0xE923EC", Offset = "0xE923EC", VA = "0xE923EC")]
	private SchemaScope Pop()
	{
		return null;
	}

	[Token(Token = "0x600371F")]
	[Address(RVA = "0xE936AC", Offset = "0xE936AC", VA = "0xE936AC")]
	private void RaiseError(string message, JsonSchemaModel schema)
	{
	}

	[Token(Token = "0x6003720")]
	[Address(RVA = "0xE93AF0", Offset = "0xE93AF0", VA = "0xE93AF0")]
	private void OnValidationEvent(JsonSchemaException exception)
	{
	}

	[Token(Token = "0x6003724")]
	[Address(RVA = "0xE93C40", Offset = "0xE93C40", VA = "0xE93C40")]
	private void ValidateInEnumAndNotDisallowed(JsonSchemaModel schema)
	{
	}

	[Token(Token = "0x6003725")]
	[Address(RVA = "0xE94044", Offset = "0xE94044", VA = "0xE94044")]
	private JsonSchemaType? GetCurrentNodeSchemaType()
	{
		return null;
	}

	[Token(Token = "0x6003726")]
	[Address(RVA = "0xE941CC", Offset = "0xE941CC", VA = "0xE941CC", Slot = "12")]
	public override byte[] ReadAsBytes()
	{
		return null;
	}

	[Token(Token = "0x6003727")]
	[Address(RVA = "0xE955A4", Offset = "0xE955A4", VA = "0xE955A4", Slot = "13")]
	public override decimal? ReadAsDecimal()
	{
		return null;
	}

	[Token(Token = "0x6003728")]
	[Address(RVA = "0xE95624", Offset = "0xE95624", VA = "0xE95624", Slot = "14")]
	public override DateTimeOffset? ReadAsDateTimeOffset()
	{
		return null;
	}

	[Token(Token = "0x6003729")]
	[Address(RVA = "0xE95694", Offset = "0xE95694", VA = "0xE95694", Slot = "11")]
	public override bool Read()
	{
		return default;
	}

	[Token(Token = "0x600372A")]
	[Address(RVA = "0xE94214", Offset = "0xE94214", VA = "0xE94214")]
	private void ValidateCurrentToken()
	{
	}

	[Token(Token = "0x600372B")]
	[Address(RVA = "0xE97B60", Offset = "0xE97B60", VA = "0xE97B60")]
	private void ValidateEndObject(JsonSchemaModel schema)
	{
	}

	[Token(Token = "0x600372C")]
	[Address(RVA = "0xE97E40", Offset = "0xE97E40", VA = "0xE97E40")]
	private void ValidateEndArray(JsonSchemaModel schema)
	{
	}

	[Token(Token = "0x600372D")]
	[Address(RVA = "0xE97B14", Offset = "0xE97B14", VA = "0xE97B14")]
	private void ValidateNull(JsonSchemaModel schema)
	{
	}

	[Token(Token = "0x600372E")]
	[Address(RVA = "0xE97AC8", Offset = "0xE97AC8", VA = "0xE97AC8")]
	private void ValidateBoolean(JsonSchemaModel schema)
	{
	}

	[Token(Token = "0x600372F")]
	[Address(RVA = "0xE9733C", Offset = "0xE9733C", VA = "0xE9733C")]
	private void ValidateString(JsonSchemaModel schema)
	{
	}

	[Token(Token = "0x6003730")]
	[Address(RVA = "0xE95FCC", Offset = "0xE95FCC", VA = "0xE95FCC")]
	private void ValidateInteger(JsonSchemaModel schema)
	{
	}

	[Token(Token = "0x6003731")]
	[Address(RVA = "0xE95708", Offset = "0xE95708", VA = "0xE95708")]
	private void ProcessValue()
	{
	}

	[Token(Token = "0x6003732")]
	[Address(RVA = "0xE96968", Offset = "0xE96968", VA = "0xE96968")]
	private void ValidateFloat(JsonSchemaModel schema)
	{
	}

	[Token(Token = "0x6003733")]
	[Address(RVA = "0xE9842C", Offset = "0xE9842C", VA = "0xE9842C")]
	private static bool IsZero(double value)
	{
		return default;
	}

	[Token(Token = "0x6003734")]
	[Address(RVA = "0xE95D88", Offset = "0xE95D88", VA = "0xE95D88")]
	private void ValidatePropertyName(JsonSchemaModel schema)
	{
	}

	[Token(Token = "0x6003735")]
	[Address(RVA = "0xE9844C", Offset = "0xE9844C", VA = "0xE9844C")]
	private bool IsPropertyDefinied(JsonSchemaModel schema, string propertyName)
	{
		return default;
	}

	[Token(Token = "0x6003736")]
	[Address(RVA = "0xE98870", Offset = "0xE98870", VA = "0xE98870")]
	private bool ValidateArray(JsonSchemaModel schema)
	{
		return default;
	}

	[Token(Token = "0x6003737")]
	[Address(RVA = "0xE98884", Offset = "0xE98884", VA = "0xE98884")]
	private bool ValidateObject(JsonSchemaModel schema)
	{
		return default;
	}

	[Token(Token = "0x6003738")]
	[Address(RVA = "0xE98228", Offset = "0xE98228", VA = "0xE98228")]
	private bool TestType(JsonSchemaModel currentSchema, JsonSchemaType currentType)
	{
		return default;
	}

	[Token(Token = "0x6003739")]
	[Address(RVA = "0xE98898", Offset = "0xE98898", VA = "0xE98898", Slot = "18")]
	private bool Newtonsoft_002EJson_002EIJsonLineInfo_002EHasLineInfo()
	{
		return default;
	}

	[Token(Token = "0x600373C")]
	[Address(RVA = "0xE98AF8", Offset = "0xE98AF8", VA = "0xE98AF8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8566F0", Offset = "0x8566F0")]
	private static bool _003CValidateEndObject_003Em__0(KeyValuePair<string, bool> kv)
	{
		return default;
	}

	[Token(Token = "0x600373D")]
	[Address(RVA = "0xE98B58", Offset = "0xE98B58", VA = "0xE98B58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x856700", Offset = "0x856700")]
	private static string _003CValidateEndObject_003Em__1(KeyValuePair<string, bool> kv)
	{
		return null;
	}
}
