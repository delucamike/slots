using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000269")]
public class MegaSymbolPatternPart
{
	[Token(Token = "0x4000DB3")]
	[FieldOffset(Offset = "0x10")]
	public string symbolId;

	[Token(Token = "0x4000DB4")]
	[FieldOffset(Offset = "0x18")]
	public Vector2 relativePosition;

	[Token(Token = "0x6000F16")]
	[Address(RVA = "0x189E40C", Offset = "0x189E40C", VA = "0x189E40C")]
	public MegaSymbolPatternPart()
	{
	}
}
