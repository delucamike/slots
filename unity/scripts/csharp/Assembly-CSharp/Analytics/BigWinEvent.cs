using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200059B")]
public class BigWinEvent : BaseAnalyticEvent
{
	[Token(Token = "0x400209B")]
	[FieldOffset(Offset = "0x10")]
	public long BetValue;

	[Token(Token = "0x400209C")]
	[FieldOffset(Offset = "0x18")]
	public int BetLevel;

	[Token(Token = "0x400209D")]
	[FieldOffset(Offset = "0x20")]
	public string BetSessionID;

	[Token(Token = "0x400209E")]
	[FieldOffset(Offset = "0x28")]
	public string SlotSessionID;

	[Token(Token = "0x400209F")]
	[FieldOffset(Offset = "0x30")]
	public string SlotID;

	[Token(Token = "0x40020A0")]
	[FieldOffset(Offset = "0x38")]
	public long CreditsBigWin;

	[Token(Token = "0x40020A1")]
	[FieldOffset(Offset = "0x40")]
	public int BigWinMultiplier;

	[Token(Token = "0x40020A2")]
	[FieldOffset(Offset = "0x44")]
	public int BigWinLevel;

	[Token(Token = "0x40020A3")]
	[FieldOffset(Offset = "0x48")]
	public float BreakTheBankMultiplier;

	[Token(Token = "0x40020A4")]
	[FieldOffset(Offset = "0x50")]
	public long BalanceCurrent;

	[Token(Token = "0x40020A5")]
	[FieldOffset(Offset = "0x58")]
	public long BalancePremium;

	[Token(Token = "0x60020AB")]
	[Address(RVA = "0x18CABE8", Offset = "0x18CABE8", VA = "0x18CABE8")]
	public BigWinEvent(SlotSessionEnd slotSession, BetSessionEnd betSession, BigWinController.BigWinOutcome bigWin, float breakTheBankMultiplier = 1f)
	{
	}
}
