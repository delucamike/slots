using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000EB")]
public class ReelsControllerParameters : ScriptableObject
{
	[Token(Token = "0x4000493")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x81DAF8", Offset = "0x81DAF8")]
	public float StartSpinDelay;

	[Token(Token = "0x4000494")]
	[FieldOffset(Offset = "0x1C")]
	public float MinimumSpinTime;

	[Token(Token = "0x4000495")]
	[FieldOffset(Offset = "0x20")]
	public float DelayBetweenPreSpins;

	[Token(Token = "0x4000496")]
	[FieldOffset(Offset = "0x24")]
	public float DelayAfterPreSpins;

	[Token(Token = "0x4000497")]
	[FieldOffset(Offset = "0x28")]
	public float DelayBetweenReelStart;

	[Token(Token = "0x4000498")]
	[FieldOffset(Offset = "0x2C")]
	public float DelayBetweenReelStop;

	[Token(Token = "0x4000499")]
	[FieldOffset(Offset = "0x30")]
	public float DelayBetweenPostSpins;

	[Token(Token = "0x6000552")]
	[Address(RVA = "0xA1B164", Offset = "0xA1B164", VA = "0xA1B164")]
	public ReelsControllerParameters()
	{
	}
}
