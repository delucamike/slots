using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Il2CppDummyDll;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x200093D")]
internal class JsonSerializerInternalReader : JsonSerializerInternalBase
{
	[Token(Token = "0x200093E")]
	internal enum PropertyPresence
	{
		[Token(Token = "0x4002E5A")]
		None,
		[Token(Token = "0x4002E5B")]
		Null,
		[Token(Token = "0x4002E5C")]
		Value
	}

	[Token(Token = "0x4002E52")]
	[FieldOffset(Offset = "0x28")]
	private JsonSerializerProxy _internalSerializer;

	[Token(Token = "0x4002E53")]
	[FieldOffset(Offset = "0x30")]
	private JsonFormatterConverter _formatterConverter;

	[Token(Token = "0x4002E54")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859ED4", Offset = "0x859ED4")]
	private static Func<ParameterInfo, ParameterInfo> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4002E55")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859EE4", Offset = "0x859EE4")]
	private static Func<ParameterInfo, object> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x4002E56")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859EF4", Offset = "0x859EF4")]
	private static Func<KeyValuePair<ParameterInfo, object>, string> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x4002E57")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859F04", Offset = "0x859F04")]
	private static Func<JsonProperty, JsonProperty> _003C_003Ef__am_0024cache3;

	[Token(Token = "0x4002E58")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859F14", Offset = "0x859F14")]
	private static Func<JsonProperty, PropertyPresence> _003C_003Ef__am_0024cache4;

	[Token(Token = "0x6003B49")]
	[Address(RVA = "0xBAB7A0", Offset = "0xBAB7A0", VA = "0xBAB7A0")]
	public JsonSerializerInternalReader(JsonSerializer serializer)
	{
	}

	[Token(Token = "0x6003B4A")]
	[Address(RVA = "0xBAB7A4", Offset = "0xBAB7A4", VA = "0xBAB7A4")]
	public void Populate(JsonReader reader, object target)
	{
	}

	[Token(Token = "0x6003B4B")]
	[Address(RVA = "0xBAE510", Offset = "0xBAE510", VA = "0xBAE510")]
	private JsonContract GetContractSafe(Type type)
	{
		return null;
	}

	[Token(Token = "0x6003B4C")]
	[Address(RVA = "0xBAE608", Offset = "0xBAE608", VA = "0xBAE608")]
	private JsonContract GetContractSafe(Type type, object value)
	{
		return null;
	}

	[Token(Token = "0x6003B4D")]
	[Address(RVA = "0xBAE718", Offset = "0xBAE718", VA = "0xBAE718")]
	public object Deserialize(JsonReader reader, Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003B4E")]
	[Address(RVA = "0xBAEB2C", Offset = "0xBAEB2C", VA = "0xBAEB2C")]
	private JsonSerializerProxy GetInternalSerializer()
	{
		return null;
	}

	[Token(Token = "0x6003B4F")]
	[Address(RVA = "0xBAEC18", Offset = "0xBAEC18", VA = "0xBAEC18")]
	private JsonFormatterConverter GetFormatterConverter()
	{
		return null;
	}

	[Token(Token = "0x6003B50")]
	[Address(RVA = "0xBAEC9C", Offset = "0xBAEC9C", VA = "0xBAEC9C")]
	private JToken CreateJToken(JsonReader reader, JsonContract contract)
	{
		return null;
	}

	[Token(Token = "0x6003B51")]
	[Address(RVA = "0xBAEE54", Offset = "0xBAEE54", VA = "0xBAEE54")]
	private JToken CreateJObject(JsonReader reader)
	{
		return null;
	}

	[Token(Token = "0x6003B52")]
	[Address(RVA = "0xBAF010", Offset = "0xBAF010", VA = "0xBAF010")]
	private object CreateValueProperty(JsonReader reader, JsonProperty property, object target, bool gottenCurrentValue, object currentValue)
	{
		return null;
	}

	[Token(Token = "0x6003B53")]
	[Address(RVA = "0xBAEA7C", Offset = "0xBAEA7C", VA = "0xBAEA7C")]
	private object CreateValueNonProperty(JsonReader reader, Type objectType, JsonContract contract)
	{
		return null;
	}

	[Token(Token = "0x6003B54")]
	[Address(RVA = "0xBAF254", Offset = "0xBAF254", VA = "0xBAF254")]
	private object CreateValueInternal(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, object existingValue)
	{
		return null;
	}

	[Token(Token = "0x6003B55")]
	[Address(RVA = "0xBAF1E4", Offset = "0xBAF1E4", VA = "0xBAF1E4")]
	private JsonConverter GetConverter(JsonContract contract, JsonConverter memberConverter)
	{
		return null;
	}

	[Token(Token = "0x6003B56")]
	[Address(RVA = "0xBAF864", Offset = "0xBAF864", VA = "0xBAF864")]
	private object CreateObject(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, object existingValue)
	{
		return null;
	}

	[Token(Token = "0x6003B57")]
	[Address(RVA = "0xBB17A0", Offset = "0xBB17A0", VA = "0xBB17A0")]
	private JsonArrayContract EnsureArrayContract(Type objectType, JsonContract contract)
	{
		return null;
	}

	[Token(Token = "0x6003B58")]
	[Address(RVA = "0xBAC9B0", Offset = "0xBAC9B0", VA = "0xBAC9B0")]
	private void CheckedRead(JsonReader reader)
	{
	}

	[Token(Token = "0x6003B59")]
	[Address(RVA = "0xBB05D4", Offset = "0xBB05D4", VA = "0xBB05D4")]
	private object CreateList(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, object existingValue, string reference)
	{
		return null;
	}

	[Token(Token = "0x6003B5A")]
	[Address(RVA = "0xBB0AC8", Offset = "0xBB0AC8", VA = "0xBB0AC8")]
	private bool HasDefinedType(Type type)
	{
		return default;
	}

	[Token(Token = "0x6003B5B")]
	[Address(RVA = "0xBB0714", Offset = "0xBB0714", VA = "0xBB0714")]
	private object EnsureType(object value, CultureInfo culture, Type targetType)
	{
		return null;
	}

	[Token(Token = "0x6003B5C")]
	[Address(RVA = "0xBB1C2C", Offset = "0xBB1C2C", VA = "0xBB1C2C")]
	private string FormatValueForPrint(object value)
	{
		return null;
	}

	[Token(Token = "0x6003B5D")]
	[Address(RVA = "0xBB1CE4", Offset = "0xBB1CE4", VA = "0xBB1CE4")]
	private void SetPropertyValue(JsonProperty property, JsonReader reader, object target)
	{
	}

	[Token(Token = "0x6003B5E")]
	[Address(RVA = "0xBB21A8", Offset = "0xBB21A8", VA = "0xBB21A8")]
	private bool HasFlag(DefaultValueHandling value, DefaultValueHandling flag)
	{
		return default;
	}

	[Token(Token = "0x6003B5F")]
	[Address(RVA = "0xBB24A0", Offset = "0xBB24A0", VA = "0xBB24A0")]
	private bool ShouldSetPropertyValue(JsonProperty property, object value)
	{
		return default;
	}

	[Token(Token = "0x6003B60")]
	[Address(RVA = "0xBB0BC0", Offset = "0xBB0BC0", VA = "0xBB0BC0")]
	private object CreateAndPopulateDictionary(JsonReader reader, JsonDictionaryContract contract, string id)
	{
		return null;
	}

	[Token(Token = "0x6003B61")]
	[Address(RVA = "0xBACFC4", Offset = "0xBACFC4", VA = "0xBACFC4")]
	private object PopulateDictionary(IWrappedDictionary dictionary, JsonReader reader, JsonDictionaryContract contract, string id)
	{
		return null;
	}

	[Token(Token = "0x6003B62")]
	[Address(RVA = "0xBB19BC", Offset = "0xBB19BC", VA = "0xBB19BC")]
	private object CreateAndPopulateList(JsonReader reader, string reference, JsonArrayContract contract)
	{
		return null;
	}

	[Token(Token = "0x6003B63")]
	[Address(RVA = "0xBB3448", Offset = "0xBB3448", VA = "0xBB3448")]
	private bool ReadForTypeArrayHack(JsonReader reader, Type t)
	{
		return default;
	}

	[Token(Token = "0x6003B64")]
	[Address(RVA = "0xBAC380", Offset = "0xBAC380", VA = "0xBAC380")]
	private object PopulateList(IWrappedCollection wrappedList, JsonReader reader, string reference, JsonArrayContract contract)
	{
		return null;
	}

	[Token(Token = "0x6003B65")]
	[Address(RVA = "0xBB3554", Offset = "0xBB3554", VA = "0xBB3554")]
	private object PopulateMultidimensionalArray(IList list, JsonReader reader, string reference, JsonArrayContract contract)
	{
		return null;
	}

	[Token(Token = "0x6003B66")]
	[Address(RVA = "0xBB11C8", Offset = "0xBB11C8", VA = "0xBB11C8")]
	private object CreateISerializable(JsonReader reader, JsonISerializableContract contract, string id)
	{
		return null;
	}

	[Token(Token = "0x6003B67")]
	[Address(RVA = "0xBB0E14", Offset = "0xBB0E14", VA = "0xBB0E14")]
	private object CreateAndPopulateObject(JsonReader reader, JsonObjectContract contract, string id)
	{
		return null;
	}

	[Token(Token = "0x6003B68")]
	[Address(RVA = "0xBB3D88", Offset = "0xBB3D88", VA = "0xBB3D88")]
	private object CreateObjectFromNonDefaultConstructor(JsonReader reader, JsonObjectContract contract, ConstructorInfo constructorInfo, string id)
	{
		return null;
	}

	[Token(Token = "0x6003B69")]
	[Address(RVA = "0xBB515C", Offset = "0xBB515C", VA = "0xBB515C")]
	private IDictionary<JsonProperty, object> ResolvePropertyAndConstructorValues(JsonObjectContract contract, JsonReader reader, Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6003B6A")]
	[Address(RVA = "0xBAE808", Offset = "0xBAE808", VA = "0xBAE808")]
	private bool ReadForType(JsonReader reader, Type t, JsonConverter propertyConverter)
	{
		return default;
	}

	[Token(Token = "0x6003B6B")]
	[Address(RVA = "0xBAD8A0", Offset = "0xBAD8A0", VA = "0xBAD8A0")]
	private object PopulateObject(object newObject, JsonReader reader, JsonObjectContract contract, string id)
	{
		return null;
	}

	[Token(Token = "0x6003B6C")]
	[Address(RVA = "0xBB564C", Offset = "0xBB564C", VA = "0xBB564C")]
	private void SetPropertyPresence(JsonReader reader, JsonProperty property, Dictionary<JsonProperty, PropertyPresence> requiredProperties)
	{
	}

	[Token(Token = "0x6003B6D")]
	[Address(RVA = "0xBB25DC", Offset = "0xBB25DC", VA = "0xBB25DC")]
	private void HandleError(JsonReader reader, int initialDepth)
	{
	}

	[Token(Token = "0x6003B6E")]
	[Address(RVA = "0xBB570C", Offset = "0xBB570C", VA = "0xBB570C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859F24", Offset = "0x859F24")]
	private static ParameterInfo _003CCreateObjectFromNonDefaultConstructor_003Em__0(ParameterInfo p)
	{
		return null;
	}

	[Token(Token = "0x6003B6F")]
	[Address(RVA = "0xBB5714", Offset = "0xBB5714", VA = "0xBB5714")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859F34", Offset = "0x859F34")]
	private static object _003CCreateObjectFromNonDefaultConstructor_003Em__1(ParameterInfo p)
	{
		return null;
	}

	[Token(Token = "0x6003B70")]
	[Address(RVA = "0xBB571C", Offset = "0xBB571C", VA = "0xBB571C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859F44", Offset = "0x859F44")]
	private static string _003CCreateObjectFromNonDefaultConstructor_003Em__2(KeyValuePair<ParameterInfo, object> kv)
	{
		return null;
	}

	[Token(Token = "0x6003B71")]
	[Address(RVA = "0xBB5790", Offset = "0xBB5790", VA = "0xBB5790")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859F54", Offset = "0x859F54")]
	private static JsonProperty _003CPopulateObject_003Em__3(JsonProperty m)
	{
		return null;
	}

	[Token(Token = "0x6003B72")]
	[Address(RVA = "0xBB5798", Offset = "0xBB5798", VA = "0xBB5798")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x859F64", Offset = "0x859F64")]
	private static PropertyPresence _003CPopulateObject_003Em__4(JsonProperty m)
	{
		return default;
	}
}
