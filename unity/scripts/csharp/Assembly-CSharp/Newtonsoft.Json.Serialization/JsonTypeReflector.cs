using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.Serialization;
using Il2CppDummyDll;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x2000943")]
internal static class JsonTypeReflector
{
	[Token(Token = "0x4002E62")]
	public const string IdPropertyName = "$id";

	[Token(Token = "0x4002E63")]
	public const string RefPropertyName = "$ref";

	[Token(Token = "0x4002E64")]
	public const string TypePropertyName = "$type";

	[Token(Token = "0x4002E65")]
	public const string ValuePropertyName = "$value";

	[Token(Token = "0x4002E66")]
	public const string ArrayValuesPropertyName = "$values";

	[Token(Token = "0x4002E67")]
	public const string ShouldSerializePrefix = "ShouldSerialize";

	[Token(Token = "0x4002E68")]
	public const string SpecifiedPostfix = "Specified";

	[Token(Token = "0x4002E69")]
	[FieldOffset(Offset = "0x0")]
	private static readonly ThreadSafeStore<ICustomAttributeProvider, Type> JsonConverterTypeCache;

	[Token(Token = "0x4002E6A")]
	[FieldOffset(Offset = "0x8")]
	private static readonly ThreadSafeStore<Type, Type> AssociatedMetadataTypesCache;

	[Token(Token = "0x4002E6B")]
	private const string MetadataTypeAttributeTypeName = "System.ComponentModel.DataAnnotations.MetadataTypeAttribute, System.ComponentModel.DataAnnotations, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	[Token(Token = "0x4002E6C")]
	[FieldOffset(Offset = "0x10")]
	private static Type _cachedMetadataTypeAttributeType;

	[Token(Token = "0x4002E6D")]
	[FieldOffset(Offset = "0x18")]
	private static bool? _dynamicCodeGeneration;

	[Token(Token = "0x4002E6E")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859F94", Offset = "0x859F94")]
	private static Func<ICustomAttributeProvider, Type> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x4002E6F")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859FA4", Offset = "0x859FA4")]
	private static Func<Type, Type> _003C_003Ef__mg_0024cache1;

	[Token(Token = "0x1700077E")]
	public static bool DynamicCodeGeneration
	{
		[Token(Token = "0x6003BC7")]
		[Address(RVA = "0xBBBE28", Offset = "0xBBBE28", VA = "0xBBBE28")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700077F")]
	public static ReflectionDelegateFactory ReflectionDelegateFactory
	{
		[Token(Token = "0x6003BC8")]
		[Address(RVA = "0xBA92AC", Offset = "0xBA92AC", VA = "0xBA92AC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6003BB7")]
	[Address(RVA = "0xBBAE88", Offset = "0xBBAE88", VA = "0xBBAE88")]
	public static JsonContainerAttribute GetJsonContainerAttribute(Type type)
	{
		return null;
	}

	[Token(Token = "0x6003BB8")]
	[Address(RVA = "0xBBAEFC", Offset = "0xBBAEFC", VA = "0xBBAEFC")]
	public static JsonObjectAttribute GetJsonObjectAttribute(Type type)
	{
		return null;
	}

	[Token(Token = "0x6003BB9")]
	[Address(RVA = "0xBBAF88", Offset = "0xBBAF88", VA = "0xBBAF88")]
	public static JsonArrayAttribute GetJsonArrayAttribute(Type type)
	{
		return null;
	}

	[Token(Token = "0x6003BBA")]
	[Address(RVA = "0xBBB014", Offset = "0xBBB014", VA = "0xBBB014")]
	public static DataContractAttribute GetDataContractAttribute(Type type)
	{
		return null;
	}

	[Token(Token = "0x6003BBB")]
	[Address(RVA = "0xBBB0D0", Offset = "0xBBB0D0", VA = "0xBBB0D0")]
	public static DataMemberAttribute GetDataMemberAttribute(MemberInfo memberInfo)
	{
		return null;
	}

	[Token(Token = "0x6003BBC")]
	[Address(RVA = "0xBBB658", Offset = "0xBBB658", VA = "0xBBB658")]
	public static MemberSerialization GetObjectMemberSerialization(Type objectType)
	{
		return default;
	}

	[Token(Token = "0x6003BBD")]
	[Address(RVA = "0xBBB6FC", Offset = "0xBBB6FC", VA = "0xBBB6FC")]
	private static Type GetJsonConverterType(ICustomAttributeProvider attributeProvider)
	{
		return null;
	}

	[Token(Token = "0x6003BBE")]
	[Address(RVA = "0xBBB784", Offset = "0xBBB784", VA = "0xBBB784")]
	private static Type GetJsonConverterTypeFromAttribute(ICustomAttributeProvider attributeProvider)
	{
		return null;
	}

	[Token(Token = "0x6003BBF")]
	[Address(RVA = "0xBBB814", Offset = "0xBBB814", VA = "0xBBB814")]
	public static JsonConverter GetJsonConverter(ICustomAttributeProvider attributeProvider, Type targetConvertedType)
	{
		return null;
	}

	[Token(Token = "0x6003BC0")]
	[Address(RVA = "0xBBBA94", Offset = "0xBBBA94", VA = "0xBBBA94")]
	public static TypeConverter GetTypeConverter(Type type)
	{
		return null;
	}

	[Token(Token = "0x6003BC1")]
	[Address(RVA = "0xBBBB00", Offset = "0xBBBB00", VA = "0xBBBB00")]
	private static Type GetAssociatedMetadataType(Type type)
	{
		return null;
	}

	[Token(Token = "0x6003BC2")]
	[Address(RVA = "0xBBBB88", Offset = "0xBBBB88", VA = "0xBBBB88")]
	private static Type GetAssociateMetadataTypeFromAttribute(Type type)
	{
		return null;
	}

	[Token(Token = "0x6003BC3")]
	[Address(RVA = "0xBBBCD0", Offset = "0xBBBCD0", VA = "0xBBBCD0")]
	private static Type GetMetadataTypeAttributeType()
	{
		return null;
	}

	[Token(Token = "0x6003BC4")]
	private static T GetAttribute<T>(Type type) where T : Attribute
	{
		return null;
	}

	[Token(Token = "0x6003BC5")]
	private static T GetAttribute<T>(MemberInfo memberInfo) where T : Attribute
	{
		return null;
	}

	[Token(Token = "0x6003BC6")]
	public static T GetAttribute<T>(ICustomAttributeProvider attributeProvider) where T : Attribute
	{
		return null;
	}
}
