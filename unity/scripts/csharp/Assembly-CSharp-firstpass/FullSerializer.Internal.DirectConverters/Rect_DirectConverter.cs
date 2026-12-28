using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters;

[Token(Token = "0x200001F")]
public class Rect_DirectConverter : fsDirectConverter<Rect>
{
	[Token(Token = "0x6000090")]
	[Address(RVA = "0xD31730", Offset = "0xD31730", VA = "0xD31730")]
	public Rect_DirectConverter()
	{
	}

	[Token(Token = "0x6000091")]
	[Address(RVA = "0xD31780", Offset = "0xD31780", VA = "0xD31780", Slot = "10")]
	protected override fsResult DoSerialize(Rect model, Dictionary<string, fsData> serialized)
	{
		return default;
	}

	[Token(Token = "0x6000092")]
	[Address(RVA = "0xD31950", Offset = "0xD31950", VA = "0xD31950", Slot = "11")]
	protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Rect model)
	{
		return default;
	}

	[Token(Token = "0x6000093")]
	[Address(RVA = "0xD31B98", Offset = "0xD31B98", VA = "0xD31B98", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
