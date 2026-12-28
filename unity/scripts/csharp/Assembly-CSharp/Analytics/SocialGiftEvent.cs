using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200056C")]
public class SocialGiftEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F92")]
	[FieldOffset(Offset = "0x10")]
	public bool IsGiftSent;

	[Token(Token = "0x4001F93")]
	[FieldOffset(Offset = "0x14")]
	public int GiftAmount;

	[Token(Token = "0x4001F94")]
	[FieldOffset(Offset = "0x18")]
	public string ErrorCode;

	[Token(Token = "0x600206A")]
	[Address(RVA = "0x18CEEF0", Offset = "0x18CEEF0", VA = "0x18CEEF0")]
	public SocialGiftEvent()
	{
	}

	[Token(Token = "0x600206B")]
	[Address(RVA = "0x18CEEF8", Offset = "0x18CEEF8", VA = "0x18CEEF8")]
	public SocialGiftEvent(bool isSent, int giftAmount)
	{
	}
}
