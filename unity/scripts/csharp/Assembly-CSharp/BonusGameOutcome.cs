using Il2CppDummyDll;

[Token(Token = "0x2000209")]
public class BonusGameOutcome : BaseOutcome
{
	[Token(Token = "0x4000B61")]
	[FieldOffset(Offset = "0x40")]
	public bool HasPlayedBonus;

	[Token(Token = "0x4000B62")]
	[FieldOffset(Offset = "0x41")]
	public bool HasBigWinMultiplication;

	[Token(Token = "0x4000B63")]
	[FieldOffset(Offset = "0x42")]
	public bool AppliedBigWinMultiplication;

	[Token(Token = "0x6000D04")]
	[Address(RVA = "0x196F554", Offset = "0x196F554", VA = "0x196F554")]
	public BonusGameOutcome()
	{
	}
}
