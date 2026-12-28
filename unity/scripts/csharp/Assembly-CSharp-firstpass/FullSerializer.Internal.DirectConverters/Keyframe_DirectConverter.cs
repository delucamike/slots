using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters;

[Token(Token = "0x200001D")]
public class Keyframe_DirectConverter : fsDirectConverter<Keyframe>
{
	[Token(Token = "0x6000088")]
	[Address(RVA = "0xD30F04", Offset = "0xD30F04", VA = "0xD30F04")]
	public Keyframe_DirectConverter()
	{
	}

	[Token(Token = "0x6000089")]
	[Address(RVA = "0xD30F54", Offset = "0xD30F54", VA = "0xD30F54", Slot = "10")]
	protected override fsResult DoSerialize(Keyframe model, Dictionary<string, fsData> serialized)
	{
		return default;
	}

	[Token(Token = "0x600008A")]
	[Address(RVA = "0xD31180", Offset = "0xD31180", VA = "0xD31180", Slot = "11")]
	protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Keyframe model)
	{
		return default;
	}

	[Token(Token = "0x600008B")]
	[Address(RVA = "0xD3143C", Offset = "0xD3143C", VA = "0xD3143C", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
