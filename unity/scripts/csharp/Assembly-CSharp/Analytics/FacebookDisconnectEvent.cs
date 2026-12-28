using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200057B")]
public class FacebookDisconnectEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001FD1")]
	[FieldOffset(Offset = "0x10")]
	public long BalanceCurrent;

	[Token(Token = "0x4001FD2")]
	[FieldOffset(Offset = "0x18")]
	public long BalancePremium;

	[Token(Token = "0x4001FD3")]
	[FieldOffset(Offset = "0x20")]
	public string Location;

	[Token(Token = "0x4001FD4")]
	[FieldOffset(Offset = "0x28")]
	public long LoyaltyLevel;

	[Token(Token = "0x4001FD5")]
	[FieldOffset(Offset = "0x30")]
	public long LoyaltyPoints;

	[Token(Token = "0x4001FD6")]
	[FieldOffset(Offset = "0x38")]
	public int UserLevel;

	[Token(Token = "0x6002083")]
	[Address(RVA = "0x18CB6E4", Offset = "0x18CB6E4", VA = "0x18CB6E4")]
	public FacebookDisconnectEvent()
	{
	}
}
