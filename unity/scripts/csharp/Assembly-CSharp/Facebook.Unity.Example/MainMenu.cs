using Il2CppDummyDll;

namespace Facebook.Unity.Example;

[Token(Token = "0x200083C")]
internal sealed class MainMenu : MenuBase
{
	[Token(Token = "0x60030B4")]
	[Address(RVA = "0xA008B4", Offset = "0xA008B4", VA = "0xA008B4")]
	public MainMenu()
	{
	}

	[Token(Token = "0x60030B5")]
	[Address(RVA = "0xA008B8", Offset = "0xA008B8", VA = "0xA008B8", Slot = "7")]
	protected override bool ShowBackButton()
	{
		return default;
	}

	[Token(Token = "0x60030B6")]
	[Address(RVA = "0xA008C0", Offset = "0xA008C0", VA = "0xA008C0", Slot = "5")]
	protected override void GetGui()
	{
	}

	[Token(Token = "0x60030B7")]
	[Address(RVA = "0xA01124", Offset = "0xA01124", VA = "0xA01124")]
	private void CallFBLogin()
	{
	}

	[Token(Token = "0x60030B8")]
	[Address(RVA = "0xA0129C", Offset = "0xA0129C", VA = "0xA0129C")]
	private void CallFBLoginForPublish()
	{
	}

	[Token(Token = "0x60030B9")]
	[Address(RVA = "0xA01398", Offset = "0xA01398", VA = "0xA01398")]
	private void CallFBLogout()
	{
	}

	[Token(Token = "0x60030BA")]
	[Address(RVA = "0xA013FC", Offset = "0xA013FC", VA = "0xA013FC")]
	private void OnInitComplete()
	{
	}

	[Token(Token = "0x60030BB")]
	[Address(RVA = "0xA015B0", Offset = "0xA015B0", VA = "0xA015B0")]
	private void OnHideUnity(bool isGameShown)
	{
	}
}
