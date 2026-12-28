using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000120")]
public class WinlineParameters : ScriptableObject
{
	[Token(Token = "0x400051C")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x81DF5C", Offset = "0x81DF5C")]
	public float BurstLineMinimumStartDelay;

	[Token(Token = "0x400051D")]
	[FieldOffset(Offset = "0x1C")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x81DF94", Offset = "0x81DF94")]
	public float TotalBurstMinimumTime;

	[Token(Token = "0x400051E")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x81DFCC", Offset = "0x81DFCC")]
	public float TotalBurstMaximumTime;

	[Token(Token = "0x400051F")]
	[FieldOffset(Offset = "0x24")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x81E004", Offset = "0x81E004")]
	public float BurstLineDisplayTime;

	[Token(Token = "0x4000520")]
	[FieldOffset(Offset = "0x28")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x81E03C", Offset = "0x81E03C")]
	public float OneLineDisplayTime;

	[Token(Token = "0x4000521")]
	[FieldOffset(Offset = "0x2C")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x81E074", Offset = "0x81E074")]
	public float OneLineDelayTime;

	[Token(Token = "0x60005BF")]
	[Address(RVA = "0x9E9B60", Offset = "0x9E9B60", VA = "0x9E9B60")]
	public WinlineParameters()
	{
	}
}
