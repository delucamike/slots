using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters;

[Token(Token = "0x2000018")]
public class AnimationCurve_DirectConverter : fsDirectConverter<AnimationCurve>
{
	[Token(Token = "0x6000074")]
	[Address(RVA = "0xD2E5A4", Offset = "0xD2E5A4", VA = "0xD2E5A4")]
	public AnimationCurve_DirectConverter()
	{
	}

	[Token(Token = "0x6000075")]
	[Address(RVA = "0xD2E5F4", Offset = "0xD2E5F4", VA = "0xD2E5F4", Slot = "10")]
	protected override fsResult DoSerialize(AnimationCurve model, Dictionary<string, fsData> serialized)
	{
		return default;
	}

	[Token(Token = "0x6000076")]
	[Address(RVA = "0xD2E79C", Offset = "0xD2E79C", VA = "0xD2E79C", Slot = "11")]
	protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref AnimationCurve model)
	{
		return default;
	}

	[Token(Token = "0x6000077")]
	[Address(RVA = "0xD2E9DC", Offset = "0xD2E9DC", VA = "0xD2E9DC", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
