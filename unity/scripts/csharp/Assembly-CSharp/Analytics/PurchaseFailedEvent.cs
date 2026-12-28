using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000582")]
public class PurchaseFailedEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001FF9")]
	[FieldOffset(Offset = "0x10")]
	public string ErrorCode;

	[Token(Token = "0x4001FFA")]
	[FieldOffset(Offset = "0x18")]
	public string ProductID;

	[Token(Token = "0x4001FFB")]
	[FieldOffset(Offset = "0x20")]
	public string RealCurrencyType;

	[Token(Token = "0x4001FFC")]
	[FieldOffset(Offset = "0x28")]
	public int RealCurrencyAmount;

	[Token(Token = "0x600208D")]
	[Address(RVA = "0x18CCC9C", Offset = "0x18CCC9C", VA = "0x18CCC9C")]
	public PurchaseFailedEvent()
	{
	}
}
