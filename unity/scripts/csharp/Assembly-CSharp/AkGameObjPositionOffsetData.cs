using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000A0B")]
public class AkGameObjPositionOffsetData
{
	[Token(Token = "0x40032DD")]
	[FieldOffset(Offset = "0x10")]
	public bool KeepMe;

	[Token(Token = "0x40032DE")]
	[FieldOffset(Offset = "0x14")]
	public Vector3 positionOffset;

	[Token(Token = "0x600478C")]
	[Address(RVA = "0x198FA28", Offset = "0x198FA28", VA = "0x198FA28")]
	public AkGameObjPositionOffsetData(bool IReallyWantToBeConstructed = false)
	{
	}
}
