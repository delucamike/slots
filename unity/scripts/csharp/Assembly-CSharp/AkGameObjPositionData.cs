using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A0A")]
public class AkGameObjPositionData
{
	[Token(Token = "0x40032DA")]
	[FieldOffset(Offset = "0x10")]
	public Vector3 forward;

	[Token(Token = "0x40032DB")]
	[FieldOffset(Offset = "0x1C")]
	public Vector3 position;

	[Token(Token = "0x40032DC")]
	[FieldOffset(Offset = "0x28")]
	public Vector3 up;

	[Token(Token = "0x600478B")]
	[Address(RVA = "0x198E094", Offset = "0x198E094", VA = "0x198E094")]
	public AkGameObjPositionData()
	{
	}
}
