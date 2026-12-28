using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200059E")]
public class SpinXTimesEvent : BaseAnalyticEvent
{
	[Token(Token = "0x40020BB")]
	[FieldOffset(Offset = "0x10")]
	public long BetValue;

	[Token(Token = "0x40020BC")]
	[FieldOffset(Offset = "0x18")]
	public int BetLevel;

	[Token(Token = "0x40020BD")]
	[FieldOffset(Offset = "0x20")]
	public string BetSessionID;

	[Token(Token = "0x40020BE")]
	[FieldOffset(Offset = "0x28")]
	public string SlotSessionID;

	[Token(Token = "0x40020BF")]
	[FieldOffset(Offset = "0x30")]
	public string SlotID;

	[Token(Token = "0x40020C0")]
	[FieldOffset(Offset = "0x38")]
	public int SpinStreak;

	[Token(Token = "0x40020C1")]
	[FieldOffset(Offset = "0x40")]
	public long BalanceCurrent;

	[Token(Token = "0x40020C2")]
	[FieldOffset(Offset = "0x48")]
	public long BalancePremium;

	[Token(Token = "0x60020AE")]
	[Address(RVA = "0x18CE8FC", Offset = "0x18CE8FC", VA = "0x18CE8FC")]
	public SpinXTimesEvent(SlotSessionEnd slotSession, BetSessionEnd betSession, int SpinCount)
	{
	}
}
