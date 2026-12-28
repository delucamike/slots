using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000597")]
public class BetSessionEnd : BaseAnalyticEvent
{
	[Token(Token = "0x4002074")]
	[FieldOffset(Offset = "0x10")]
	public bool IsAutoSpin;

	[Token(Token = "0x4002075")]
	[FieldOffset(Offset = "0x18")]
	public long BetValue;

	[Token(Token = "0x4002076")]
	[FieldOffset(Offset = "0x20")]
	public int BetLevel;

	[Token(Token = "0x4002077")]
	[FieldOffset(Offset = "0x28")]
	public string BetSessionID;

	[Token(Token = "0x4002078")]
	[FieldOffset(Offset = "0x30")]
	public bool IsMaxBet;

	[Token(Token = "0x4002079")]
	[FieldOffset(Offset = "0x31")]
	public bool IsMinBet;

	[Token(Token = "0x400207A")]
	[FieldOffset(Offset = "0x38")]
	public string SlotSessionID;

	[Token(Token = "0x400207B")]
	[FieldOffset(Offset = "0x40")]
	public long BalanceCurrent;

	[Token(Token = "0x400207C")]
	[FieldOffset(Offset = "0x48")]
	public long BalancePremium;

	[Token(Token = "0x400207D")]
	[FieldOffset(Offset = "0x50")]
	public int Spins;

	[Token(Token = "0x400207E")]
	[FieldOffset(Offset = "0x54")]
	public int FreebiesSpins;

	[Token(Token = "0x400207F")]
	[FieldOffset(Offset = "0x58")]
	public int JackpotsWon;

	[Token(Token = "0x4002080")]
	[FieldOffset(Offset = "0x5C")]
	public int WhatsInTheBoxWon;

	[Token(Token = "0x4002081")]
	[FieldOffset(Offset = "0x60")]
	public int WheelsOfRichesWon;

	[Token(Token = "0x4002082")]
	[FieldOffset(Offset = "0x68")]
	public long MaxBalance;

	[Token(Token = "0x4002083")]
	[FieldOffset(Offset = "0x70")]
	public long MinBalance;

	[Token(Token = "0x4002084")]
	[FieldOffset(Offset = "0x78")]
	public int SlamStops;

	[Token(Token = "0x4002085")]
	[FieldOffset(Offset = "0x80")]
	public long CreditsWagered;

	[Token(Token = "0x4002086")]
	[FieldOffset(Offset = "0x88")]
	public long CreditsWon;

	[Token(Token = "0x60020A7")]
	[Address(RVA = "0x18CA868", Offset = "0x18CA868", VA = "0x18CA868")]
	public BetSessionEnd(BetSessionStart start, bool isMax)
	{
	}
}
