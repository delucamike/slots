using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x2000011")]
public class fsKeyValuePairConverter : fsConverter
{
	[Token(Token = "0x600004A")]
	[Address(RVA = "0xD298CC", Offset = "0xD298CC", VA = "0xD298CC")]
	public fsKeyValuePairConverter()
	{
	}

	[Token(Token = "0x600004B")]
	[Address(RVA = "0xD379E0", Offset = "0xD379E0", VA = "0xD379E0", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0xD37AC8", Offset = "0xD37AC8", VA = "0xD37AC8", Slot = "5")]
	public override bool RequestCycleSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0xD37AD0", Offset = "0xD37AD0", VA = "0xD37AD0", Slot = "6")]
	public override bool RequestInheritanceSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0xD37AD8", Offset = "0xD37AD8", VA = "0xD37AD8", Slot = "8")]
	public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0xD37DE4", Offset = "0xD37DE4", VA = "0xD37DE4", Slot = "7")]
	public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		return default;
	}
}
