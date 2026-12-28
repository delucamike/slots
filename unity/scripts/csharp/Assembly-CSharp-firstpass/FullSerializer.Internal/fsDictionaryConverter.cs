using System;
using System.Collections;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x200000B")]
public class fsDictionaryConverter : fsConverter
{
	[Token(Token = "0x6000022")]
	[Address(RVA = "0xD298BC", Offset = "0xD298BC", VA = "0xD298BC")]
	public fsDictionaryConverter()
	{
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0xD33358", Offset = "0xD33358", VA = "0xD33358", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0xD333F4", Offset = "0xD333F4", VA = "0xD333F4", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0xD3348C", Offset = "0xD3348C", VA = "0xD3348C", Slot = "8")]
	public override fsResult TryDeserialize(fsData data, ref object instance_, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0xD34054", Offset = "0xD34054", VA = "0xD34054", Slot = "7")]
	public override fsResult TrySerialize(object instance_, out fsData serialized, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0xD33C8C", Offset = "0xD33C8C", VA = "0xD33C8C")]
	private fsResult AddItemToDictionary(IDictionary dictionary, object key, object value)
	{
		return default;
	}

	[Token(Token = "0x6000028")]
	[Address(RVA = "0xD33B40", Offset = "0xD33B40", VA = "0xD33B40")]
	private static void GetKeyValueTypes(Type dictionaryType, out Type keyStorageType, out Type valueStorageType)
	{
	}
}
