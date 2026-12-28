using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200057A")]
public class FacebookConnectEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001FCB")]
	[FieldOffset(Offset = "0x10")]
	public long BalanceCurrent;

	[Token(Token = "0x4001FCC")]
	[FieldOffset(Offset = "0x18")]
	public long BalancePremium;

	[Token(Token = "0x4001FCD")]
	[FieldOffset(Offset = "0x20")]
	public string Location;

	[Token(Token = "0x4001FCE")]
	[FieldOffset(Offset = "0x28")]
	public long LoyaltyLevel;

	[Token(Token = "0x4001FCF")]
	[FieldOffset(Offset = "0x30")]
	public long LoyaltyPoints;

	[Token(Token = "0x4001FD0")]
	[FieldOffset(Offset = "0x38")]
	public int UserLevel;

	[Token(Token = "0x6002082")]
	[Address(RVA = "0x18CB56C", Offset = "0x18CB56C", VA = "0x18CB56C")]
	public FacebookConnectEvent()
	{
	}
}
