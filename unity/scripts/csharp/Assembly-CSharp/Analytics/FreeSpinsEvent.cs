using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000599")]
public class FreeSpinsEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4002088")]
	[FieldOffset(Offset = "0x10")]
	public long BetValue;

	[Token(Token = "0x4002089")]
	[FieldOffset(Offset = "0x18")]
	public int BetLevel;

	[Token(Token = "0x400208A")]
	[FieldOffset(Offset = "0x20")]
	public string BetSessionID;

	[Token(Token = "0x400208B")]
	[FieldOffset(Offset = "0x28")]
	public string SlotSessionID;

	[Token(Token = "0x400208C")]
	[FieldOffset(Offset = "0x30")]
	public string SlotID;

	[Token(Token = "0x400208D")]
	[FieldOffset(Offset = "0x38")]
	public long CreditsFreeSpin;

	[Token(Token = "0x400208E")]
	[FieldOffset(Offset = "0x40")]
	public int InitialFreeSpins;

	[Token(Token = "0x400208F")]
	[FieldOffset(Offset = "0x44")]
	public int FreeSpinsRetriggers;

	[Token(Token = "0x4002090")]
	[FieldOffset(Offset = "0x48")]
	public int TotalFreeSpins;

	[Token(Token = "0x4002091")]
	[FieldOffset(Offset = "0x50")]
	public long BalanceCurrent;

	[Token(Token = "0x4002092")]
	[FieldOffset(Offset = "0x58")]
	public long BalancePremium;

	[Token(Token = "0x60020A9")]
	[Address(RVA = "0x18CB8A0", Offset = "0x18CB8A0", VA = "0x18CB8A0")]
	public FreeSpinsEvent(SlotSessionEnd slotSession, BetSessionEnd betSession, FreeSpinBonus.FreeSpinBonusOutcome freeSpins)
	{
	}
}
