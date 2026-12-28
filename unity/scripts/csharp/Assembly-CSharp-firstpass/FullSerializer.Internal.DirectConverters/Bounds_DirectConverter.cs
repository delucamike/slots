using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters;

[Token(Token = "0x2000019")]
public class Bounds_DirectConverter : fsDirectConverter<Bounds>
{
	[Token(Token = "0x6000078")]
	[Address(RVA = "0xD2EA38", Offset = "0xD2EA38", VA = "0xD2EA38")]
	public Bounds_DirectConverter()
	{
	}

	[Token(Token = "0x6000079")]
	[Address(RVA = "0xD2EA88", Offset = "0xD2EA88", VA = "0xD2EA88", Slot = "10")]
	protected override fsResult DoSerialize(Bounds model, Dictionary<string, fsData> serialized)
	{
		return default;
	}

	[Token(Token = "0x600007A")]
	[Address(RVA = "0xD2EBB4", Offset = "0xD2EBB4", VA = "0xD2EBB4", Slot = "11")]
	protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Bounds model)
	{
		return default;
	}

	[Token(Token = "0x600007B")]
	[Address(RVA = "0xD2ED40", Offset = "0xD2ED40", VA = "0xD2ED40", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
