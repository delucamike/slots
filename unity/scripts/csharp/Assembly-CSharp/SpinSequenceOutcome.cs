using Il2CppDummyDll;

[Token(Token = "0x20002FB")]
public class SpinSequenceOutcome : BaseOutcome
{
	[Token(Token = "0x4001191")]
	[FieldOffset(Offset = "0x40")]
	public long Bet;

	[Token(Token = "0x4001192")]
	[FieldOffset(Offset = "0x48")]
	public bool AutoSpin;

	[Token(Token = "0x4001193")]
	[FieldOffset(Offset = "0x49")]
	public bool Freebie;

	[Token(Token = "0x600125E")]
	[Address(RVA = "0xA970BC", Offset = "0xA970BC", VA = "0xA970BC")]
	public SpinSequenceOutcome()
	{
	}

	[Token(Token = "0x600125F")]
	[Address(RVA = "0xA970C4", Offset = "0xA970C4", VA = "0xA970C4", Slot = "5")]
	protected override string OutcomeToString()
	{
		return null;
	}
}
