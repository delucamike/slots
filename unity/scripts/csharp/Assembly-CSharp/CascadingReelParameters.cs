using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000092")]
public class CascadingReelParameters : ScriptableObject
{
	[Token(Token = "0x400036E")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x81D024", Offset = "0x81D024")]
	public float OffsetBetweenCells;

	[Token(Token = "0x400036F")]
	[FieldOffset(Offset = "0x1C")]
	public Vector2 Direction;

	[Token(Token = "0x4000370")]
	[FieldOffset(Offset = "0x28")]
	public AnimationCurve ClearAllCurve;

	[Token(Token = "0x4000371")]
	[FieldOffset(Offset = "0x30")]
	public AnimationCurve RefillCurve;

	[Token(Token = "0x600048F")]
	[Address(RVA = "0xA632A4", Offset = "0xA632A4", VA = "0xA632A4")]
	public CascadingReelParameters()
	{
	}
}
