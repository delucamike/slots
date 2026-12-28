using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters;

[Token(Token = "0x200001E")]
public class LayerMask_DirectConverter : fsDirectConverter<LayerMask>
{
	[Token(Token = "0x600008C")]
	[Address(RVA = "0xD314A0", Offset = "0xD314A0", VA = "0xD314A0")]
	public LayerMask_DirectConverter()
	{
	}

	[Token(Token = "0x600008D")]
	[Address(RVA = "0xD314F0", Offset = "0xD314F0", VA = "0xD314F0", Slot = "10")]
	protected override fsResult DoSerialize(LayerMask model, Dictionary<string, fsData> serialized)
	{
		return default;
	}

	[Token(Token = "0x600008E")]
	[Address(RVA = "0xD315C8", Offset = "0xD315C8", VA = "0xD315C8", Slot = "11")]
	protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref LayerMask model)
	{
		return default;
	}

	[Token(Token = "0x600008F")]
	[Address(RVA = "0xD316D4", Offset = "0xD316D4", VA = "0xD316D4", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
