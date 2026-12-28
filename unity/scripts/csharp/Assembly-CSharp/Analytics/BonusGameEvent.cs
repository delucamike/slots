using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200059A")]
public class BonusGameEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4002093")]
	[FieldOffset(Offset = "0x10")]
	public long BetValue;

	[Token(Token = "0x4002094")]
	[FieldOffset(Offset = "0x18")]
	public int BetLevel;

	[Token(Token = "0x4002095")]
	[FieldOffset(Offset = "0x20")]
	public string BetSessionID;

	[Token(Token = "0x4002096")]
	[FieldOffset(Offset = "0x28")]
	public string SlotSessionID;

	[Token(Token = "0x4002097")]
	[FieldOffset(Offset = "0x30")]
	public string SlotID;

	[Token(Token = "0x4002098")]
	[FieldOffset(Offset = "0x38")]
	public long CreditsBonusGame;

	[Token(Token = "0x4002099")]
	[FieldOffset(Offset = "0x40")]
	public long BalanceCurrent;

	[Token(Token = "0x400209A")]
	[FieldOffset(Offset = "0x48")]
	public long BalancePremium;

	[Token(Token = "0x60020AA")]
	[Address(RVA = "0x18CAD6C", Offset = "0x18CAD6C", VA = "0x18CAD6C")]
	public BonusGameEvent(SlotSessionEnd slotSession, BetSessionEnd betSession, BonusGameOutcome outcome)
	{
	}
}
