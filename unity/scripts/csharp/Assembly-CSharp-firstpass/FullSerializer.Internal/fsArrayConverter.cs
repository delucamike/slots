using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x2000009")]
public class fsArrayConverter : fsConverter
{
	[Token(Token = "0x6000016")]
	[Address(RVA = "0xD298B4", Offset = "0xD298B4", VA = "0xD298B4")]
	public fsArrayConverter()
	{
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0xD32164", Offset = "0xD32164", VA = "0xD32164", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000018")]
	[Address(RVA = "0xD32190", Offset = "0xD32190", VA = "0xD32190", Slot = "5")]
	public override bool RequestCycleSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0xD32198", Offset = "0xD32198", VA = "0xD32198", Slot = "6")]
	public override bool RequestInheritanceSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0xD321A0", Offset = "0xD321A0", VA = "0xD321A0", Slot = "7")]
	public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0xD3250C", Offset = "0xD3250C", VA = "0xD3250C", Slot = "8")]
	public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0xD327BC", Offset = "0xD327BC", VA = "0xD327BC", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
