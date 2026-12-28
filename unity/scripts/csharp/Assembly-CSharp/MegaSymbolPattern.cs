using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200026A")]
public class MegaSymbolPattern
{
	[Token(Token = "0x4000DB5")]
	[FieldOffset(Offset = "0x10")]
	public Vector2 PatternSize;

	[Token(Token = "0x4000DB6")]
	[FieldOffset(Offset = "0x18")]
	public List<MegaSymbolPatternPart> PatternParts;

	[Token(Token = "0x6000F17")]
	[Address(RVA = "0x189E370", Offset = "0x189E370", VA = "0x189E370")]
	public MegaSymbolPattern()
	{
	}

	[Token(Token = "0x6000F18")]
	[Address(RVA = "0x189E20C", Offset = "0x189E20C", VA = "0x189E20C")]
	public MegaSymbolPatternPart FindPart(string id)
	{
		return null;
	}
}
