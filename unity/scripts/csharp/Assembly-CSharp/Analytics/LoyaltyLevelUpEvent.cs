using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200057D")]
public class LoyaltyLevelUpEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001FDD")]
	[FieldOffset(Offset = "0x10")]
	public long BalanceCurrent;

	[Token(Token = "0x4001FDE")]
	[FieldOffset(Offset = "0x18")]
	public long BalancePremium;

	[Token(Token = "0x4001FDF")]
	[FieldOffset(Offset = "0x20")]
	public string Location;

	[Token(Token = "0x4001FE0")]
	[FieldOffset(Offset = "0x28")]
	public long LoyaltyLevel;

	[Token(Token = "0x4001FE1")]
	[FieldOffset(Offset = "0x30")]
	public long LoyaltyPoints;

	[Token(Token = "0x6002085")]
	[Address(RVA = "0x18CC59C", Offset = "0x18CC59C", VA = "0x18CC59C")]
	public LoyaltyLevelUpEvent()
	{
	}
}
