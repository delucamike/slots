using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x200000C")]
public class fsEnumConverter : fsConverter
{
	[Token(Token = "0x6000029")]
	[Address(RVA = "0xD298A4", Offset = "0xD298A4", VA = "0xD298A4")]
	public fsEnumConverter()
	{
	}

	[Token(Token = "0x600002A")]
	[Address(RVA = "0xD34CF8", Offset = "0xD34CF8", VA = "0xD34CF8", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x600002B")]
	[Address(RVA = "0xD34D68", Offset = "0xD34D68", VA = "0xD34D68", Slot = "5")]
	public override bool RequestCycleSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0xD34D70", Offset = "0xD34D70", VA = "0xD34D70", Slot = "6")]
	public override bool RequestInheritanceSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600002D")]
	[Address(RVA = "0xD34D78", Offset = "0xD34D78", VA = "0xD34D78", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}

	[Token(Token = "0x600002E")]
	[Address(RVA = "0xD34E14", Offset = "0xD34E14", VA = "0xD34E14", Slot = "7")]
	public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600002F")]
	[Address(RVA = "0xD352B0", Offset = "0xD352B0", VA = "0xD352B0", Slot = "8")]
	public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000030")]
	private static bool ArrayContains<T>(T[] values, T value)
	{
		return default;
	}
}
