using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Schema;

[Token(Token = "0x2000918")]
public class JsonSchemaGenerator
{
	[Token(Token = "0x2000919")]
	private class TypeSchema
	{
		[Token(Token = "0x17000718")]
		[field: Token(Token = "0x4002DC9")]
		[field: FieldOffset(Offset = "0x10")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x857FE8", Offset = "0x857FE8")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x857FE8", Offset = "0x857FE8")]
		public Type Type
		{
			[Token(Token = "0x6003A04")]
			[Address(RVA = "0xE01480", Offset = "0xE01480", VA = "0xE01480")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858060", Offset = "0x858060")]
			get
			{
				return null;
			}
			[Token(Token = "0x6003A05")]
			[Address(RVA = "0xE01488", Offset = "0xE01488", VA = "0xE01488")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858070", Offset = "0x858070")]
			private set
			{
			}
		}

		[Token(Token = "0x17000719")]
		[field: Token(Token = "0x4002DCA")]
		[field: FieldOffset(Offset = "0x18")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858024", Offset = "0x858024")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x858024", Offset = "0x858024")]
		public JsonSchema Schema
		{
			[Token(Token = "0x6003A06")]
			[Address(RVA = "0xDFF1F0", Offset = "0xDFF1F0", VA = "0xDFF1F0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858080", Offset = "0x858080")]
			get
			{
				return null;
			}
			[Token(Token = "0x6003A07")]
			[Address(RVA = "0xE01490", Offset = "0xE01490", VA = "0xE01490")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858090", Offset = "0x858090")]
			private set
			{
			}
		}

		[Token(Token = "0x6003A03")]
		[Address(RVA = "0xE00C3C", Offset = "0xE00C3C", VA = "0xE00C3C")]
		public TypeSchema(Type type, JsonSchema schema)
		{
		}
	}

	[Token(Token = "0x4002DC5")]
	[FieldOffset(Offset = "0x18")]
	private IContractResolver _contractResolver;

	[Token(Token = "0x4002DC6")]
	[FieldOffset(Offset = "0x20")]
	private JsonSchemaResolver _resolver;

	[Token(Token = "0x4002DC7")]
	[FieldOffset(Offset = "0x28")]
	private IList<TypeSchema> _stack;

	[Token(Token = "0x4002DC8")]
	[FieldOffset(Offset = "0x30")]
	private JsonSchema _currentSchema;

	[Token(Token = "0x17000715")]
	[field: Token(Token = "0x4002DC4")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x857F8C", Offset = "0x857F8C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x857F8C", Offset = "0x857F8C")]
	public UndefinedSchemaIdHandling UndefinedSchemaIdHandling
	{
		[Token(Token = "0x60039EE")]
		[Address(RVA = "0xDFEF8C", Offset = "0xDFEF8C", VA = "0xDFEF8C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x857FC8", Offset = "0x857FC8")]
		get
		{
			return default;
		}
		[Token(Token = "0x60039EF")]
		[Address(RVA = "0xDFEF94", Offset = "0xDFEF94", VA = "0xDFEF94")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x857FD8", Offset = "0x857FD8")]
		set
		{
		}
	}

	[Token(Token = "0x17000716")]
	public IContractResolver ContractResolver
	{
		[Token(Token = "0x60039F0")]
		[Address(RVA = "0xDFEF9C", Offset = "0xDFEF9C", VA = "0xDFEF9C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60039F1")]
		[Address(RVA = "0xDFF078", Offset = "0xDFF078", VA = "0xDFF078")]
		set
		{
		}
	}

	[Token(Token = "0x17000717")]
	private JsonSchema CurrentSchema
	{
		[Token(Token = "0x60039F2")]
		[Address(RVA = "0xDFF080", Offset = "0xDFF080", VA = "0xDFF080")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60039ED")]
	[Address(RVA = "0xDFEF1C", Offset = "0xDFEF1C", VA = "0xDFEF1C")]
	public JsonSchemaGenerator()
	{
	}

	[Token(Token = "0x60039F3")]
	[Address(RVA = "0xDFF088", Offset = "0xDFF088", VA = "0xDFF088")]
	private void Push(TypeSchema typeSchema)
	{
	}

	[Token(Token = "0x60039F4")]
	[Address(RVA = "0xDFF1F8", Offset = "0xDFF1F8", VA = "0xDFF1F8")]
	private TypeSchema Pop()
	{
		return null;
	}

	[Token(Token = "0x60039F5")]
	[Address(RVA = "0xDFF454", Offset = "0xDFF454", VA = "0xDFF454")]
	public JsonSchema Generate(Type type)
	{
		return null;
	}

	[Token(Token = "0x60039F6")]
	[Address(RVA = "0xDFF584", Offset = "0xDFF584", VA = "0xDFF584")]
	public JsonSchema Generate(Type type, JsonSchemaResolver resolver)
	{
		return null;
	}

	[Token(Token = "0x60039F7")]
	[Address(RVA = "0xDFF58C", Offset = "0xDFF58C", VA = "0xDFF58C")]
	public JsonSchema Generate(Type type, bool rootSchemaNullable)
	{
		return null;
	}

	[Token(Token = "0x60039F8")]
	[Address(RVA = "0xDFF4C8", Offset = "0xDFF4C8", VA = "0xDFF4C8")]
	public JsonSchema Generate(Type type, JsonSchemaResolver resolver, bool rootSchemaNullable)
	{
		return null;
	}

	[Token(Token = "0x60039F9")]
	[Address(RVA = "0xE007E4", Offset = "0xE007E4", VA = "0xE007E4")]
	private string GetTitle(Type type)
	{
		return null;
	}

	[Token(Token = "0x60039FA")]
	[Address(RVA = "0xE008C0", Offset = "0xE008C0", VA = "0xE008C0")]
	private string GetDescription(Type type)
	{
		return null;
	}

	[Token(Token = "0x60039FB")]
	[Address(RVA = "0xE009DC", Offset = "0xE009DC", VA = "0xE009DC")]
	private string GetTypeId(Type type, bool explicitOnly)
	{
		return null;
	}

	[Token(Token = "0x60039FC")]
	[Address(RVA = "0xDFF604", Offset = "0xDFF604", VA = "0xDFF604")]
	private JsonSchema GenerateInternal(Type type, Required valueRequired, bool required)
	{
		return null;
	}

	[Token(Token = "0x60039FD")]
	[Address(RVA = "0xE00CD4", Offset = "0xE00CD4", VA = "0xE00CD4")]
	private JsonSchemaType AddNullType(JsonSchemaType type, Required valueRequired)
	{
		return default;
	}

	[Token(Token = "0x60039FE")]
	[Address(RVA = "0xE01438", Offset = "0xE01438", VA = "0xE01438")]
	private bool HasFlag(DefaultValueHandling value, DefaultValueHandling flag)
	{
		return default;
	}

	[Token(Token = "0x60039FF")]
	[Address(RVA = "0xE00F68", Offset = "0xE00F68", VA = "0xE00F68")]
	private void GenerateObjectSchema(Type type, JsonObjectContract contract)
	{
	}

	[Token(Token = "0x6003A00")]
	[Address(RVA = "0xE0140C", Offset = "0xE0140C", VA = "0xE0140C")]
	private void GenerateISerializableContract(Type type, JsonISerializableContract contract)
	{
	}

	[Token(Token = "0x6003A01")]
	[Address(RVA = "0xE00B44", Offset = "0xE00B44", VA = "0xE00B44")]
	internal static bool HasFlag(JsonSchemaType? value, JsonSchemaType flag)
	{
		return default;
	}

	[Token(Token = "0x6003A02")]
	[Address(RVA = "0xE00CE4", Offset = "0xE00CE4", VA = "0xE00CE4")]
	private JsonSchemaType GetJsonSchemaType(Type type, Required valueRequired)
	{
		return default;
	}
}
