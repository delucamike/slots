using Analytics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000516")]
public class MenuOpenAnalyticsUtility : MonoBehaviour
{
	[Token(Token = "0x4001E4E")]
	[FieldOffset(Offset = "0x18")]
	public NavigationOpenMenuEvent.MenuType Menu;

	[Token(Token = "0x4001E4F")]
	[FieldOffset(Offset = "0x1C")]
	public NavigationSources Source;

	[Token(Token = "0x6001F5E")]
	[Address(RVA = "0x189E414", Offset = "0x189E414", VA = "0x189E414")]
	public MenuOpenAnalyticsUtility()
	{
	}

	[Token(Token = "0x6001F5F")]
	[Address(RVA = "0x189E41C", Offset = "0x189E41C", VA = "0x189E41C")]
	public void LogMenuOpen()
	{
	}
}
