using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200056E")]
public class MarketingInfoEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F96")]
	[FieldOffset(Offset = "0x10")]
	public string Email;

	[Token(Token = "0x4001F97")]
	[FieldOffset(Offset = "0x18")]
	public string FirstName;

	[Token(Token = "0x4001F98")]
	[FieldOffset(Offset = "0x20")]
	public string LastName;

	[Token(Token = "0x600206D")]
	[Address(RVA = "0x18CC6EC", Offset = "0x18CC6EC", VA = "0x18CC6EC")]
	public MarketingInfoEvent(string email, string firstName, string lastName)
	{
	}
}
