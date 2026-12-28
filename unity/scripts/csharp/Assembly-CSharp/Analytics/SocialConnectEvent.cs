using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200056B")]
public class SocialConnectEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F8E")]
	[FieldOffset(Offset = "0x10")]
	public string Platform;

	[Token(Token = "0x4001F8F")]
	[FieldOffset(Offset = "0x18")]
	public string SocialPlatform;

	[Token(Token = "0x4001F90")]
	[FieldOffset(Offset = "0x20")]
	public string SocialId;

	[Token(Token = "0x4001F91")]
	[FieldOffset(Offset = "0x28")]
	public int? FriendCount;

	[Token(Token = "0x6002069")]
	[Address(RVA = "0x18CEEE8", Offset = "0x18CEEE8", VA = "0x18CEEE8")]
	public SocialConnectEvent()
	{
	}
}
