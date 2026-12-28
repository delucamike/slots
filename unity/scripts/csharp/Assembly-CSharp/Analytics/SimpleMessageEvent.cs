using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200058E")]
public class SimpleMessageEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4002047")]
	[FieldOffset(Offset = "0x10")]
	public bool GoalReached;

	[Token(Token = "0x4002048")]
	[FieldOffset(Offset = "0x11")]
	public bool RewardedMessage;

	[Token(Token = "0x6002098")]
	[Address(RVA = "0x18CCD50", Offset = "0x18CCD50", VA = "0x18CCD50")]
	public SimpleMessageEvent(bool goalReached, bool rewardedMessage)
	{
	}
}
