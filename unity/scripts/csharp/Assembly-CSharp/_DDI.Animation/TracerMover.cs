using Il2CppDummyDll;
using UnityEngine;

namespace _DDI.Animation;

[Token(Token = "0x200003B")]
[Attribute(Name = "RequireComponent", RVA = "0x819100", Offset = "0x819100")]
public class TracerMover : MonoBehaviour
{
	[Token(Token = "0x40000FF")]
	[FieldOffset(Offset = "0x18")]
	public float Speed;

	[Token(Token = "0x4000100")]
	[FieldOffset(Offset = "0x1C")]
	[Attribute(Name = "RangeAttribute", RVA = "0x819164", Offset = "0x819164")]
	public float Offset;

	[Token(Token = "0x4000101")]
	[FieldOffset(Offset = "0x20")]
	private float time;

	[Token(Token = "0x4000102")]
	[FieldOffset(Offset = "0x28")]
	private float[] LineX;

	[Token(Token = "0x4000103")]
	[FieldOffset(Offset = "0x30")]
	private float[] LineY;

	[Token(Token = "0x4000104")]
	[FieldOffset(Offset = "0x38")]
	private float[] Rotate;

	[Token(Token = "0x4000105")]
	[FieldOffset(Offset = "0x40")]
	private float[] LineTime;

	[Token(Token = "0x4000106")]
	[FieldOffset(Offset = "0x48")]
	private int Segment;

	[Token(Token = "0x600011C")]
	[Address(RVA = "0x1974C3C", Offset = "0x1974C3C", VA = "0x1974C3C")]
	public TracerMover()
	{
	}

	[Token(Token = "0x600011D")]
	[Address(RVA = "0x1974C44", Offset = "0x1974C44", VA = "0x1974C44")]
	private void Awake()
	{
	}

	[Token(Token = "0x600011E")]
	[Address(RVA = "0x1975634", Offset = "0x1975634", VA = "0x1975634")]
	private void Update()
	{
	}

	[Token(Token = "0x600011F")]
	[Address(RVA = "0x19752BC", Offset = "0x19752BC", VA = "0x19752BC")]
	private float evalX()
	{
		return default;
	}

	[Token(Token = "0x6000120")]
	[Address(RVA = "0x19753E4", Offset = "0x19753E4", VA = "0x19753E4")]
	private float evalY()
	{
		return default;
	}

	[Token(Token = "0x6000121")]
	[Address(RVA = "0x197550C", Offset = "0x197550C", VA = "0x197550C")]
	private float evalR()
	{
		return default;
	}
}
