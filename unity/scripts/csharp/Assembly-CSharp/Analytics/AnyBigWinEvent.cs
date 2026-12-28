using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200057C")]
public class AnyBigWinEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001FD7")]
	[FieldOffset(Offset = "0x10")]
	public long BalanceCurrent;

	[Token(Token = "0x4001FD8")]
	[FieldOffset(Offset = "0x18")]
	public long BalancePremium;

	[Token(Token = "0x4001FD9")]
	[FieldOffset(Offset = "0x20")]
	public string Location;

	[Token(Token = "0x4001FDA")]
	[FieldOffset(Offset = "0x28")]
	public long LoyaltyLevel;

	[Token(Token = "0x4001FDB")]
	[FieldOffset(Offset = "0x30")]
	public long LoyaltyPoints;

	[Token(Token = "0x4001FDC")]
	[FieldOffset(Offset = "0x38")]
	public int UserLevel;

	[Token(Token = "0x6002084")]
	[Address(RVA = "0x18CA3F8", Offset = "0x18CA3F8", VA = "0x18CA3F8")]
	public AnyBigWinEvent()
	{
	}
}
