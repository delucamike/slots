using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x20005A0")]
public class OutOfCreditsEvent : BaseAnalyticEvent
{
	[Token(Token = "0x40020CC")]
	[FieldOffset(Offset = "0x10")]
	public long BalanceCurrent;

	[Token(Token = "0x40020CD")]
	[FieldOffset(Offset = "0x18")]
	public long BetValue;

	[Token(Token = "0x40020CE")]
	[FieldOffset(Offset = "0x20")]
	public int BetLevel;

	[Token(Token = "0x40020CF")]
	[FieldOffset(Offset = "0x28")]
	public string SlotID;

	[Token(Token = "0x40020D0")]
	[FieldOffset(Offset = "0x30")]
	public string BetSessionID;

	[Token(Token = "0x40020D1")]
	[FieldOffset(Offset = "0x38")]
	public string SlotSessionID;

	[Token(Token = "0x60020B0")]
	[Address(RVA = "0x18CC848", Offset = "0x18CC848", VA = "0x18CC848")]
	public OutOfCreditsEvent(SlotSessionEnd slotSession, SlotMachine slotMachine, BetsController betsController, BetSessionEnd betSession)
	{
	}
}
