using System;
using Il2CppDummyDll;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x2000933")]
public class JsonDictionaryContract : JsonContract
{
	[Token(Token = "0x4002E2E")]
	[FieldOffset(Offset = "0x88")]
	private readonly bool _isDictionaryValueTypeNullableType;

	[Token(Token = "0x4002E2F")]
	[FieldOffset(Offset = "0x90")]
	private readonly Type _genericCollectionDefinitionType;

	[Token(Token = "0x4002E30")]
	[FieldOffset(Offset = "0x98")]
	private Type _genericWrapperType;

	[Token(Token = "0x4002E31")]
	[FieldOffset(Offset = "0xA0")]
	private MethodCall<object, object> _genericWrapperCreator;

	[Token(Token = "0x1700074E")]
	[field: Token(Token = "0x4002E2B")]
	[field: FieldOffset(Offset = "0x70")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8593B0", Offset = "0x8593B0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8593B0", Offset = "0x8593B0")]
	public Func<string, string> PropertyNameResolver
	{
		[Token(Token = "0x6003AE3")]
		[Address(RVA = "0xBAA028", Offset = "0xBAA028", VA = "0xBAA028")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859464", Offset = "0x859464")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003AE4")]
		[Address(RVA = "0xBAA030", Offset = "0xBAA030", VA = "0xBAA030")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859474", Offset = "0x859474")]
		set
		{
		}
	}

	[Token(Token = "0x1700074F")]
	[field: Token(Token = "0x4002E2C")]
	[field: FieldOffset(Offset = "0x78")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8593EC", Offset = "0x8593EC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8593EC", Offset = "0x8593EC")]
	internal Type DictionaryKeyType
	{
		[Token(Token = "0x6003AE5")]
		[Address(RVA = "0xBAA038", Offset = "0xBAA038", VA = "0xBAA038")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859484", Offset = "0x859484")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003AE6")]
		[Address(RVA = "0xBA9F48", Offset = "0xBA9F48", VA = "0xBA9F48")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859494", Offset = "0x859494")]
		private set
		{
		}
	}

	[Token(Token = "0x17000750")]
	[field: Token(Token = "0x4002E2D")]
	[field: FieldOffset(Offset = "0x80")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859428", Offset = "0x859428")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x859428", Offset = "0x859428")]
	internal Type DictionaryValueType
	{
		[Token(Token = "0x6003AE7")]
		[Address(RVA = "0xBA9F58", Offset = "0xBA9F58", VA = "0xBA9F58")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8594A4", Offset = "0x8594A4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003AE8")]
		[Address(RVA = "0xBA9F50", Offset = "0xBA9F50", VA = "0xBA9F50")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8594B4", Offset = "0x8594B4")]
		private set
		{
		}
	}

	[Token(Token = "0x6003AE2")]
	[Address(RVA = "0xBA99B0", Offset = "0xBA99B0", VA = "0xBA99B0")]
	public JsonDictionaryContract(Type underlyingType)
	{
	}

	[Token(Token = "0x6003AE9")]
	[Address(RVA = "0xBAA040", Offset = "0xBAA040", VA = "0xBAA040")]
	internal IWrappedDictionary CreateWrapper(object dictionary)
	{
		return null;
	}

	[Token(Token = "0x6003AEA")]
	[Address(RVA = "0xBA9F60", Offset = "0xBA9F60", VA = "0xBA9F60")]
	private bool IsTypeGenericDictionaryInterface(Type type)
	{
		return default;
	}
}
