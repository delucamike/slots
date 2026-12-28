using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000004")]
public class SpriteMaskExample06Rotator : MonoBehaviour
{
	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x18")]
	public Transform[] clockwise;

	[Token(Token = "0x4000009")]
	[FieldOffset(Offset = "0x20")]
	public Transform[] counterclockwise;

	[Token(Token = "0x6000006")]
	[Address(RVA = "0xA9E97C", Offset = "0xA9E97C", VA = "0xA9E97C")]
	public SpriteMaskExample06Rotator()
	{
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0xA9E984", Offset = "0xA9E984", VA = "0xA9E984")]
	private void Update()
	{
	}
}
