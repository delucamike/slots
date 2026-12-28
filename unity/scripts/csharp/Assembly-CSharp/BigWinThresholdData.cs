using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000091")]
public class BigWinThresholdData : ScriptableObject
{
	[Token(Token = "0x400036C")]
	[FieldOffset(Offset = "0x18")]
	public string ThresholdName;

	[Token(Token = "0x400036D")]
	[FieldOffset(Offset = "0x20")]
	public int Multiplier;

	[Token(Token = "0x600048E")]
	[Address(RVA = "0x196C8AC", Offset = "0x196C8AC", VA = "0x196C8AC")]
	public BigWinThresholdData()
	{
	}
}
