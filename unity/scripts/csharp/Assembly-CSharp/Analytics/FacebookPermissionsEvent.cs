using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200056F")]
public class FacebookPermissionsEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F99")]
	[FieldOffset(Offset = "0x10")]
	public bool FbEmailPermissionGranted;

	[Token(Token = "0x4001F9A")]
	[FieldOffset(Offset = "0x11")]
	public bool FbFriendsListPermissionGranted;

	[Token(Token = "0x600206E")]
	[Address(RVA = "0x18CB85C", Offset = "0x18CB85C", VA = "0x18CB85C")]
	public FacebookPermissionsEvent(bool emailPermission, bool friendsListPermission)
	{
	}
}
