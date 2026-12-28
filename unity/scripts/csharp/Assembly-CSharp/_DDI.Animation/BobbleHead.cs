using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace _DDI.Animation;

[Token(Token = "0x2000020")]
public class BobbleHead : MonoBehaviour
{
	[Token(Token = "0x4000086")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x818798", Offset = "0x818798")]
	public float inputFactorX;

	[Token(Token = "0x4000087")]
	[FieldOffset(Offset = "0x1C")]
	public float inputFactorY;

	[Token(Token = "0x4000088")]
	[FieldOffset(Offset = "0x20")]
	public float decayFactor;

	[Token(Token = "0x4000089")]
	[FieldOffset(Offset = "0x24")]
	public float springyness;

	[Token(Token = "0x400008A")]
	[FieldOffset(Offset = "0x28")]
	public float tiltFactor;

	[Token(Token = "0x400008B")]
	[FieldOffset(Offset = "0x2C")]
	public float slideFactor;

	[Token(Token = "0x400008C")]
	[FieldOffset(Offset = "0x30")]
	public AnimationCurve tilt;

	[Token(Token = "0x400008D")]
	[FieldOffset(Offset = "0x38")]
	public AnimationCurve slide;

	[Token(Token = "0x400008E")]
	[FieldOffset(Offset = "0x40")]
	public Transform bobbleTarget;

	[Token(Token = "0x400008F")]
	[FieldOffset(Offset = "0x48")]
	public float energy;

	[Token(Token = "0x4000090")]
	[FieldOffset(Offset = "0x4C")]
	public float maxEnergy;

	[Token(Token = "0x4000091")]
	[FieldOffset(Offset = "0x50")]
	protected float rebound;

	[Token(Token = "0x4000092")]
	[FieldOffset(Offset = "0x54")]
	protected Vector3 startPosition;

	[Token(Token = "0x4000093")]
	[FieldOffset(Offset = "0x60")]
	protected Vector3 startRotation;

	[Token(Token = "0x4000094")]
	[FieldOffset(Offset = "0x6C")]
	protected Vector3 lastFrame;

	[Token(Token = "0x4000095")]
	[FieldOffset(Offset = "0x78")]
	private ScrollRect _scrollRect;

	[Token(Token = "0x60000B5")]
	[Address(RVA = "0x19741E4", Offset = "0x19741E4", VA = "0x19741E4")]
	public BobbleHead()
	{
	}

	[Token(Token = "0x60000B6")]
	[Address(RVA = "0x19743E0", Offset = "0x19743E0", VA = "0x19743E0")]
	private void Start()
	{
	}

	[Token(Token = "0x60000B7")]
	[Address(RVA = "0x19744F0", Offset = "0x19744F0", VA = "0x19744F0")]
	private void Update()
	{
	}

	[Token(Token = "0x60000B8")]
	[Address(RVA = "0x19746E0", Offset = "0x19746E0", VA = "0x19746E0")]
	private void GatherEnergy()
	{
	}

	[Token(Token = "0x60000B9")]
	[Address(RVA = "0x19749A0", Offset = "0x19749A0", VA = "0x19749A0")]
	public void SetEnergy(float value)
	{
	}

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x1974834", Offset = "0x1974834", VA = "0x1974834")]
	private bool IsAtScrollRectLimit()
	{
		return default;
	}
}
