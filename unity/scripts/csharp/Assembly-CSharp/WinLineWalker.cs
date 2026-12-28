using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000350")]
public class WinLineWalker : MonoBehaviour
{
	[Token(Token = "0x4001425")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "RangeAttribute", RVA = "0x8350C8", Offset = "0x8350C8")]
	public int LoopsCount;

	[Token(Token = "0x4001426")]
	[FieldOffset(Offset = "0x1C")]
	public float TimeBetweenLoops;

	[Token(Token = "0x4001427")]
	[FieldOffset(Offset = "0x20")]
	private Vector3[] _lineVertices;

	[Token(Token = "0x4001428")]
	[FieldOffset(Offset = "0x28")]
	private Vector3 _startMarker;

	[Token(Token = "0x4001429")]
	[FieldOffset(Offset = "0x34")]
	private Vector3 _endMarker;

	[Token(Token = "0x400142A")]
	[FieldOffset(Offset = "0x40")]
	private Transform _transform;

	[Token(Token = "0x400142B")]
	[FieldOffset(Offset = "0x48")]
	private float _walkTime;

	[Token(Token = "0x400142C")]
	[FieldOffset(Offset = "0x4C")]
	private int _currentVectorIndex;

	[Token(Token = "0x400142D")]
	[FieldOffset(Offset = "0x50")]
	private float _startTime;

	[Token(Token = "0x400142E")]
	[FieldOffset(Offset = "0x54")]
	private float _sectionLength;

	[Token(Token = "0x400142F")]
	[FieldOffset(Offset = "0x58")]
	private float _totalLength;

	[Token(Token = "0x4001430")]
	[FieldOffset(Offset = "0x5C")]
	private float _startTimeBetweenLoops;

	[Token(Token = "0x4001431")]
	[FieldOffset(Offset = "0x60")]
	private bool _isInit;

	[Token(Token = "0x600151E")]
	[Address(RVA = "0x9E9B88", Offset = "0x9E9B88", VA = "0x9E9B88")]
	public WinLineWalker()
	{
	}

	[Token(Token = "0x600151F")]
	[Address(RVA = "0x9E9BB0", Offset = "0x9E9BB0", VA = "0x9E9BB0")]
	private void Update()
	{
	}

	[Token(Token = "0x6001520")]
	[Address(RVA = "0x9E9DC4", Offset = "0x9E9DC4", VA = "0x9E9DC4")]
	private void StartAtBeginning()
	{
	}

	[Token(Token = "0x6001521")]
	[Address(RVA = "0x9E9FC0", Offset = "0x9E9FC0", VA = "0x9E9FC0")]
	public void Initialize(Vector3[] vertices, float lineDisplayTime)
	{
	}

	[Token(Token = "0x6001522")]
	[Address(RVA = "0x9EA158", Offset = "0x9EA158", VA = "0x9EA158")]
	public void Deinitialize()
	{
	}

	[Token(Token = "0x6001523")]
	[Address(RVA = "0x9E9E74", Offset = "0x9E9E74", VA = "0x9E9E74")]
	private void SetPoints()
	{
	}
}
