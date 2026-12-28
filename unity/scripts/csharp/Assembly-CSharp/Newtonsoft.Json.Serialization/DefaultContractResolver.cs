using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x2000928")]
public class DefaultContractResolver : IContractResolver
{
	[Token(Token = "0x4002E00")]
	[FieldOffset(Offset = "0x0")]
	private static readonly IContractResolver _instance;

	[Token(Token = "0x4002E01")]
	[FieldOffset(Offset = "0x8")]
	private static readonly IList<JsonConverter> BuiltInConverters;

	[Token(Token = "0x4002E02")]
	[FieldOffset(Offset = "0x10")]
	private static Dictionary<ResolverContractKey, JsonContract> _sharedContractCache;

	[Token(Token = "0x4002E03")]
	[FieldOffset(Offset = "0x18")]
	private static readonly object _typeContractCacheLock;

	[Token(Token = "0x4002E04")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<ResolverContractKey, JsonContract> _instanceContractCache;

	[Token(Token = "0x4002E05")]
	[FieldOffset(Offset = "0x18")]
	private readonly bool _sharedCache;

	[Token(Token = "0x4002E08")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858B60", Offset = "0x858B60")]
	private static Func<MemberInfo, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002E09")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858B70", Offset = "0x858B70")]
	private static Func<MemberInfo, bool> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x4002E0A")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858B80", Offset = "0x858B80")]
	private static Func<ConstructorInfo, bool> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x4002E0B")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858B90", Offset = "0x858B90")]
	private static Func<ConstructorInfo, bool> _003C_003Ef__am_0024cache3;

	[Token(Token = "0x4002E0C")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858BA0", Offset = "0x858BA0")]
	private static Func<JsonProperty, int> _003C_003Ef__am_0024cache4;

	[Token(Token = "0x17000736")]
	internal static IContractResolver Instance
	{
		[Token(Token = "0x6003A6D")]
		[Address(RVA = "0xDFF010", Offset = "0xDFF010", VA = "0xDFF010")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000737")]
	public bool DynamicCodeGeneration
	{
		[Token(Token = "0x6003A6E")]
		[Address(RVA = "0xE04D18", Offset = "0xE04D18", VA = "0xE04D18")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000738")]
	[field: Token(Token = "0x4002E06")]
	[field: FieldOffset(Offset = "0x1C")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858AE8", Offset = "0x858AE8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x858AE8", Offset = "0x858AE8")]
	public BindingFlags DefaultMembersSearchFlags
	{
		[Token(Token = "0x6003A6F")]
		[Address(RVA = "0xE04D7C", Offset = "0xE04D7C", VA = "0xE04D7C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858BB0", Offset = "0x858BB0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003A70")]
		[Address(RVA = "0xE04D10", Offset = "0xE04D10", VA = "0xE04D10")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858BC0", Offset = "0x858BC0")]
		set
		{
		}
	}

	[Token(Token = "0x17000739")]
	[field: Token(Token = "0x4002E07")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858B24", Offset = "0x858B24")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x858B24", Offset = "0x858B24")]
	public bool SerializeCompilerGeneratedMembers
	{
		[Token(Token = "0x6003A71")]
		[Address(RVA = "0xE04D84", Offset = "0xE04D84", VA = "0xE04D84")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858BD0", Offset = "0x858BD0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003A72")]
		[Address(RVA = "0xE04D8C", Offset = "0xE04D8C", VA = "0xE04D8C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858BE0", Offset = "0x858BE0")]
		set
		{
		}
	}

	[Token(Token = "0x6003A6B")]
	[Address(RVA = "0xE04CE0", Offset = "0xE04CE0", VA = "0xE04CE0")]
	public DefaultContractResolver()
	{
	}

	[Token(Token = "0x6003A6C")]
	[Address(RVA = "0xE04C9C", Offset = "0xE04C9C", VA = "0xE04C9C")]
	public DefaultContractResolver(bool shareCache)
	{
	}

	[Token(Token = "0x6003A73")]
	[Address(RVA = "0xE04D98", Offset = "0xE04D98", VA = "0xE04D98")]
	private Dictionary<ResolverContractKey, JsonContract> GetCache()
	{
		return null;
	}

	[Token(Token = "0x6003A74")]
	[Address(RVA = "0xE04E18", Offset = "0xE04E18", VA = "0xE04E18")]
	private void UpdateCache(Dictionary<ResolverContractKey, JsonContract> cache)
	{
	}

	[Token(Token = "0x6003A75")]
	[Address(RVA = "0xE04EA0", Offset = "0xE04EA0", VA = "0xE04EA0", Slot = "5")]
	public virtual JsonContract ResolveContract(Type type)
	{
		return null;
	}

	[Token(Token = "0x6003A76")]
	[Address(RVA = "0xE050CC", Offset = "0xE050CC", VA = "0xE050CC", Slot = "6")]
	protected virtual List<MemberInfo> GetSerializableMembers(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003A77")]
	[Address(RVA = "0xE05634", Offset = "0xE05634", VA = "0xE05634")]
	private bool ShouldSerializeEntityMember(MemberInfo memberInfo)
	{
		return default;
	}

	[Token(Token = "0x6003A78")]
	[Address(RVA = "0xE0578C", Offset = "0xE0578C", VA = "0xE0578C", Slot = "7")]
	protected virtual JsonObjectContract CreateObjectContract(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003A79")]
	[Address(RVA = "0xE05E68", Offset = "0xE05E68", VA = "0xE05E68")]
	private ConstructorInfo GetAttributeConstructor(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003A7A")]
	[Address(RVA = "0xE06170", Offset = "0xE06170", VA = "0xE06170")]
	private ConstructorInfo GetParametrizedConstructor(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003A7B")]
	[Address(RVA = "0xE062D0", Offset = "0xE062D0", VA = "0xE062D0", Slot = "8")]
	protected virtual IList<JsonProperty> CreateConstructorParameters(ConstructorInfo constructor, JsonPropertyCollection memberProperties)
	{
		return null;
	}

	[Token(Token = "0x6003A7C")]
	[Address(RVA = "0xE0647C", Offset = "0xE0647C", VA = "0xE0647C", Slot = "9")]
	protected virtual JsonProperty CreatePropertyFromConstructorParameter(JsonProperty matchingMemberProperty, ParameterInfo parameterInfo)
	{
		return null;
	}

	[Token(Token = "0x6003A7D")]
	[Address(RVA = "0xE07050", Offset = "0xE07050", VA = "0xE07050", Slot = "10")]
	protected virtual JsonConverter ResolveContractConverter(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003A7E")]
	[Address(RVA = "0xE070C0", Offset = "0xE070C0", VA = "0xE070C0")]
	private Func<object> GetDefaultCreator(Type createdType)
	{
		return null;
	}

	[Token(Token = "0x6003A7F")]
	[Address(RVA = "0xE05B10", Offset = "0xE05B10", VA = "0xE05B10")]
	private void InitializeContract(JsonContract contract)
	{
	}

	[Token(Token = "0x6003A80")]
	[Address(RVA = "0xE0716C", Offset = "0xE0716C", VA = "0xE0716C")]
	private void ResolveCallbackMethods(JsonContract contract, Type t)
	{
	}

	[Token(Token = "0x6003A81")]
	[Address(RVA = "0xE072AC", Offset = "0xE072AC", VA = "0xE072AC")]
	private void GetCallbackMethodsForType(Type type, out MethodInfo onSerializing, out MethodInfo onSerialized, out MethodInfo onDeserializing, out MethodInfo onDeserialized, out MethodInfo onError)
	{
	}

	[Token(Token = "0x6003A82")]
	[Address(RVA = "0xE0836C", Offset = "0xE0836C", VA = "0xE0836C", Slot = "11")]
	protected virtual JsonDictionaryContract CreateDictionaryContract(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003A83")]
	[Address(RVA = "0xE0843C", Offset = "0xE0843C", VA = "0xE0843C", Slot = "12")]
	protected virtual JsonArrayContract CreateArrayContract(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003A84")]
	[Address(RVA = "0xE084B8", Offset = "0xE084B8", VA = "0xE084B8", Slot = "13")]
	protected virtual JsonPrimitiveContract CreatePrimitiveContract(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003A85")]
	[Address(RVA = "0xE08534", Offset = "0xE08534", VA = "0xE08534", Slot = "14")]
	protected virtual JsonLinqContract CreateLinqContract(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003A86")]
	[Address(RVA = "0xE085B0", Offset = "0xE085B0", VA = "0xE085B0", Slot = "15")]
	protected virtual JsonISerializableContract CreateISerializableContract(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003A87")]
	[Address(RVA = "0xE0884C", Offset = "0xE0884C", VA = "0xE0884C", Slot = "16")]
	protected virtual JsonStringContract CreateStringContract(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003A88")]
	[Address(RVA = "0xE088C8", Offset = "0xE088C8", VA = "0xE088C8", Slot = "17")]
	protected virtual JsonContract CreateContract(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003A89")]
	[Address(RVA = "0xE08BC4", Offset = "0xE08BC4", VA = "0xE08BC4")]
	internal static bool CanConvertToString(Type type)
	{
		return default;
	}

	[Token(Token = "0x6003A8A")]
	[Address(RVA = "0xE07684", Offset = "0xE07684", VA = "0xE07684")]
	private static bool IsValidCallback(MethodInfo method, ParameterInfo[] parameters, Type attributeType, MethodInfo currentCallback, ref Type prevAttributeType)
	{
		return default;
	}

	[Token(Token = "0x6003A8B")]
	[Address(RVA = "0xE08DF8", Offset = "0xE08DF8", VA = "0xE08DF8")]
	internal static string GetClrTypeFullName(Type type)
	{
		return null;
	}

	[Token(Token = "0x6003A8C")]
	[Address(RVA = "0xE08FE8", Offset = "0xE08FE8", VA = "0xE08FE8", Slot = "18")]
	protected virtual IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
	{
		return null;
	}

	[Token(Token = "0x6003A8D")]
	[Address(RVA = "0xE09278", Offset = "0xE09278", VA = "0xE09278", Slot = "19")]
	protected virtual IValueProvider CreateMemberValueProvider(MemberInfo member)
	{
		return null;
	}

	[Token(Token = "0x6003A8E")]
	[Address(RVA = "0xE092DC", Offset = "0xE092DC", VA = "0xE092DC", Slot = "20")]
	protected virtual JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
	{
		return null;
	}

	[Token(Token = "0x6003A8F")]
	[Address(RVA = "0xE06A2C", Offset = "0xE06A2C", VA = "0xE06A2C")]
	private void SetPropertySettingsFromAttributes(JsonProperty property, ICustomAttributeProvider attributeProvider, string name, Type declaringType, MemberSerialization memberSerialization, out bool allowNonPublicAccess, out bool hasExplicitAttribute)
	{
	}

	[Token(Token = "0x6003A90")]
	[Address(RVA = "0xE094C8", Offset = "0xE094C8", VA = "0xE094C8")]
	private Predicate<object> CreateShouldSerializeTest(MemberInfo member)
	{
		return null;
	}

	[Token(Token = "0x6003A91")]
	[Address(RVA = "0xE09710", Offset = "0xE09710", VA = "0xE09710")]
	private void SetIsSpecifiedActions(JsonProperty property, MemberInfo member, bool allowNonPublicAccess)
	{
	}

	[Token(Token = "0x6003A92")]
	[Address(RVA = "0xE09A54", Offset = "0xE09A54", VA = "0xE09A54", Slot = "21")]
	protected internal virtual string ResolvePropertyName(string propertyName)
	{
		return null;
	}

	[Token(Token = "0x6003A94")]
	[Address(RVA = "0xE09BA0", Offset = "0xE09BA0", VA = "0xE09BA0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858BF0", Offset = "0x858BF0")]
	private static bool _003CGetSerializableMembers_003Em__0(MemberInfo m)
	{
		return default;
	}

	[Token(Token = "0x6003A95")]
	[Address(RVA = "0xE09BC4", Offset = "0xE09BC4", VA = "0xE09BC4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858C00", Offset = "0x858C00")]
	private static bool _003CGetSerializableMembers_003Em__1(MemberInfo m)
	{
		return default;
	}

	[Token(Token = "0x6003A96")]
	[Address(RVA = "0xE09BE8", Offset = "0xE09BE8", VA = "0xE09BE8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858C10", Offset = "0x858C10")]
	private static bool _003CCreateObjectContract_003Em__2(ConstructorInfo c)
	{
		return default;
	}

	[Token(Token = "0x6003A97")]
	[Address(RVA = "0xE09C84", Offset = "0xE09C84", VA = "0xE09C84")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858C20", Offset = "0x858C20")]
	private static bool _003CGetAttributeConstructor_003Em__3(ConstructorInfo c)
	{
		return default;
	}

	[Token(Token = "0x6003A98")]
	[Address(RVA = "0xE09D20", Offset = "0xE09D20", VA = "0xE09D20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858C30", Offset = "0x858C30")]
	private static int _003CCreateProperties_003Em__4(JsonProperty p)
	{
		return default;
	}
}
