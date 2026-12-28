using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200059C")]
public class JackpotEvent : BaseAnalyticEvent
{
	[Token(Token = "0x40020A6")]
	[FieldOffset(Offset = "0x10")]
	public long BetValue;

	[Token(Token = "0x40020A7")]
	[FieldOffset(Offset = "0x18")]
	public int BetLevel;

	[Token(Token = "0x40020A8")]
	[FieldOffset(Offset = "0x20")]
	public string BetSessionID;

	[Token(Token = "0x40020A9")]
	[FieldOffset(Offset = "0x28")]
	public string SlotSessionID;

	[Token(Token = "0x40020AA")]
	[FieldOffset(Offset = "0x30")]
	public string SlotID;

	[Token(Token = "0x40020AB")]
	[FieldOffset(Offset = "0x38")]
	public long CreditsJackpot;

	[Token(Token = "0x40020AC")]
	[FieldOffset(Offset = "0x40")]
	public bool IsMaxJackPotLevel;

	[Token(Token = "0x40020AD")]
	[FieldOffset(Offset = "0x44")]
	public int JackPotLevel;

	[Token(Token = "0x40020AE")]
	[FieldOffset(Offset = "0x48")]
	public float JackPotRatio;

	[Token(Token = "0x40020AF")]
	[FieldOffset(Offset = "0x4C")]
	public int IsHotMetaFeature;

	[Token(Token = "0x40020B0")]
	[FieldOffset(Offset = "0x50")]
	public long BalanceCurrent;

	[Token(Token = "0x40020B1")]
	[FieldOffset(Offset = "0x58")]
	public long BalancePremium;

	[Token(Token = "0x60020AC")]
	[Address(RVA = "0x18CC0E0", Offset = "0x18CC0E0", VA = "0x18CC0E0")]
	public JackpotEvent(SlotSessionEnd slotSession, BetSessionEnd betSession, MultiJackpot.MultiJackpotOutcome jackpot, bool isHotMetaFeature)
	{
	}
}
