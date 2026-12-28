using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200056D")]
public class SocialInviteEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F95")]
	[FieldOffset(Offset = "0x10")]
	public string ErrorCode;

	[Token(Token = "0x600206C")]
	[Address(RVA = "0x18CEF90", Offset = "0x18CEF90", VA = "0x18CEF90")]
	public SocialInviteEvent()
	{
	}
}
