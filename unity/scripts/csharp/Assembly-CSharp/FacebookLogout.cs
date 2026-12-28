using Il2CppDummyDll;

[Token(Token = "0x2000734")]
public class FacebookLogout : BaseLogout
{
	[Token(Token = "0x4002614")]
	[FieldOffset(Offset = "0x10")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x847600", Offset = "0x847600")]
	[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x847600", Offset = "0x847600")]
	private PlayerLogout.OnLogoutCompletedHandler m__onCompleted;

	[Token(Token = "0x140000F1")]
	private event PlayerLogout.OnLogoutCompletedHandler _onCompleted
	{
		[Token(Token = "0x600285E")]
		[Address(RVA = "0xA040F8", Offset = "0xA040F8", VA = "0xA040F8")]
		add
		{
		}
		[Token(Token = "0x600285F")]
		[Address(RVA = "0xA041E0", Offset = "0xA041E0", VA = "0xA041E0")]
		remove
		{
		}
	}

	[Token(Token = "0x600285D")]
	[Address(RVA = "0xA03B38", Offset = "0xA03B38", VA = "0xA03B38")]
	public FacebookLogout()
	{
	}

	[Token(Token = "0x6002860")]
	[Address(RVA = "0xA042C8", Offset = "0xA042C8", VA = "0xA042C8", Slot = "4")]
	public override void Logout(PlayerLogout.OnLogoutCompletedHandler onLogoutCompleted)
	{
	}

	[Token(Token = "0x6002861")]
	[Address(RVA = "0xA043CC", Offset = "0xA043CC", VA = "0xA043CC")]
	private void UnlinkFacebookAccountToServer()
	{
	}

	[Token(Token = "0x6002862")]
	[Address(RVA = "0xA044D4", Offset = "0xA044D4", VA = "0xA044D4")]
	private void OnUnlinkFacebookAccountToServer(RequestResult result, UserUnlinkAccountRequest request)
	{
	}

	[Token(Token = "0x6002863")]
	[Address(RVA = "0xA04398", Offset = "0xA04398", VA = "0xA04398")]
	private void LogoutCompleted(bool Succeeded, RequestErrorCode errorCode)
	{
	}
}
