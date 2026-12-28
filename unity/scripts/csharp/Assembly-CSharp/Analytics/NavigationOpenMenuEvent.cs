using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000585")]
public class NavigationOpenMenuEvent : BaseAnalyticEvent
{
	[Token(Token = "0x2000586")]
	public enum MenuType
	{
		[Token(Token = "0x400200A")]
		MESSAGECENTER,
		[Token(Token = "0x400200B")]
		RATEAPP,
		[Token(Token = "0x400200C")]
		OPTIONS,
		[Token(Token = "0x400200D")]
		COLLECTIONS,
		[Token(Token = "0x400200E")]
		LOYALTY,
		[Token(Token = "0x400200F")]
		PIGGY,
		[Token(Token = "0x4002010")]
		RETURNBONUS,
		[Token(Token = "0x4002011")]
		CHALLENGES,
		[Token(Token = "0x4002012")]
		SHOP,
		[Token(Token = "0x4002013")]
		WORLDNAVIGATION,
		[Token(Token = "0x4002014")]
		GIFTMENU,
		[Token(Token = "0x4002015")]
		PAYTABLE,
		[Token(Token = "0x4002016")]
		CREDITS
	}

	[Token(Token = "0x4002005")]
	[FieldOffset(Offset = "0x10")]
	public NavigationSources NavigationSource;

	[Token(Token = "0x4002006")]
	[FieldOffset(Offset = "0x14")]
	public MenuType Menu;

	[Token(Token = "0x4002007")]
	[FieldOffset(Offset = "0x18")]
	public string NavigationSourceName;

	[Token(Token = "0x4002008")]
	[FieldOffset(Offset = "0x20")]
	public string CurrentScene;

	[Token(Token = "0x6002090")]
	[Address(RVA = "0x18CC72C", Offset = "0x18CC72C", VA = "0x18CC72C")]
	public NavigationOpenMenuEvent(NavigationSources source, MenuType menu, string navigationSourceName = "")
	{
	}
}
