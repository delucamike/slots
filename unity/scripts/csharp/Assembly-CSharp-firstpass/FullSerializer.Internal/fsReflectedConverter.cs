using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x2000014")]
public class fsReflectedConverter : fsConverter
{
	[Token(Token = "0x600005F")]
	[Address(RVA = "0xD298DC", Offset = "0xD298DC", VA = "0xD298DC")]
	public fsReflectedConverter()
	{
	}

	[Token(Token = "0x6000060")]
	[Address(RVA = "0xD3A8AC", Offset = "0xD3A8AC", VA = "0xD3A8AC", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000061")]
	[Address(RVA = "0xD3A998", Offset = "0xD3A998", VA = "0xD3A998", Slot = "7")]
	public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000062")]
	[Address(RVA = "0xD3ABF4", Offset = "0xD3ABF4", VA = "0xD3ABF4", Slot = "8")]
	public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000063")]
	[Address(RVA = "0xD3AE78", Offset = "0xD3AE78", VA = "0xD3AE78", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
