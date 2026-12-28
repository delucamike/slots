using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000006")]
public class SpriteMaskExample06Translator : MonoBehaviour
{
	[Token(Token = "0x400000B")]
	[FieldOffset(Offset = "0x18")]
	public Transform target;

	[Token(Token = "0x400000C")]
	[FieldOffset(Offset = "0x20")]
	public Vector2 min;

	[Token(Token = "0x400000D")]
	[FieldOffset(Offset = "0x28")]
	public Vector2 max;

	[Token(Token = "0x400000E")]
	[FieldOffset(Offset = "0x30")]
	private Vector2 basePosition;

	[Token(Token = "0x400000F")]
	[FieldOffset(Offset = "0x38")]
	private Vector2 deltaPosition;

	[Token(Token = "0x600000A")]
	[Address(RVA = "0xA9EBA0", Offset = "0xA9EBA0", VA = "0xA9EBA0")]
	public SpriteMaskExample06Translator()
	{
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0xA9EBA8", Offset = "0xA9EBA8", VA = "0xA9EBA8")]
	private void Start()
	{
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0xA9EC74", Offset = "0xA9EC74", VA = "0xA9EC74")]
	private void Update()
	{
	}
}
