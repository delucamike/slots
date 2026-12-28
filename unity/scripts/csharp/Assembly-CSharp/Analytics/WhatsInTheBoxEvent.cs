using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200059F")]
public class WhatsInTheBoxEvent : BaseAnalyticEvent
{
	[Token(Token = "0x40020C3")]
	[FieldOffset(Offset = "0x10")]
	public long BetValue;

	[Token(Token = "0x40020C4")]
	[FieldOffset(Offset = "0x18")]
	public int BetLevel;

	[Token(Token = "0x40020C5")]
	[FieldOffset(Offset = "0x20")]
	public string BetSessionID;

	[Token(Token = "0x40020C6")]
	[FieldOffset(Offset = "0x28")]
	public string SlotSessionID;

	[Token(Token = "0x40020C7")]
	[FieldOffset(Offset = "0x30")]
	public string SlotID;

	[Token(Token = "0x40020C8")]
	[FieldOffset(Offset = "0x38")]
	public long CreditsWhatsInTheBox;

	[Token(Token = "0x40020C9")]
	[FieldOffset(Offset = "0x40")]
	public int IsHotMetaFeature;

	[Token(Token = "0x40020CA")]
	[FieldOffset(Offset = "0x48")]
	public long BalanceCurrent;

	[Token(Token = "0x40020CB")]
	[FieldOffset(Offset = "0x50")]
	public long BalancePremium;

	[Token(Token = "0x60020AF")]
	[Address(RVA = "0x18CE77C", Offset = "0x18CE77C", VA = "0x18CE77C")]
	public WhatsInTheBoxEvent(SlotSessionEnd slotSession, BetSessionEnd betSession, WhatsInTheBoxHandler.WhatsInTheBoxOutcome WhatsInTheBox, bool isHotMetaFeature)
	{
	}
}
