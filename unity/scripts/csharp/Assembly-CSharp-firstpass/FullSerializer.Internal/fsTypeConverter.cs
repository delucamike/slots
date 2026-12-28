using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x2000015")]
public class fsTypeConverter : fsConverter
{
	[Token(Token = "0x6000064")]
	[Address(RVA = "0xD29894", Offset = "0xD29894", VA = "0xD29894")]
	public fsTypeConverter()
	{
	}

	[Token(Token = "0x6000065")]
	[Address(RVA = "0xD3C698", Offset = "0xD3C698", VA = "0xD3C698", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000066")]
	[Address(RVA = "0xD3C734", Offset = "0xD3C734", VA = "0xD3C734", Slot = "5")]
	public override bool RequestCycleSupport(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000067")]
	[Address(RVA = "0xD3C73C", Offset = "0xD3C73C", VA = "0xD3C73C", Slot = "6")]
	public override bool RequestInheritanceSupport(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000068")]
	[Address(RVA = "0xD3C744", Offset = "0xD3C744", VA = "0xD3C744", Slot = "7")]
	public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000069")]
	[Address(RVA = "0xD3C878", Offset = "0xD3C878", VA = "0xD3C878", Slot = "8")]
	public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600006A")]
	[Address(RVA = "0xD3CA30", Offset = "0xD3CA30", VA = "0xD3CA30", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
