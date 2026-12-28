using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000591")]
public class DeeplinkReceivedEvent : BaseAnalyticEvent
{
	[Token(Token = "0x400204B")]
	[FieldOffset(Offset = "0x10")]
	public string CampaignID;

	[Token(Token = "0x400204C")]
	[FieldOffset(Offset = "0x18")]
	public string PromoID;

	[Token(Token = "0x400204D")]
	[FieldOffset(Offset = "0x20")]
	public string Channel;

	[Token(Token = "0x400204E")]
	[FieldOffset(Offset = "0x28")]
	public long BalanceCurrent;

	[Token(Token = "0x400204F")]
	[FieldOffset(Offset = "0x30")]
	public long BalancePremium;

	[Token(Token = "0x600209B")]
	[Address(RVA = "0x18CB2E8", Offset = "0x18CB2E8", VA = "0x18CB2E8")]
	public DeeplinkReceivedEvent(string campaignID, string promoID, string channel)
	{
	}
}
