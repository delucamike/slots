using System;
using Il2CppDummyDll;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x2000931")]
public class JsonArrayContract : JsonContract
{
	[Token(Token = "0x4002E1B")]
	[FieldOffset(Offset = "0x79")]
	private readonly bool _isCollectionItemTypeNullableType;

	[Token(Token = "0x4002E1C")]
	[FieldOffset(Offset = "0x80")]
	private readonly Type _genericCollectionDefinitionType;

	[Token(Token = "0x4002E1D")]
	[FieldOffset(Offset = "0x88")]
	private Type _genericWrapperType;

	[Token(Token = "0x4002E1E")]
	[FieldOffset(Offset = "0x90")]
	private MethodCall<object, object> _genericWrapperCreator;

	[Token(Token = "0x17000740")]
	[field: Token(Token = "0x4002E19")]
	[field: FieldOffset(Offset = "0x70")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858EA8", Offset = "0x858EA8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x858EA8", Offset = "0x858EA8")]
	internal Type CollectionItemType
	{
		[Token(Token = "0x6003ABD")]
		[Address(RVA = "0xBA86B8", Offset = "0xBA86B8", VA = "0xBA86B8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858F20", Offset = "0x858F20")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003ABE")]
		[Address(RVA = "0xBA8404", Offset = "0xBA8404", VA = "0xBA8404")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858F30", Offset = "0x858F30")]
		private set
		{
		}
	}

	[Token(Token = "0x17000741")]
	[field: Token(Token = "0x4002E1A")]
	[field: FieldOffset(Offset = "0x78")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858EE4", Offset = "0x858EE4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x858EE4", Offset = "0x858EE4")]
	public bool IsMultidimensionalArray
	{
		[Token(Token = "0x6003ABF")]
		[Address(RVA = "0xBA8A8C", Offset = "0xBA8A8C", VA = "0xBA8A8C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858F40", Offset = "0x858F40")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003AC0")]
		[Address(RVA = "0xBA8A80", Offset = "0xBA8A80", VA = "0xBA8A80")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858F50", Offset = "0x858F50")]
		private set
		{
		}
	}

	[Token(Token = "0x6003ABC")]
	[Address(RVA = "0xBA7D74", Offset = "0xBA7D74", VA = "0xBA7D74")]
	public JsonArrayContract(Type underlyingType)
	{
	}

	[Token(Token = "0x6003AC1")]
	[Address(RVA = "0xBA8A94", Offset = "0xBA8A94", VA = "0xBA8A94")]
	internal IWrappedCollection CreateWrapper(object list)
	{
		return null;
	}

	[Token(Token = "0x6003AC2")]
	[Address(RVA = "0xBA8F28", Offset = "0xBA8F28", VA = "0xBA8F28")]
	private void EnsureGenericWrapperCreator()
	{
	}

	[Token(Token = "0x6003AC3")]
	[Address(RVA = "0xBA879C", Offset = "0xBA879C", VA = "0xBA879C")]
	private bool IsTypeGenericCollectionInterface(Type type)
	{
		return default;
	}
}
