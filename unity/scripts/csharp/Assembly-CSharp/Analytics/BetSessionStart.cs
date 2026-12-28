using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000596")]
public class BetSessionStart : BaseAnalyticEvent
{
	[Token(Token = "0x400206A")]
	private const string _kBetSessionPrefix = "B";

	[Token(Token = "0x400206B")]
	[FieldOffset(Offset = "0x10")]
	public bool IsAutoSpin;

	[Token(Token = "0x400206C")]
	[FieldOffset(Offset = "0x18")]
	public long BetValue;

	[Token(Token = "0x400206D")]
	[FieldOffset(Offset = "0x20")]
	public int BetLevel;

	[Token(Token = "0x400206E")]
	[FieldOffset(Offset = "0x28")]
	public string BetSessionID;

	[Token(Token = "0x400206F")]
	[FieldOffset(Offset = "0x30")]
	public bool IsMaxBet;

	[Token(Token = "0x4002070")]
	[FieldOffset(Offset = "0x31")]
	public bool IsMinBet;

	[Token(Token = "0x4002071")]
	[FieldOffset(Offset = "0x38")]
	public string SlotSessionID;

	[Token(Token = "0x4002072")]
	[FieldOffset(Offset = "0x40")]
	public long BalanceCurrent;

	[Token(Token = "0x4002073")]
	[FieldOffset(Offset = "0x48")]
	public long BalancePremium;

	[Token(Token = "0x60020A6")]
	[Address(RVA = "0x18CA9F4", Offset = "0x18CA9F4", VA = "0x18CA9F4")]
	public BetSessionStart(string slotSession, SpinSequenceOutcome outcome, int betLevel, bool isMax, bool isMin)
	{
	}
}
