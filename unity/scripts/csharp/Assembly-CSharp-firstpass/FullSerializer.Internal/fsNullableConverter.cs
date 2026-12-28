using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x2000012")]
public class fsNullableConverter : fsConverter
{
	[Token(Token = "0x6000050")]
	[Address(RVA = "0xD29884", Offset = "0xD29884", VA = "0xD29884")]
	public fsNullableConverter()
	{
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0xD383B0", Offset = "0xD383B0", VA = "0xD383B0", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0xD38498", Offset = "0xD38498", VA = "0xD38498", Slot = "7")]
	public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0xD384F4", Offset = "0xD384F4", VA = "0xD384F4", Slot = "8")]
	public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0xD38550", Offset = "0xD38550", VA = "0xD38550", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
