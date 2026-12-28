using Il2CppDummyDll;
using UnityEngine;

namespace MirrorsSerializable;

[Token(Token = "0x200065F")]
public class Quaternion
{
	[Token(Token = "0x40024A7")]
	[FieldOffset(Offset = "0x10")]
	public float x;

	[Token(Token = "0x40024A8")]
	[FieldOffset(Offset = "0x14")]
	public float y;

	[Token(Token = "0x40024A9")]
	[FieldOffset(Offset = "0x18")]
	public float z;

	[Token(Token = "0x40024AA")]
	[FieldOffset(Offset = "0x1C")]
	public float w;

	[Token(Token = "0x60024C1")]
	[Address(RVA = "0xAC7784", Offset = "0xAC7784", VA = "0xAC7784")]
	public Quaternion()
	{
	}

	[Token(Token = "0x60024C2")]
	[Address(RVA = "0xAC77B4", Offset = "0xAC77B4", VA = "0xAC77B4")]
	public Quaternion(float qx, float qy, float qz, float qw)
	{
	}

	[Token(Token = "0x60024C3")]
	[Address(RVA = "0xAC7800", Offset = "0xAC7800", VA = "0xAC7800")]
	public Quaternion(UnityEngine.Quaternion quat)
	{
	}

	[Token(Token = "0x60024C4")]
	[Address(RVA = "0xAC784C", Offset = "0xAC784C", VA = "0xAC784C")]
	public UnityEngine.Quaternion ToUEQuaternion()
	{
		return default;
	}
}
