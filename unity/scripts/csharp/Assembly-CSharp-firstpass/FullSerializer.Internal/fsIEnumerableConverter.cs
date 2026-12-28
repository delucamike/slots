using System;
using System.Collections;
using System.Reflection;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x2000010")]
public class fsIEnumerableConverter : fsConverter
{
	[Token(Token = "0x600003F")]
	[Address(RVA = "0xD298C4", Offset = "0xD298C4", VA = "0xD298C4")]
	public fsIEnumerableConverter()
	{
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0xD365E8", Offset = "0xD365E8", VA = "0xD365E8", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0xD36808", Offset = "0xD36808", VA = "0xD36808", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0xD368A0", Offset = "0xD368A0", VA = "0xD368A0", Slot = "7")]
	public override fsResult TrySerialize(object instance_, out fsData serialized, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000043")]
	[Address(RVA = "0xD36F98", Offset = "0xD36F98", VA = "0xD36F98")]
	private bool IsStack(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0xD37098", Offset = "0xD37098", VA = "0xD37098", Slot = "8")]
	public override fsResult TryDeserialize(fsData data, ref object instance_, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0xD36E0C", Offset = "0xD36E0C", VA = "0xD36E0C")]
	private static int HintSize(IEnumerable collection)
	{
		return default;
	}

	[Token(Token = "0x6000046")]
	[Address(RVA = "0xD36CC4", Offset = "0xD36CC4", VA = "0xD36CC4")]
	private static Type GetElementType(Type objectType)
	{
		return null;
	}

	[Token(Token = "0x6000047")]
	[Address(RVA = "0xD37540", Offset = "0xD37540", VA = "0xD37540")]
	private static void TryClear(Type type, object instance)
	{
	}

	[Token(Token = "0x6000048")]
	[Address(RVA = "0xD375E0", Offset = "0xD375E0", VA = "0xD375E0")]
	private static int TryGetExistingSize(Type type, object instance)
	{
		return default;
	}

	[Token(Token = "0x6000049")]
	[Address(RVA = "0xD366A4", Offset = "0xD366A4", VA = "0xD366A4")]
	private static MethodInfo GetAddMethod(Type type)
	{
		return null;
	}
}
