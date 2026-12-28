using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000578")]
public class AbandonPurchaseEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001FBD")]
	[FieldOffset(Offset = "0x10")]
	public long BalanceCurrent;

	[Token(Token = "0x4001FBE")]
	[FieldOffset(Offset = "0x18")]
	public long BalancePremium;

	[Token(Token = "0x4001FBF")]
	[FieldOffset(Offset = "0x20")]
	public string Location;

	[Token(Token = "0x4001FC0")]
	[FieldOffset(Offset = "0x28")]
	public long LoyaltyLevel;

	[Token(Token = "0x4001FC1")]
	[FieldOffset(Offset = "0x30")]
	public long LoyaltyPoints;

	[Token(Token = "0x4001FC2")]
	[FieldOffset(Offset = "0x38")]
	public int UserLevel;

	[Token(Token = "0x4001FC3")]
	[FieldOffset(Offset = "0x40")]
	public string ProductId;

	[Token(Token = "0x6002080")]
	[Address(RVA = "0x18CA230", Offset = "0x18CA230", VA = "0x18CA230")]
	public AbandonPurchaseEvent(string productId)
	{
	}
}
