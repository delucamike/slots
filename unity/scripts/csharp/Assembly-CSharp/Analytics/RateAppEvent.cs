using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200056A")]
public class RateAppEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F8C")]
	[FieldOffset(Offset = "0x10")]
	public int AppRating;

	[Token(Token = "0x4001F8D")]
	[FieldOffset(Offset = "0x18")]
	public string Source;

	[Token(Token = "0x6002068")]
	[Address(RVA = "0x18CCCA4", Offset = "0x18CCCA4", VA = "0x18CCCA4")]
	public RateAppEvent(string source, int rating)
	{
	}
}
