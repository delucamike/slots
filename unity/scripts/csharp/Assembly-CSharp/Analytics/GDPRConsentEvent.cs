using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200058D")]
public class GDPRConsentEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4002044")]
	[FieldOffset(Offset = "0x10")]
	public bool EmailMarketingConsent;

	[Token(Token = "0x4002045")]
	[FieldOffset(Offset = "0x11")]
	public bool OnDemandAdsConsent;

	[Token(Token = "0x4002046")]
	[FieldOffset(Offset = "0x12")]
	public bool InGameSpecialOffersConsent;

	[Token(Token = "0x6002097")]
	[Address(RVA = "0x18CBC18", Offset = "0x18CBC18", VA = "0x18CBC18")]
	public GDPRConsentEvent()
	{
	}
}
