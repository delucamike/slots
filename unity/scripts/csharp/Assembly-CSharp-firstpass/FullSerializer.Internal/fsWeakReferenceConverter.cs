using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x2000016")]
public class fsWeakReferenceConverter : fsConverter
{
	[Token(Token = "0x600006B")]
	[Address(RVA = "0xD298D4", Offset = "0xD298D4", VA = "0xD298D4")]
	public fsWeakReferenceConverter()
	{
	}

	[Token(Token = "0x600006C")]
	[Address(RVA = "0xD3D4A4", Offset = "0xD3D4A4", VA = "0xD3D4A4", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x600006D")]
	[Address(RVA = "0xD3D528", Offset = "0xD3D528", VA = "0xD3D528", Slot = "5")]
	public override bool RequestCycleSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600006E")]
	[Address(RVA = "0xD3D530", Offset = "0xD3D530", VA = "0xD3D530", Slot = "6")]
	public override bool RequestInheritanceSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600006F")]
	[Address(RVA = "0xD3D538", Offset = "0xD3D538", VA = "0xD3D538", Slot = "7")]
	public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000070")]
	[Address(RVA = "0xD3D7D0", Offset = "0xD3D7D0", VA = "0xD3D7D0", Slot = "8")]
	public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000071")]
	[Address(RVA = "0xD3DB08", Offset = "0xD3DB08", VA = "0xD3DB08", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
