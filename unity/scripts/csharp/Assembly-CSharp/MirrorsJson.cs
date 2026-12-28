using System;
using System.Collections;
using System.Collections.Generic;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x200066B")]
public static class MirrorsJson
{
	[Token(Token = "0x40024D0")]
	[FieldOffset(Offset = "0x0")]
	public static Debug.ToggleLogStyle MirrorsJsonDebug;

	[Token(Token = "0x40024D1")]
	[FieldOffset(Offset = "0x8")]
	public static string kKeySerializedClassType;

	[Token(Token = "0x40024D2")]
	[FieldOffset(Offset = "0x10")]
	public static double kDecimalPrecision;

	[Token(Token = "0x60024E8")]
	[Address(RVA = "0x18BE534", Offset = "0x18BE534", VA = "0x18BE534")]
	public static Dictionary<string, object> ConvertObjectToDictionary(object obj)
	{
		return null;
	}

	[Token(Token = "0x60024E9")]
	[Address(RVA = "0x18BEF68", Offset = "0x18BEF68", VA = "0x18BEF68")]
	private static object ConvertFromList(object list, Type listType, string keyName)
	{
		return null;
	}

	[Token(Token = "0x60024EA")]
	[Address(RVA = "0x18C00B0", Offset = "0x18C00B0", VA = "0x18C00B0")]
	private static object ConvertDictionaryToObject(Dictionary<string, object> dict, Type objType)
	{
		return null;
	}

	[Token(Token = "0x60024EB")]
	public static T ConvertDictionaryToObject<T>(Dictionary<string, object> dict) where T : new()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x60024EC")]
	[Address(RVA = "0x18BF6BC", Offset = "0x18BF6BC", VA = "0x18BF6BC")]
	private static Dictionary<string, object> ConvertDataContractToDictionary(object obj)
	{
		return null;
	}

	[Token(Token = "0x60024ED")]
	[Address(RVA = "0x18C025C", Offset = "0x18C025C", VA = "0x18C025C")]
	private static IDictionary ConvertToDictionary(Dictionary<string, object> dictData, Type dicType, string keyName = "")
	{
		return null;
	}

	[Token(Token = "0x60024EE")]
	[Address(RVA = "0x18C0D28", Offset = "0x18C0D28", VA = "0x18C0D28")]
	private static IList ConvertToList(List<object> listData, Type listType, string keyName = "")
	{
		return null;
	}

	[Token(Token = "0x60024EF")]
	[Address(RVA = "0x18C0958", Offset = "0x18C0958", VA = "0x18C0958")]
	private static object ConvertToSystemDefinedType(object data, Type objectType, string keyName = "")
	{
		return null;
	}

	[Token(Token = "0x60024F0")]
	[Address(RVA = "0x18C1158", Offset = "0x18C1158", VA = "0x18C1158")]
	public static string SerializeDictionary(Dictionary<string, object> dict)
	{
		return null;
	}

	[Token(Token = "0x60024F1")]
	[Address(RVA = "0x18C1164", Offset = "0x18C1164", VA = "0x18C1164")]
	public static Dictionary<string, object> DeserializeDictionary(string jsonStr)
	{
		return null;
	}

	[Token(Token = "0x60024F2")]
	[Address(RVA = "0x18BF648", Offset = "0x18BF648", VA = "0x18BF648")]
	public static string SerializeObject(object obj)
	{
		return null;
	}

	[Token(Token = "0x60024F3")]
	[Address(RVA = "0x18C0B7C", Offset = "0x18C0B7C", VA = "0x18C0B7C")]
	public static object DeserializeObject(string jsonStr, Type objType)
	{
		return null;
	}

	[Token(Token = "0x60024F4")]
	public static T DeserializeObject<T>(string jsonStr) where T : new()
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}

	[Token(Token = "0x60024F5")]
	[Address(RVA = "0x18C11FC", Offset = "0x18C11FC", VA = "0x18C11FC")]
	public static string SerializeDataContract(object obj)
	{
		return null;
	}

	[Token(Token = "0x60024F6")]
	[Address(RVA = "0x18BEEFC", Offset = "0x18BEEFC", VA = "0x18BEEFC")]
	private static string GetKeyName(string name)
	{
		return null;
	}
}
[Token(Token = "0x200066C")]
public class MirrorsJson<T> where T : new()
{
	[Token(Token = "0x60024F8")]
	public MirrorsJson()
	{
	}

	[Token(Token = "0x60024F9")]
	public static T ConvertDictionaryToObject(Dictionary<string, object> dict)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}
}
