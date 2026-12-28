using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200049B")]
[Attribute(Name = "RequireComponent", RVA = "0x83F888", Offset = "0x83F888")]
public class SheenProgressExposer : MonoBehaviour
{
	[Token(Token = "0x4001C65")]
	[FieldOffset(Offset = "0x18")]
	public Color tint;

	[Token(Token = "0x4001C66")]
	[FieldOffset(Offset = "0x28")]
	public float Progress;

	[Token(Token = "0x4001C67")]
	[FieldOffset(Offset = "0x2C")]
	[Attribute(Name = "RangeAttribute", RVA = "0x83F8EC", Offset = "0x83F8EC")]
	public float Rotation;

	[Token(Token = "0x4001C68")]
	[FieldOffset(Offset = "0x30")]
	public bool AnimateRotation;

	[Token(Token = "0x4001C69")]
	[FieldOffset(Offset = "0x31")]
	public bool AnimateColor;

	[Token(Token = "0x4001C6A")]
	[FieldOffset(Offset = "0x32")]
	public bool InitializeSheen;

	[Token(Token = "0x4001C6B")]
	[FieldOffset(Offset = "0x33")]
	public bool InvertingSheen;

	[Token(Token = "0x4001C6C")]
	[FieldOffset(Offset = "0x38")]
	private Material _material;

	[Token(Token = "0x4001C6D")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float _initialScale;

	[Token(Token = "0x6001CEB")]
	[Address(RVA = "0x97FE20", Offset = "0x97FE20", VA = "0x97FE20")]
	public SheenProgressExposer()
	{
	}

	[Token(Token = "0x6001CEC")]
	[Address(RVA = "0x97FE58", Offset = "0x97FE58", VA = "0x97FE58")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001CED")]
	[Address(RVA = "0x97FFDC", Offset = "0x97FFDC", VA = "0x97FFDC")]
	private void Update()
	{
	}

	[Token(Token = "0x6001CEE")]
	[Address(RVA = "0x98015C", Offset = "0x98015C", VA = "0x98015C")]
	private void OnDestroy()
	{
	}
}
