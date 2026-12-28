using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000593")]
public class SlotMachineAnalyticsHandler
{
	[Token(Token = "0x400205B")]
	[FieldOffset(Offset = "0x10")]
	private SlotMachine _currentSlotMachine;

	[Token(Token = "0x400205C")]
	[FieldOffset(Offset = "0x18")]
	private BetsController _currentBetsController;

	[Token(Token = "0x400205D")]
	[FieldOffset(Offset = "0x20")]
	private SlotSessionEnd _currentSlotSession;

	[Token(Token = "0x400205E")]
	[FieldOffset(Offset = "0x28")]
	private BetSessionEnd _currentBetSession;

	[Token(Token = "0x400205F")]
	[FieldOffset(Offset = "0x30")]
	private int _spinCount;

	[Token(Token = "0x4002060")]
	private const int SpinXTimes = 10;

	[Token(Token = "0x600209C")]
	[Address(RVA = "0x18CCD94", Offset = "0x18CCD94", VA = "0x18CCD94")]
	public SlotMachineAnalyticsHandler()
	{
	}

	[Token(Token = "0x600209D")]
	[Address(RVA = "0x18CCD9C", Offset = "0x18CCD9C", VA = "0x18CCD9C")]
	public void InitializeHandler(SlotMachine currentSlot, BetsController currentBets)
	{
	}

	[Token(Token = "0x600209E")]
	[Address(RVA = "0x18CD208", Offset = "0x18CD208", VA = "0x18CD208")]
	public void TeardownHandler()
	{
	}

	[Token(Token = "0x600209F")]
	[Address(RVA = "0x18CD3B0", Offset = "0x18CD3B0", VA = "0x18CD3B0")]
	private void AnalyseOutcome(SpinSequenceOutcome outcome)
	{
	}

	[Token(Token = "0x60020A0")]
	[Address(RVA = "0x18CEA30", Offset = "0x18CEA30", VA = "0x18CEA30")]
	private void InsufficientFunds()
	{
	}

	[Token(Token = "0x60020A1")]
	[Address(RVA = "0x18CEADC", Offset = "0x18CEADC", VA = "0x18CEADC")]
	public bool HasFreeSpinOutcome(BaseOutcome baseOutcome)
	{
		return default;
	}

	[Token(Token = "0x60020A2")]
	[Address(RVA = "0x18CECD4", Offset = "0x18CECD4", VA = "0x18CECD4")]
	public bool HasFreeSpinRetriggerOutcome(BaseOutcome baseOutcome)
	{
		return default;
	}

	[Token(Token = "0x60020A3")]
	[Address(RVA = "0x18CEE94", Offset = "0x18CEE94", VA = "0x18CEE94")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x843868", Offset = "0x843868")]
	private bool _003CAnalyseOutcome_003Em__0(BonusGameOutcome o)
	{
		return default;
	}
}
