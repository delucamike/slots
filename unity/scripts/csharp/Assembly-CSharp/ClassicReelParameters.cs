using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000093")]
public class ClassicReelParameters : ScriptableObject
{
	[Token(Token = "0x4000372")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x81D05C", Offset = "0x81D05C")]
	public Vector2 Speed;

	[Token(Token = "0x4000373")]
	[FieldOffset(Offset = "0x20")]
	public bool DoCrankUp;

	[Token(Token = "0x4000374")]
	[FieldOffset(Offset = "0x28")]
	public AnimationCurve CrankUpCurve;

	[Token(Token = "0x4000375")]
	[FieldOffset(Offset = "0x30")]
	public AnimationCurve StartSpinCurve;

	[Token(Token = "0x4000376")]
	[FieldOffset(Offset = "0x38")]
	public AnimationCurve ResolveSpinCurve;

	[Token(Token = "0x4000377")]
	[FieldOffset(Offset = "0x40")]
	public AnimationCurve SpinStopBounceCurve;

	[Token(Token = "0x4000378")]
	[FieldOffset(Offset = "0x48")]
	public AnimationCurve SpinStopSlamCurve;

	[Token(Token = "0x4000379")]
	[FieldOffset(Offset = "0x50")]
	public float PreNudgeDelay;

	[Token(Token = "0x400037A")]
	[FieldOffset(Offset = "0x58")]
	public AnimationCurve NudgeCurve;

	[Token(Token = "0x400037B")]
	[FieldOffset(Offset = "0x60")]
	public int ExtraSkipAmount;

	[Token(Token = "0x6000490")]
	[Address(RVA = "0xA70858", Offset = "0xA70858", VA = "0xA70858")]
	public ClassicReelParameters()
	{
	}
}
