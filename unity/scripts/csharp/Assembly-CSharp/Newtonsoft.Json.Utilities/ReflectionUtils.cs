using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000964")]
internal static class ReflectionUtils
{
	[Token(Token = "0x4002E9B")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A470", Offset = "0x85A470")]
	private static Func<MemberInfo, string> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002E9C")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A480", Offset = "0x85A480")]
	private static Func<IGrouping<string, MemberInfo>, _003C_003E__AnonType1<int, IEnumerable<MemberInfo>>> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x4002E9D")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A490", Offset = "0x85A490")]
	private static Func<Type, IList<object>, object> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x4002E9E")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A4A0", Offset = "0x85A4A0")]
	private static Func<ParameterInfo, Type> _003C_003Ef__am_0024cache3;

	[Token(Token = "0x4002E9F")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A4B0", Offset = "0x85A4B0")]
	private static Func<FieldInfo, bool> _003C_003Ef__am_0024cache4;

	[Token(Token = "0x6003CD6")]
	[Address(RVA = "0xBBB340", Offset = "0xBBB340", VA = "0xBBB340")]
	public static bool IsVirtual(this PropertyInfo propertyInfo)
	{
		return default;
	}

	[Token(Token = "0x6003CD7")]
	[Address(RVA = "0xBB1AC8", Offset = "0xBB1AC8", VA = "0xBB1AC8")]
	public static Type GetObjectType(object v)
	{
		return null;
	}

	[Token(Token = "0x6003CD8")]
	[Address(RVA = "0xBC3648", Offset = "0xBC3648", VA = "0xBC3648")]
	public static string GetTypeName(Type t, FormatterAssemblyStyle assemblyFormat)
	{
		return null;
	}

	[Token(Token = "0x6003CD9")]
	[Address(RVA = "0xBB9D6C", Offset = "0xBB9D6C", VA = "0xBB9D6C")]
	public static string GetTypeName(Type t, FormatterAssemblyStyle assemblyFormat, SerializationBinder binder)
	{
		return null;
	}

	[Token(Token = "0x6003CDA")]
	[Address(RVA = "0xBC364C", Offset = "0xBC364C", VA = "0xBC364C")]
	private static string RemoveAssemblyDetails(string fullyQualifiedTypeName)
	{
		return null;
	}

	[Token(Token = "0x6003CDB")]
	[Address(RVA = "0xBBE80C", Offset = "0xBBE80C", VA = "0xBBE80C")]
	public static bool IsInstantiatableType(Type t)
	{
		return default;
	}

	[Token(Token = "0x6003CDC")]
	[Address(RVA = "0xBC37FC", Offset = "0xBC37FC", VA = "0xBC37FC")]
	public static bool HasDefaultConstructor(Type t)
	{
		return default;
	}

	[Token(Token = "0x6003CDD")]
	[Address(RVA = "0xBC3804", Offset = "0xBC3804", VA = "0xBC3804")]
	public static bool HasDefaultConstructor(Type t, bool nonPublic)
	{
		return default;
	}

	[Token(Token = "0x6003CDE")]
	[Address(RVA = "0xBC3938", Offset = "0xBC3938", VA = "0xBC3938")]
	public static ConstructorInfo GetDefaultConstructor(Type t)
	{
		return null;
	}

	[Token(Token = "0x6003CDF")]
	[Address(RVA = "0xBC389C", Offset = "0xBC389C", VA = "0xBC389C")]
	public static ConstructorInfo GetDefaultConstructor(Type t, bool nonPublic)
	{
		return null;
	}

	[Token(Token = "0x6003CE0")]
	[Address(RVA = "0xBBFF44", Offset = "0xBBFF44", VA = "0xBBFF44")]
	public static bool IsNullable(Type t)
	{
		return default;
	}

	[Token(Token = "0x6003CE1")]
	[Address(RVA = "0xBA86C0", Offset = "0xBA86C0", VA = "0xBA86C0")]
	public static bool IsNullableType(Type t)
	{
		return default;
	}

	[Token(Token = "0x6003CE2")]
	[Address(RVA = "0xBC3940", Offset = "0xBC3940", VA = "0xBC3940")]
	public static Type EnsureNotNullableType(Type t)
	{
		return null;
	}

	[Token(Token = "0x6003CE3")]
	[Address(RVA = "0xBC3980", Offset = "0xBC3980", VA = "0xBC3980")]
	public static bool IsUnitializedValue(object value)
	{
		return default;
	}

	[Token(Token = "0x6003CE4")]
	[Address(RVA = "0xBC39D4", Offset = "0xBC39D4", VA = "0xBC39D4")]
	public static object CreateUnitializedValue(Type type)
	{
		return null;
	}

	[Token(Token = "0x6003CE5")]
	[Address(RVA = "0xBC3C94", Offset = "0xBC3C94", VA = "0xBC3C94")]
	public static bool IsPropertyIndexed(PropertyInfo property)
	{
		return default;
	}

	[Token(Token = "0x6003CE6")]
	[Address(RVA = "0xBBDD74", Offset = "0xBBDD74", VA = "0xBBDD74")]
	public static bool ImplementsGenericDefinition(Type type, Type genericInterfaceDefinition)
	{
		return default;
	}

	[Token(Token = "0x6003CE7")]
	[Address(RVA = "0xBA8148", Offset = "0xBA8148", VA = "0xBA8148")]
	public static bool ImplementsGenericDefinition(Type type, Type genericInterfaceDefinition, out Type implementingType)
	{
		return default;
	}

	[Token(Token = "0x6003CE8")]
	[Address(RVA = "0xBC3D24", Offset = "0xBC3D24", VA = "0xBC3D24")]
	public static bool AssignableToTypeName(this Type type, string fullTypeName, out Type match)
	{
		return default;
	}

	[Token(Token = "0x6003CE9")]
	[Address(RVA = "0xBC3ED8", Offset = "0xBC3ED8", VA = "0xBC3ED8")]
	public static bool AssignableToTypeName(this Type type, string fullTypeName)
	{
		return default;
	}

	[Token(Token = "0x6003CEA")]
	[Address(RVA = "0xBA9284", Offset = "0xBA9284", VA = "0xBA9284")]
	public static bool InheritsGenericDefinition(Type type, Type genericClassDefinition)
	{
		return default;
	}

	[Token(Token = "0x6003CEB")]
	[Address(RVA = "0xBBE65C", Offset = "0xBBE65C", VA = "0xBBE65C")]
	public static bool InheritsGenericDefinition(Type type, Type genericClassDefinition, out Type implementingType)
	{
		return default;
	}

	[Token(Token = "0x6003CEC")]
	[Address(RVA = "0xBC3F00", Offset = "0xBC3F00", VA = "0xBC3F00")]
	private static bool InheritsGenericDefinitionInternal(Type currentType, Type genericClassDefinition, out Type implementingType)
	{
		return default;
	}

	[Token(Token = "0x6003CED")]
	[Address(RVA = "0xBA8414", Offset = "0xBA8414", VA = "0xBA8414")]
	public static Type GetCollectionItemType(Type type)
	{
		return null;
	}

	[Token(Token = "0x6003CEE")]
	[Address(RVA = "0xBA9CA8", Offset = "0xBA9CA8", VA = "0xBA9CA8")]
	public static void GetDictionaryKeyValueTypes(Type dictionaryType, out Type keyType, out Type valueType)
	{
	}

	[Token(Token = "0x6003CEF")]
	[Address(RVA = "0xBBE634", Offset = "0xBBE634", VA = "0xBBE634")]
	public static Type GetDictionaryValueType(Type dictionaryType)
	{
		return null;
	}

	[Token(Token = "0x6003CF0")]
	[Address(RVA = "0xBBE60C", Offset = "0xBBE60C", VA = "0xBBE60C")]
	public static Type GetDictionaryKeyType(Type dictionaryType)
	{
		return null;
	}

	[Token(Token = "0x6003CF1")]
	public static bool ItemsUnitializedValue<T>(IList<T> list)
	{
		return default;
	}

	[Token(Token = "0x6003CF2")]
	[Address(RVA = "0xBC3FB0", Offset = "0xBC3FB0", VA = "0xBC3FB0")]
	public static Type GetMemberUnderlyingType(MemberInfo member)
	{
		return null;
	}

	[Token(Token = "0x6003CF3")]
	[Address(RVA = "0xBC4330", Offset = "0xBC4330", VA = "0xBC4330")]
	public static bool IsIndexedProperty(MemberInfo member)
	{
		return default;
	}

	[Token(Token = "0x6003CF4")]
	[Address(RVA = "0xBC43D0", Offset = "0xBC43D0", VA = "0xBC43D0")]
	public static bool IsIndexedProperty(PropertyInfo property)
	{
		return default;
	}

	[Token(Token = "0x6003CF5")]
	[Address(RVA = "0xBBC24C", Offset = "0xBBC24C", VA = "0xBBC24C")]
	public static object GetMemberValue(MemberInfo member, object target)
	{
		return null;
	}

	[Token(Token = "0x6003CF6")]
	[Address(RVA = "0xBBCA64", Offset = "0xBBCA64", VA = "0xBBCA64")]
	public static void SetMemberValue(MemberInfo member, object target, object value)
	{
	}

	[Token(Token = "0x6003CF7")]
	[Address(RVA = "0xBC4458", Offset = "0xBC4458", VA = "0xBC4458")]
	public static bool CanReadMemberValue(MemberInfo member, bool nonPublic)
	{
		return default;
	}

	[Token(Token = "0x6003CF8")]
	[Address(RVA = "0xBC462C", Offset = "0xBC462C", VA = "0xBC462C")]
	public static bool CanSetMemberValue(MemberInfo member, bool nonPublic, bool canSetReadOnly)
	{
		return default;
	}

	[Token(Token = "0x6003CF9")]
	public static List<MemberInfo> GetFieldsAndProperties<T>(BindingFlags bindingAttr)
	{
		return null;
	}

	[Token(Token = "0x6003CFA")]
	[Address(RVA = "0xBC482C", Offset = "0xBC482C", VA = "0xBC482C")]
	public static List<MemberInfo> GetFieldsAndProperties(Type type, BindingFlags bindingAttr)
	{
		return null;
	}

	[Token(Token = "0x6003CFB")]
	[Address(RVA = "0xBC5080", Offset = "0xBC5080", VA = "0xBC5080")]
	private static bool IsOverridenGenericMember(MemberInfo memberInfo, BindingFlags bindingAttr)
	{
		return default;
	}

	[Token(Token = "0x6003CFC")]
	public static T GetAttribute<T>(ICustomAttributeProvider attributeProvider) where T : Attribute
	{
		return null;
	}

	[Token(Token = "0x6003CFD")]
	public static T GetAttribute<T>(ICustomAttributeProvider attributeProvider, bool inherit) where T : Attribute
	{
		return null;
	}

	[Token(Token = "0x6003CFE")]
	public static T[] GetAttributes<T>(ICustomAttributeProvider attributeProvider, bool inherit) where T : Attribute
	{
		return null;
	}

	[Token(Token = "0x6003CFF")]
	[Address(RVA = "0xBC5214", Offset = "0xBC5214", VA = "0xBC5214")]
	public static string GetNameAndAssessmblyName(Type t)
	{
		return null;
	}

	[Token(Token = "0x6003D00")]
	[Address(RVA = "0xBA88EC", Offset = "0xBA88EC", VA = "0xBA88EC")]
	public static Type MakeGenericType(Type genericTypeDefinition, params Type[] innerTypes)
	{
		return null;
	}

	[Token(Token = "0x6003D01")]
	[Address(RVA = "0xBBD9D8", Offset = "0xBBD9D8", VA = "0xBBD9D8")]
	public static object CreateGeneric(Type genericTypeDefinition, Type innerType, params object[] args)
	{
		return null;
	}

	[Token(Token = "0x6003D02")]
	[Address(RVA = "0xBC53B4", Offset = "0xBC53B4", VA = "0xBC53B4")]
	public static object CreateGeneric(Type genericTypeDefinition, IList<Type> innerTypes, params object[] args)
	{
		return null;
	}

	[Token(Token = "0x6003D03")]
	[Address(RVA = "0xBBE000", Offset = "0xBBE000", VA = "0xBBE000")]
	public static object CreateGeneric(Type genericTypeDefinition, IList<Type> innerTypes, Func<Type, IList<object>, object> instanceCreator, params object[] args)
	{
		return null;
	}

	[Token(Token = "0x6003D04")]
	[Address(RVA = "0xBC5480", Offset = "0xBC5480", VA = "0xBC5480")]
	public static bool IsCompatibleValue(object value, Type type)
	{
		return default;
	}

	[Token(Token = "0x6003D05")]
	[Address(RVA = "0xBBEBE0", Offset = "0xBBEBE0", VA = "0xBBEBE0")]
	public static object CreateInstance(Type type, params object[] args)
	{
		return null;
	}

	[Token(Token = "0x6003D06")]
	[Address(RVA = "0xBB0974", Offset = "0xBB0974", VA = "0xBB0974")]
	public static void SplitFullyQualifiedTypeName(string fullyQualifiedTypeName, out string typeName, out string assemblyName)
	{
	}

	[Token(Token = "0x6003D07")]
	[Address(RVA = "0xBC54E0", Offset = "0xBC54E0", VA = "0xBC54E0")]
	private static int? GetAssemblyDelimiterIndex(string fullyQualifiedTypeName)
	{
		return null;
	}

	[Token(Token = "0x6003D08")]
	[Address(RVA = "0xBBB3F0", Offset = "0xBBB3F0", VA = "0xBBB3F0")]
	public static MemberInfo GetMemberInfoFromType(Type targetType, MemberInfo memberInfo)
	{
		return null;
	}

	[Token(Token = "0x6003D09")]
	[Address(RVA = "0xBC4DA0", Offset = "0xBC4DA0", VA = "0xBC4DA0")]
	public static IEnumerable<FieldInfo> GetFields(Type targetType, BindingFlags bindingAttr)
	{
		return null;
	}

	[Token(Token = "0x6003D0A")]
	[Address(RVA = "0xBC55D4", Offset = "0xBC55D4", VA = "0xBC55D4")]
	private static void GetChildPrivateFields(IList<MemberInfo> initialFields, Type targetType, BindingFlags bindingAttr)
	{
	}

	[Token(Token = "0x6003D0B")]
	[Address(RVA = "0xBC4E74", Offset = "0xBC4E74", VA = "0xBC4E74")]
	public static IEnumerable<PropertyInfo> GetProperties(Type targetType, BindingFlags bindingAttr)
	{
		return null;
	}

	[Token(Token = "0x6003D0C")]
	[Address(RVA = "0xBC5740", Offset = "0xBC5740", VA = "0xBC5740")]
	public static BindingFlags RemoveFlag(this BindingFlags bindingAttr, BindingFlags flag)
	{
		return default;
	}

	[Token(Token = "0x6003D0D")]
	[Address(RVA = "0xBC5754", Offset = "0xBC5754", VA = "0xBC5754")]
	private static void GetChildPrivateProperties(IList<PropertyInfo> initialProperties, Type targetType, BindingFlags bindingAttr)
	{
	}

	[Token(Token = "0x6003D0E")]
	[Address(RVA = "0xBC59E4", Offset = "0xBC59E4", VA = "0xBC59E4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A550", Offset = "0x85A550")]
	private static string _003CGetFieldsAndProperties_003Em__0(MemberInfo m)
	{
		return null;
	}

	[Token(Token = "0x6003D0F")]
	[Address(RVA = "0xBC5A14", Offset = "0xBC5A14", VA = "0xBC5A14")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A560", Offset = "0x85A560")]
	private static _003C_003E__AnonType1<int, IEnumerable<MemberInfo>> _003CGetFieldsAndProperties_003Em__1(IGrouping<string, MemberInfo> g)
	{
		return null;
	}

	[Token(Token = "0x6003D10")]
	[Address(RVA = "0xBC5AC8", Offset = "0xBC5AC8", VA = "0xBC5AC8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A570", Offset = "0x85A570")]
	private static object _003CCreateGeneric_003Em__2(Type t, IList<object> a)
	{
		return null;
	}

	[Token(Token = "0x6003D11")]
	[Address(RVA = "0xBC5B34", Offset = "0xBC5B34", VA = "0xBC5B34")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A580", Offset = "0x85A580")]
	private static Type _003CGetMemberInfoFromType_003Em__3(ParameterInfo p)
	{
		return null;
	}

	[Token(Token = "0x6003D12")]
	[Address(RVA = "0xBC5B64", Offset = "0xBC5B64", VA = "0xBC5B64")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A590", Offset = "0x85A590")]
	private static bool _003CGetChildPrivateFields_003Em__4(FieldInfo f)
	{
		return default;
	}
}
