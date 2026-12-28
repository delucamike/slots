using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters;

[Token(Token = "0x200001C")]
public class GUIStyleState_DirectConverter : fsDirectConverter<GUIStyleState>
{
	[Token(Token = "0x6000084")]
	[Address(RVA = "0xD30B2C", Offset = "0xD30B2C", VA = "0xD30B2C")]
	public GUIStyleState_DirectConverter()
	{
	}

	[Token(Token = "0x6000085")]
	[Address(RVA = "0xD30B7C", Offset = "0xD30B7C", VA = "0xD30B7C", Slot = "10")]
	protected override fsResult DoSerialize(GUIStyleState model, Dictionary<string, fsData> serialized)
	{
		return default;
	}

	[Token(Token = "0x6000086")]
	[Address(RVA = "0xD30CC4", Offset = "0xD30CC4", VA = "0xD30CC4", Slot = "11")]
	protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref GUIStyleState model)
	{
		return default;
	}

	[Token(Token = "0x6000087")]
	[Address(RVA = "0xD30EA8", Offset = "0xD30EA8", VA = "0xD30EA8", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
