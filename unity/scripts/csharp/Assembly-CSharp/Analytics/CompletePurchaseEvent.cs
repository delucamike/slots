using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000579")]
public class CompletePurchaseEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001FC4")]
	[FieldOffset(Offset = "0x10")]
	public long BalanceCurrent;

	[Token(Token = "0x4001FC5")]
	[FieldOffset(Offset = "0x18")]
	public long BalancePremium;

	[Token(Token = "0x4001FC6")]
	[FieldOffset(Offset = "0x20")]
	public string Location;

	[Token(Token = "0x4001FC7")]
	[FieldOffset(Offset = "0x28")]
	public long LoyaltyLevel;

	[Token(Token = "0x4001FC8")]
	[FieldOffset(Offset = "0x30")]
	public long LoyaltyPoints;

	[Token(Token = "0x4001FC9")]
	[FieldOffset(Offset = "0x38")]
	public int UserLevel;

	[Token(Token = "0x4001FCA")]
	[FieldOffset(Offset = "0x40")]
	public string ProductId;

	[Token(Token = "0x6002081")]
	[Address(RVA = "0x18CB0BC", Offset = "0x18CB0BC", VA = "0x18CB0BC")]
	public CompletePurchaseEvent(string productId)
	{
	}
}
