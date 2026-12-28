using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000149")]
public class AnimateInCenter : MonoBehaviour
{
	[Token(Token = "0x40005B5")]
	[FieldOffset(Offset = "0x18")]
	public RectTransform ViewPort;

	[Token(Token = "0x40005B6")]
	[FieldOffset(Offset = "0x20")]
	public float DistanceFromCenter;

	[Token(Token = "0x40005B7")]
	[FieldOffset(Offset = "0x24")]
	public float MaxSpeed;

	[Token(Token = "0x40005B8")]
	[FieldOffset(Offset = "0x28")]
	private Animator _animator;

	[Token(Token = "0x40005B9")]
	[FieldOffset(Offset = "0x30")]
	private Transform _transform;

	[Token(Token = "0x40005BA")]
	[FieldOffset(Offset = "0x38")]
	private float _min;

	[Token(Token = "0x40005BB")]
	[FieldOffset(Offset = "0x3C")]
	private float _max;

	[Token(Token = "0x40005BC")]
	[FieldOffset(Offset = "0x40")]
	private float _xPos;

	[Token(Token = "0x40005BD")]
	[FieldOffset(Offset = "0x44")]
	private float _prevXPos;

	[Token(Token = "0x40005BE")]
	[FieldOffset(Offset = "0x48")]
	private bool _isInCenter;

	[Token(Token = "0x40005BF")]
	[FieldOffset(Offset = "0x0")]
	private static int _inCenterHash;

	[Token(Token = "0x6000670")]
	[Address(RVA = "0x18D0BBC", Offset = "0x18D0BBC", VA = "0x18D0BBC")]
	public AnimateInCenter()
	{
	}

	[Token(Token = "0x6000671")]
	[Address(RVA = "0x18D0BD0", Offset = "0x18D0BD0", VA = "0x18D0BD0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000672")]
	[Address(RVA = "0x18D0CA0", Offset = "0x18D0CA0", VA = "0x18D0CA0")]
	private void Update()
	{
	}
}
