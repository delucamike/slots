using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters;

[Token(Token = "0x200001A")]
public class Gradient_DirectConverter : fsDirectConverter<Gradient>
{
	[Token(Token = "0x600007C")]
	[Address(RVA = "0xD2EDB0", Offset = "0xD2EDB0", VA = "0xD2EDB0")]
	public Gradient_DirectConverter()
	{
	}

	[Token(Token = "0x600007D")]
	[Address(RVA = "0xD2EE00", Offset = "0xD2EE00", VA = "0xD2EE00", Slot = "10")]
	protected override fsResult DoSerialize(Gradient model, Dictionary<string, fsData> serialized)
	{
		return default;
	}

	[Token(Token = "0x600007E")]
	[Address(RVA = "0xD2EF4C", Offset = "0xD2EF4C", VA = "0xD2EF4C", Slot = "11")]
	protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Gradient model)
	{
		return default;
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0xD2F104", Offset = "0xD2F104", VA = "0xD2F104", Slot = "4")]
	public override object CreateInstance(fsData data, Type storageType)
	{
		return null;
	}
}
