using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal.Converters;

[Token(Token = "0x2000021")]
public class UnityEvent_Converter : fsConverter
{
	[Token(Token = "0x6000098")]
	[Address(RVA = "0xD2E2DC", Offset = "0xD2E2DC", VA = "0xD2E2DC")]
	public UnityEvent_Converter()
	{
	}

	[Token(Token = "0x6000099")]
	[Address(RVA = "0xD2E2E4", Offset = "0xD2E2E4", VA = "0xD2E2E4", Slot = "9")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x600009A")]
	[Address(RVA = "0xD2E3D8", Offset = "0xD2E3D8", VA = "0xD2E3D8", Slot = "5")]
	public override bool RequestCycleSupport(Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600009B")]
	[Address(RVA = "0xD2E3E0", Offset = "0xD2E3E0", VA = "0xD2E3E0", Slot = "8")]
	public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
	{
		return default;
	}

	[Token(Token = "0x600009C")]
	[Address(RVA = "0xD2E508", Offset = "0xD2E508", VA = "0xD2E508", Slot = "7")]
	public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
	{
		return default;
	}
}
