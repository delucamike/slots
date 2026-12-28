using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x200002F")]
public class fsSerializationCallbackProcessor : fsObjectProcessor
{
	[Token(Token = "0x60000E5")]
	[Address(RVA = "0xD298E4", Offset = "0xD298E4", VA = "0xD298E4")]
	public fsSerializationCallbackProcessor()
	{
	}

	[Token(Token = "0x60000E6")]
	[Address(RVA = "0xD3AF10", Offset = "0xD3AF10", VA = "0xD3AF10", Slot = "4")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x60000E7")]
	[Address(RVA = "0xD3AFAC", Offset = "0xD3AFAC", VA = "0xD3AFAC", Slot = "5")]
	public override void OnBeforeSerialize(Type storageType, object instance)
	{
	}

	[Token(Token = "0x60000E8")]
	[Address(RVA = "0xD3B11C", Offset = "0xD3B11C", VA = "0xD3B11C", Slot = "6")]
	public override void OnAfterSerialize(Type storageType, object instance, ref fsData data)
	{
	}

	[Token(Token = "0x60000E9")]
	[Address(RVA = "0xD3B2A0", Offset = "0xD3B2A0", VA = "0xD3B2A0", Slot = "8")]
	public override void OnBeforeDeserializeAfterInstanceCreation(Type storageType, object instance, ref fsData data)
	{
	}

	[Token(Token = "0x60000EA")]
	[Address(RVA = "0xD3B608", Offset = "0xD3B608", VA = "0xD3B608", Slot = "9")]
	public override void OnAfterDeserialize(Type storageType, object instance)
	{
	}
}
