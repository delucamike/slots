using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters;

[Token(Token = "0x200001B")]
public class GUIStyle_DirectConverter : fsDirectConverter<GUIStyle>
{
	[Token(Token = "0x6000080")]
	[Address(RVA = "0xD2F160", Offset = "0xD2F160", VA = "0xD2F160")]
	public GUIStyle_DirectConverter()
	{
	}

	[Token(Token = "0x6000081")]
	[Address(RVA = "0xD2F1B0", Offset = "0xD2F1B0", VA = "0xD2F1B0", Slot = "10")]
	protected override fsResult DoSerialize(GUIStyle model, Dictionary<string, fsData> serialized)
	{
		return default;
	}

	[Token(Token = "0x6000082")]
	[Address(RVA = "0xD2FBE8", Offset = "0xD2FBE8", VA = "0xD2FBE8", Slot = "11")]
	protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref GUIStyle model)
	{
		return default;
	}

	[Token(Token = "0x6000083")]
	[Address(RVA = "0xD30AD0", Offset = "0xD30AD0", VA = "0xD30AD0", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
