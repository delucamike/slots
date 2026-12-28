using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters;

[Token(Token = "0x2000020")]
public class RectOffset_DirectConverter : fsDirectConverter<RectOffset>
{
	[Token(Token = "0x6000094")]
	[Address(RVA = "0xD31BFC", Offset = "0xD31BFC", VA = "0xD31BFC")]
	public RectOffset_DirectConverter()
	{
	}

	[Token(Token = "0x6000095")]
	[Address(RVA = "0xD31C4C", Offset = "0xD31C4C", VA = "0xD31C4C", Slot = "10")]
	protected override fsResult DoSerialize(RectOffset model, Dictionary<string, fsData> serialized)
	{
		return default;
	}

	[Token(Token = "0x6000096")]
	[Address(RVA = "0xD31E48", Offset = "0xD31E48", VA = "0xD31E48", Slot = "11")]
	protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref RectOffset model)
	{
		return default;
	}

	[Token(Token = "0x6000097")]
	[Address(RVA = "0xD32108", Offset = "0xD32108", VA = "0xD32108", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
