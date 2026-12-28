using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000528")]
public class RotateObject : MonoBehaviour
{
	[Token(Token = "0x4001E78")]
	[FieldOffset(Offset = "0x18")]
	public float RotationSpeed;

	[Token(Token = "0x4001E79")]
	[FieldOffset(Offset = "0x1C")]
	public Vector3 RotationAxis;

	[Token(Token = "0x6001F89")]
	[Address(RVA = "0xA32510", Offset = "0xA32510", VA = "0xA32510")]
	public RotateObject()
	{
	}

	[Token(Token = "0x6001F8A")]
	[Address(RVA = "0xA32578", Offset = "0xA32578", VA = "0xA32578")]
	private void Update()
	{
	}
}
