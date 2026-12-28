using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20004C0")]
public struct CreditsUpdateVfxData
{
	[Token(Token = "0x4001D17")]
	[FieldOffset(Offset = "0x0")]
	public GameObject VfxPrefab;

	[Token(Token = "0x4001D18")]
	[FieldOffset(Offset = "0x8")]
	public Transform VfxPositionReference;

	[Token(Token = "0x4001D19")]
	[FieldOffset(Offset = "0x10")]
	public float CreditsUpdateDelay;

	[Token(Token = "0x4001D1A")]
	[FieldOffset(Offset = "0x14")]
	public TopCreditsController.CreditsVFXType CreditsType;

	[Token(Token = "0x4001D1B")]
	[FieldOffset(Offset = "0x18")]
	public RectTransform VfxTarget;
}
