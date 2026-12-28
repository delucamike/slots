using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000598")]
public class SpinOutcomeEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4002087")]
	[FieldOffset(Offset = "0x10")]
	public SpinSequenceOutcome Outcome;

	[Token(Token = "0x60020A8")]
	[Address(RVA = "0x18CE5D0", Offset = "0x18CE5D0", VA = "0x18CE5D0")]
	public SpinOutcomeEvent(SpinSequenceOutcome o)
	{
	}
}
