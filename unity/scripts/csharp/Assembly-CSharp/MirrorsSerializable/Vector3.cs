using Il2CppDummyDll;
using UnityEngine;

namespace MirrorsSerializable;

[Token(Token = "0x2000660")]
public class Vector3
{
	[Token(Token = "0x40024AB")]
	[FieldOffset(Offset = "0x10")]
	public float x;

	[Token(Token = "0x40024AC")]
	[FieldOffset(Offset = "0x14")]
	public float y;

	[Token(Token = "0x40024AD")]
	[FieldOffset(Offset = "0x18")]
	public float z;

	[Token(Token = "0x60024C5")]
	[Address(RVA = "0xAC7880", Offset = "0xAC7880", VA = "0xAC7880")]
	public Vector3()
	{
	}

	[Token(Token = "0x60024C6")]
	[Address(RVA = "0xAC78AC", Offset = "0xAC78AC", VA = "0xAC78AC")]
	public Vector3(float vx, float vy, float vz)
	{
	}

	[Token(Token = "0x60024C7")]
	[Address(RVA = "0xAC78F4", Offset = "0xAC78F4", VA = "0xAC78F4")]
	public Vector3(UnityEngine.Vector3 vec)
	{
	}

	[Token(Token = "0x60024C8")]
	[Address(RVA = "0xAC793C", Offset = "0xAC793C", VA = "0xAC793C")]
	public UnityEngine.Vector3 ToUEVector3()
	{
		return default;
	}
}
