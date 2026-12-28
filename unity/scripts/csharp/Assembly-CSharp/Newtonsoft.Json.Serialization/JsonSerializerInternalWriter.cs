using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security;
using Il2CppDummyDll;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x200093F")]
internal class JsonSerializerInternalWriter : JsonSerializerInternalBase
{
	[Token(Token = "0x4002E5D")]
	[FieldOffset(Offset = "0x28")]
	private JsonSerializerProxy _internalSerializer;

	[Token(Token = "0x4002E5E")]
	[FieldOffset(Offset = "0x30")]
	private List<object> _serializeStack;

	[Token(Token = "0x1700076E")]
	private List<object> SerializeStack
	{
		[Token(Token = "0x6003B74")]
		[Address(RVA = "0xBB5B50", Offset = "0xBB5B50", VA = "0xBB5B50")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6003B73")]
	[Address(RVA = "0xBB5B4C", Offset = "0xBB5B4C", VA = "0xBB5B4C")]
	public JsonSerializerInternalWriter(JsonSerializer serializer)
	{
	}

	[Token(Token = "0x6003B75")]
	[Address(RVA = "0xBB5BC4", Offset = "0xBB5BC4", VA = "0xBB5BC4")]
	public void Serialize(JsonWriter jsonWriter, object value)
	{
	}

	[Token(Token = "0x6003B76")]
	[Address(RVA = "0xBB63A4", Offset = "0xBB63A4", VA = "0xBB63A4")]
	private JsonSerializerProxy GetInternalSerializer()
	{
		return null;
	}

	[Token(Token = "0x6003B77")]
	[Address(RVA = "0xBB5C7C", Offset = "0xBB5C7C", VA = "0xBB5C7C")]
	private JsonContract GetContractSafe(object value)
	{
		return null;
	}

	[Token(Token = "0x6003B78")]
	[Address(RVA = "0xBB6490", Offset = "0xBB6490", VA = "0xBB6490")]
	private void SerializePrimitive(JsonWriter writer, object value, JsonPrimitiveContract contract, JsonProperty member, JsonContract collectionValueContract)
	{
	}

	[Token(Token = "0x6003B79")]
	[Address(RVA = "0xBB5D84", Offset = "0xBB5D84", VA = "0xBB5D84")]
	private void SerializeValue(JsonWriter writer, object value, JsonContract valueContract, JsonProperty member, JsonContract collectionValueContract)
	{
	}

	[Token(Token = "0x6003B7A")]
	[Address(RVA = "0xBB8F3C", Offset = "0xBB8F3C", VA = "0xBB8F3C")]
	private bool ShouldWriteReference(object value, JsonProperty property, JsonContract contract)
	{
		return default;
	}

	[Token(Token = "0x6003B7B")]
	[Address(RVA = "0xBB91A4", Offset = "0xBB91A4", VA = "0xBB91A4")]
	private void WriteMemberInfoProperty(JsonWriter writer, object memberValue, JsonProperty property, JsonContract contract)
	{
	}

	[Token(Token = "0x6003B7C")]
	[Address(RVA = "0xBB9628", Offset = "0xBB9628", VA = "0xBB9628")]
	private bool CheckForCircularReference(object value, ReferenceLoopHandling? referenceLoopHandling, JsonContract contract)
	{
		return default;
	}

	[Token(Token = "0x6003B7D")]
	[Address(RVA = "0xBB94B0", Offset = "0xBB94B0", VA = "0xBB94B0")]
	private void WriteReference(JsonWriter writer, object value)
	{
	}

	[Token(Token = "0x6003B7E")]
	[Address(RVA = "0xBB99DC", Offset = "0xBB99DC", VA = "0xBB99DC")]
	internal static bool TryConvertToString(object value, Type type, out string s)
	{
		return default;
	}

	[Token(Token = "0x6003B7F")]
	[Address(RVA = "0xBB6ADC", Offset = "0xBB6ADC", VA = "0xBB6ADC")]
	private void SerializeString(JsonWriter writer, object value, JsonStringContract contract)
	{
	}

	[Token(Token = "0x6003B80")]
	[Address(RVA = "0xBB6C00", Offset = "0xBB6C00", VA = "0xBB6C00")]
	private void SerializeObject(JsonWriter writer, object value, JsonObjectContract contract, JsonProperty member, JsonContract collectionValueContract)
	{
	}

	[Token(Token = "0x6003B81")]
	[Address(RVA = "0xBB688C", Offset = "0xBB688C", VA = "0xBB688C")]
	private void WriteTypeProperty(JsonWriter writer, Type type)
	{
	}

	[Token(Token = "0x6003B82")]
	[Address(RVA = "0xBB94A0", Offset = "0xBB94A0", VA = "0xBB94A0")]
	private bool HasFlag(DefaultValueHandling value, DefaultValueHandling flag)
	{
		return default;
	}

	[Token(Token = "0x6003B83")]
	[Address(RVA = "0xBB9194", Offset = "0xBB9194", VA = "0xBB9194")]
	private bool HasFlag(PreserveReferencesHandling value, PreserveReferencesHandling flag)
	{
		return default;
	}

	[Token(Token = "0x6003B84")]
	[Address(RVA = "0xBB9E38", Offset = "0xBB9E38", VA = "0xBB9E38")]
	private bool HasFlag(TypeNameHandling value, TypeNameHandling flag)
	{
		return default;
	}

	[Token(Token = "0x6003B85")]
	[Address(RVA = "0xBB6968", Offset = "0xBB6968", VA = "0xBB6968")]
	private void SerializeConvertable(JsonWriter writer, JsonConverter converter, object value, JsonContract contract)
	{
	}

	[Token(Token = "0x6003B86")]
	[Address(RVA = "0xBB7EA4", Offset = "0xBB7EA4", VA = "0xBB7EA4")]
	private void SerializeList(JsonWriter writer, IWrappedCollection values, JsonArrayContract contract, JsonProperty member, JsonContract collectionValueContract)
	{
	}

	[Token(Token = "0x6003B87")]
	[Address(RVA = "0xBB89C4", Offset = "0xBB89C4", VA = "0xBB89C4")]
	private void SerializeMultidimensionalArray(JsonWriter writer, Array values, JsonArrayContract contract, JsonProperty member, JsonContract collectionContract)
	{
	}

	[Token(Token = "0x6003B88")]
	[Address(RVA = "0xBB9FFC", Offset = "0xBB9FFC", VA = "0xBB9FFC")]
	private void SerializeMultidimensionalArray(JsonWriter writer, Array values, JsonArrayContract contract, JsonProperty member, int initialDepth, int[] indices)
	{
	}

	[Token(Token = "0x6003B89")]
	[Address(RVA = "0xBBA358", Offset = "0xBBA358", VA = "0xBBA358")]
	private string GetReference(JsonWriter writer, object value)
	{
		return null;
	}

	[Token(Token = "0x6003B8A")]
	[Address(RVA = "0xBB9E48", Offset = "0xBB9E48", VA = "0xBB9E48")]
	private bool WriteStartArray(JsonWriter writer, object values, JsonArrayContract contract, JsonProperty member, JsonContract containerContract)
	{
		return default;
	}

	[Token(Token = "0x6003B8B")]
	[Address(RVA = "0xBB8BC8", Offset = "0xBB8BC8", VA = "0xBB8BC8")]
	[SecuritySafeCritical]
	private void SerializeISerializable(JsonWriter writer, ISerializable value, JsonISerializableContract contract)
	{
	}

	[Token(Token = "0x6003B8C")]
	[Address(RVA = "0xBB660C", Offset = "0xBB660C", VA = "0xBB660C")]
	private bool ShouldWriteType(TypeNameHandling typeNameHandlingFlag, JsonContract contract, JsonProperty member, JsonContract collectionValueContract)
	{
		return default;
	}

	[Token(Token = "0x6003B8D")]
	[Address(RVA = "0xBB7310", Offset = "0xBB7310", VA = "0xBB7310")]
	private void SerializeDictionary(JsonWriter writer, IWrappedDictionary values, JsonDictionaryContract contract, JsonProperty member, JsonContract collectionValueContract)
	{
	}

	[Token(Token = "0x6003B8E")]
	[Address(RVA = "0xBBA5B8", Offset = "0xBBA5B8", VA = "0xBBA5B8")]
	private string GetPropertyName(DictionaryEntry entry)
	{
		return null;
	}

	[Token(Token = "0x6003B8F")]
	[Address(RVA = "0xBB9D0C", Offset = "0xBB9D0C", VA = "0xBB9D0C")]
	private void HandleError(JsonWriter writer, int initialDepth)
	{
	}

	[Token(Token = "0x6003B90")]
	[Address(RVA = "0xBB9C0C", Offset = "0xBB9C0C", VA = "0xBB9C0C")]
	private bool ShouldSerialize(JsonProperty property, object target)
	{
		return default;
	}

	[Token(Token = "0x6003B91")]
	[Address(RVA = "0xBB9C8C", Offset = "0xBB9C8C", VA = "0xBB9C8C")]
	private bool IsSpecified(JsonProperty property, object target)
	{
		return default;
	}
}
