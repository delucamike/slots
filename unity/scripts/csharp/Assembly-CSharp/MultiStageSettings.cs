using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200029E")]
public class MultiStageSettings
{
	[Token(Token = "0x4000F72")]
	[FieldOffset(Offset = "0x10")]
	public int PicksPerStage;

	[Token(Token = "0x4000F73")]
	[FieldOffset(Offset = "0x14")]
	public float WaitTimeAfterStage;

	[Token(Token = "0x4000F74")]
	[FieldOffset(Offset = "0x18")]
	public double Bet;

	[Token(Token = "0x6001064")]
	[Address(RVA = "0xAE2F30", Offset = "0xAE2F30", VA = "0xAE2F30")]
	public MultiStageSettings()
	{
	}
}
