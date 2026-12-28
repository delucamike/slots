using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x200000E")]
public class fsForwardConverter : fsConverter
{
	[Token(Token = "0x4000013")]
	[FieldOffset(Offset = "0x18")]
	private string _memberName;

	[Token(Token = "0x6000032")]
	[Address(RVA = "0xD2B578", Offset = "0xD2B578", VA = "0xD2B578")]
	public fsForwardConverter(fsForwardAttribute attribute)
	{
	}

	[Token(Token = "0x6000033")]
	[Address(RVA = "0xD35898", Offset = "0xD35898", VA = "0xD35898", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x6000034")]
	[Address(RVA = "0xD35908", Offset = "0xD35908", VA = "0xD35908")]
	private fsResult GetProperty(object instance, out fsMetaProperty property)
	{
		return default;
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0xD35B70", Offset = "0xD35B70", VA = "0xD35B70", Slot = "7")]
	public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000036")]
	[Address(RVA = "0xD35ED4", Offset = "0xD35ED4", VA = "0xD35ED4", Slot = "8")]
	public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x6000037")]
	[Address(RVA = "0xD361E8", Offset = "0xD361E8", VA = "0xD361E8", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
