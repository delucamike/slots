using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000580")]
public class PurchaseBeginEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001FEC")]
	[FieldOffset(Offset = "0x10")]
	public int CreditsIAP;

	[Token(Token = "0x4001FED")]
	[FieldOffset(Offset = "0x18")]
	public string ProductID;

	[Token(Token = "0x4001FEE")]
	[FieldOffset(Offset = "0x20")]
	public int RealCurrencyAmount;

	[Token(Token = "0x4001FEF")]
	[FieldOffset(Offset = "0x28")]
	public string RealCurrencyType;

	[Token(Token = "0x4001FF0")]
	[FieldOffset(Offset = "0x30")]
	public long BalanceCurrent;

	[Token(Token = "0x4001FF1")]
	[FieldOffset(Offset = "0x38")]
	public long BalancePremium;

	[Token(Token = "0x600208A")]
	[Address(RVA = "0x18CCBB8", Offset = "0x18CCBB8", VA = "0x18CCBB8")]
	public PurchaseBeginEvent()
	{
	}
}
