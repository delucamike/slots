using System;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x2000030")]
public class fsSerializationCallbackReceiverProcessor : fsObjectProcessor
{
	[Token(Token = "0x60000EB")]
	[Address(RVA = "0xD298EC", Offset = "0xD298EC", VA = "0xD298EC")]
	public fsSerializationCallbackReceiverProcessor()
	{
	}

	[Token(Token = "0x60000EC")]
	[Address(RVA = "0xD3B77C", Offset = "0xD3B77C", VA = "0xD3B77C", Slot = "4")]
	public override bool CanProcess(Type type)
	{
		return default;
	}

	[Token(Token = "0x60000ED")]
	[Address(RVA = "0xD3B818", Offset = "0xD3B818", VA = "0xD3B818", Slot = "5")]
	public override void OnBeforeSerialize(Type storageType, object instance)
	{
	}

	[Token(Token = "0x60000EE")]
	[Address(RVA = "0xD3B980", Offset = "0xD3B980", VA = "0xD3B980", Slot = "9")]
	public override void OnAfterDeserialize(Type storageType, object instance)
	{
	}
}
