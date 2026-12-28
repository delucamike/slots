using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

[Token(Token = "0x2000208")]
public class BonusGameParameters
{
	[Token(Token = "0x4000B55")]
	[FieldOffset(Offset = "0x10")]
	public int BonusCount;

	[Token(Token = "0x4000B56")]
	[FieldOffset(Offset = "0x18")]
	public double Bet;

	[Token(Token = "0x4000B57")]
	[FieldOffset(Offset = "0x20")]
	public SpinController Caller;

	[Token(Token = "0x4000B58")]
	[FieldOffset(Offset = "0x28")]
	public int PlayCount;

	[Token(Token = "0x4000B59")]
	[FieldOffset(Offset = "0x2C")]
	public int MaxPlayCount;

	[Token(Token = "0x4000B5A")]
	[FieldOffset(Offset = "0x30")]
	public int MaxRetrigger;

	[Token(Token = "0x4000B5B")]
	[FieldOffset(Offset = "0x34")]
	public int Multiplier;

	[Token(Token = "0x4000B5C")]
	[FieldOffset(Offset = "0x38")]
	public long SpinWin;

	[Token(Token = "0x4000B5D")]
	[FieldOffset(Offset = "0x40")]
	public bool PlayIntro;

	[Token(Token = "0x4000B5E")]
	[FieldOffset(Offset = "0x41")]
	public bool PlayOutro;

	[Token(Token = "0x4000B5F")]
	[FieldOffset(Offset = "0x42")]
	public bool PlayBonus;

	[Token(Token = "0x4000B60")]
	[FieldOffset(Offset = "0x48")]
	public CellPopulationOutcome SpinPopulation;

	[Token(Token = "0x6000D03")]
	[Address(RVA = "0x196F4A8", Offset = "0x196F4A8", VA = "0x196F4A8")]
	public BonusGameParameters()
	{
	}
}
