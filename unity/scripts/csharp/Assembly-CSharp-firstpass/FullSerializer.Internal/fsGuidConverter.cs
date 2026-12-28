using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x200000F")]
public class fsGuidConverter : fsConverter
{
	[Token(Token = "0x6000038")]
	[Address(RVA = "0xD2988C", Offset = "0xD2988C", VA = "0xD2988C")]
	public fsGuidConverter()
	{
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0xD36280", Offset = "0xD36280", VA = "0xD36280", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0xD36304", Offset = "0xD36304", VA = "0xD36304", Slot = "5")]
	public override bool RequestCycleSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0xD3630C", Offset = "0xD3630C", VA = "0xD3630C", Slot = "6")]
	public override bool RequestInheritanceSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0xD36314", Offset = "0xD36314", VA = "0xD36314", Slot = "7")]
	public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0xD36448", Offset = "0xD36448", VA = "0xD36448", Slot = "8")]
	public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0xD36584", Offset = "0xD36584", VA = "0xD36584", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
