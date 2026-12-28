using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000022")]
public abstract class fsBaseConverter
{
	[Token(Token = "0x400001E")]
	[FieldOffset(Offset = "0x10")]
	public fsSerializer Serializer;

	[Token(Token = "0x400001F")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817520", Offset = "0x817520")]
	private static Func<fsDataType, string> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x600009D")]
	[Address(RVA = "0xD1FDCC", Offset = "0xD1FDCC", VA = "0xD1FDCC")]
	protected fsBaseConverter()
	{
	}

	[Token(Token = "0x600009E")]
	[Address(RVA = "0xD1FDD4", Offset = "0xD1FDD4", VA = "0xD1FDD4", Slot = "4")]
	public virtual object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}

	[Token(Token = "0x600009F")]
	[Address(RVA = "0xD2007C", Offset = "0xD2007C", VA = "0xD2007C", Slot = "5")]
	public virtual bool RequestCycleSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x60000A0")]
	[Address(RVA = "0xD20184", Offset = "0xD20184", VA = "0xD20184", Slot = "6")]
	public virtual bool RequestInheritanceSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x60000A1")]
	public abstract fsResult TrySerialize(object instance, out fsData serialized, Type storageType);

	[Token(Token = "0x60000A2")]
	public abstract fsResult TryDeserialize(fsData data, ref object instance, Type storageType);

	[Token(Token = "0x60000A3")]
	[Address(RVA = "0xD20200", Offset = "0xD20200", VA = "0xD20200")]
	protected fsResult FailExpectedType(fsData data, params fsDataType[] types)
	{
		return default;
	}

	[Token(Token = "0x60000A4")]
	[Address(RVA = "0xD207F4", Offset = "0xD207F4", VA = "0xD207F4")]
	protected fsResult CheckType(fsData data, fsDataType type)
	{
		return default;
	}

	[Token(Token = "0x60000A5")]
	[Address(RVA = "0xD20B70", Offset = "0xD20B70", VA = "0xD20B70")]
	protected fsResult CheckKey(fsData data, string key, out fsData subitem)
	{
		return default;
	}

	[Token(Token = "0x60000A6")]
	[Address(RVA = "0xD20C10", Offset = "0xD20C10", VA = "0xD20C10")]
	protected fsResult CheckKey(Dictionary<string, fsData> data, string key, out fsData subitem)
	{
		return default;
	}

	[Token(Token = "0x60000A7")]
	protected fsResult SerializeMember<T>(Dictionary<string, fsData> data, Type overrideConverterType, string name, T value)
	{
		return default;
	}

	[Token(Token = "0x60000A8")]
	protected fsResult DeserializeMember<T>(Dictionary<string, fsData> data, Type overrideConverterType, string name, out T value)
	{
		return default;
	}

	[Token(Token = "0x60000A9")]
	[Address(RVA = "0xD20EE0", Offset = "0xD20EE0", VA = "0xD20EE0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817540", Offset = "0x817540")]
	private static string _003CFailExpectedType_003Em__0(fsDataType t)
	{
		return null;
	}
}
