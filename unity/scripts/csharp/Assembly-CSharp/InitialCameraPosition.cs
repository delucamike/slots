using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000154")]
public class InitialCameraPosition : MonoBehaviour
{
	[Token(Token = "0x40005F6")]
	[FieldOffset(Offset = "0x18")]
	public float X;

	[Token(Token = "0x40005F7")]
	[FieldOffset(Offset = "0x1C")]
	public float Y;

	[Token(Token = "0x40005F8")]
	[FieldOffset(Offset = "0x20")]
	public float Z;

	[Token(Token = "0x600069B")]
	[Address(RVA = "0x8FD7CC", Offset = "0x8FD7CC", VA = "0x8FD7CC")]
	public InitialCameraPosition()
	{
	}

	[Token(Token = "0x600069C")]
	[Address(RVA = "0x8FD7DC", Offset = "0x8FD7DC", VA = "0x8FD7DC")]
	private void Start()
	{
	}

	[Token(Token = "0x600069D")]
	[Address(RVA = "0x8FD7E0", Offset = "0x8FD7E0", VA = "0x8FD7E0")]
	public void RepositionCamera()
	{
	}
}
