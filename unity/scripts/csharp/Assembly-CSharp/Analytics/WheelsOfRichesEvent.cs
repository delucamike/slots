using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200059D")]
public class WheelsOfRichesEvent : BaseAnalyticEvent
{
	[Token(Token = "0x40020B2")]
	[FieldOffset(Offset = "0x10")]
	public long BetValue;

	[Token(Token = "0x40020B3")]
	[FieldOffset(Offset = "0x18")]
	public int BetLevel;

	[Token(Token = "0x40020B4")]
	[FieldOffset(Offset = "0x20")]
	public string BetSessionID;

	[Token(Token = "0x40020B5")]
	[FieldOffset(Offset = "0x28")]
	public string SlotSessionID;

	[Token(Token = "0x40020B6")]
	[FieldOffset(Offset = "0x30")]
	public string SlotID;

	[Token(Token = "0x40020B7")]
	[FieldOffset(Offset = "0x38")]
	public long CreditsWheelsOfRiches;

	[Token(Token = "0x40020B8")]
	[FieldOffset(Offset = "0x40")]
	public int IsHotMetaFeature;

	[Token(Token = "0x40020B9")]
	[FieldOffset(Offset = "0x48")]
	public long BalanceCurrent;

	[Token(Token = "0x40020BA")]
	[FieldOffset(Offset = "0x50")]
	public long BalancePremium;

	[Token(Token = "0x60020AD")]
	[Address(RVA = "0x18CE5FC", Offset = "0x18CE5FC", VA = "0x18CE5FC")]
	public WheelsOfRichesEvent(SlotSessionEnd slotSession, BetSessionEnd betSession, WheelOfRichesHandler.WheelOfRichesOutcome wheelsOfRiches, bool isHotMetaFeature)
	{
	}
}
