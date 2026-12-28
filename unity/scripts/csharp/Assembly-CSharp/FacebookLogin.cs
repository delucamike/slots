using System.Runtime.InteropServices;
using Facebook.Unity;
using Il2CppDummyDll;
using MirrorsAccount;

[Token(Token = "0x2000732")]
public class FacebookLogin : BaseLogin
{
	[Token(Token = "0x2000733")]
	public enum LoginStatusEnum
	{
		[Token(Token = "0x400260D")]
		NotLogedIn,
		[Token(Token = "0x400260E")]
		LoginInAutomatic,
		[Token(Token = "0x400260F")]
		LoginInInProgress,
		[Token(Token = "0x4002610")]
		LoginFailed,
		[Token(Token = "0x4002611")]
		LoginCancelled,
		[Token(Token = "0x4002612")]
		LoginSuccess,
		[Token(Token = "0x4002613")]
		LoginOutInProgress
	}

	[Token(Token = "0x4002609")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x847568", Offset = "0x847568")]
	[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x847568", Offset = "0x847568")]
	private PlayerLogin.OnLoginCompletedHandler m__onCompleted;

	[Token(Token = "0x400260B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static LoginStatusEnum _loginStatus;

	[Token(Token = "0x170003CD")]
	[field: Token(Token = "0x400260A")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8475A4", Offset = "0x8475A4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8475A4", Offset = "0x8475A4")]
	public bool ForceLink
	{
		[Token(Token = "0x600284F")]
		[Address(RVA = "0xA03864", Offset = "0xA03864", VA = "0xA03864")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8475E0", Offset = "0x8475E0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002850")]
		[Address(RVA = "0xA0386C", Offset = "0xA0386C", VA = "0xA0386C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8475F0", Offset = "0x8475F0")]
		set
		{
		}
	}

	[Token(Token = "0x170003CE")]
	public static LoginStatusEnum LoginStatus
	{
		[Token(Token = "0x6002851")]
		[Address(RVA = "0xA03878", Offset = "0xA03878", VA = "0xA03878")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x140000F0")]
	private event PlayerLogin.OnLoginCompletedHandler _onCompleted
	{
		[Token(Token = "0x600284D")]
		[Address(RVA = "0xA03694", Offset = "0xA03694", VA = "0xA03694")]
		add
		{
		}
		[Token(Token = "0x600284E")]
		[Address(RVA = "0xA0377C", Offset = "0xA0377C", VA = "0xA0377C")]
		remove
		{
		}
	}

	[Token(Token = "0x600284B")]
	[Address(RVA = "0xA03630", Offset = "0xA03630", VA = "0xA03630")]
	public FacebookLogin([Optional] ClientData clientData)
	{
	}

	[Token(Token = "0x600284C")]
	[Address(RVA = "0xA03664", Offset = "0xA03664", VA = "0xA03664")]
	public FacebookLogin()
	{
	}

	[Token(Token = "0x6002852")]
	[Address(RVA = "0xA038E0", Offset = "0xA038E0", VA = "0xA038E0", Slot = "4")]
	public override void Login(PlayerLogin.OnLoginCompletedHandler onLoginCompleted, bool relogin = false)
	{
	}

	[Token(Token = "0x6002853")]
	[Address(RVA = "0xA03ADC", Offset = "0xA03ADC", VA = "0xA03ADC", Slot = "5")]
	public override BaseLogout CreateLogout()
	{
		return null;
	}

	[Token(Token = "0x6002854")]
	[Address(RVA = "0xA03B40", Offset = "0xA03B40", VA = "0xA03B40", Slot = "7")]
	public override void SaveToCache()
	{
	}

	[Token(Token = "0x6002855")]
	[Address(RVA = "0xA038E8", Offset = "0xA038E8", VA = "0xA038E8")]
	private void LoginToFacebook()
	{
	}

	[Token(Token = "0x6002856")]
	[Address(RVA = "0xA03C58", Offset = "0xA03C58", VA = "0xA03C58")]
	private void OnHideUnity(bool isGameShown)
	{
	}

	[Token(Token = "0x6002857")]
	[Address(RVA = "0xA03C7C", Offset = "0xA03C7C", VA = "0xA03C7C")]
	private void LoginCallback(ILoginResult result)
	{
	}

	[Token(Token = "0x6002858")]
	[Address(RVA = "0xA03C10", Offset = "0xA03C10", VA = "0xA03C10")]
	private void OnFacebookLoginCompleted(bool success, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x6002859")]
	[Address(RVA = "0xA03E1C", Offset = "0xA03E1C", VA = "0xA03E1C")]
	private void LoginWithFacebookToMirror()
	{
	}

	[Token(Token = "0x600285A")]
	[Address(RVA = "0xA04018", Offset = "0xA04018", VA = "0xA04018")]
	private void OnFacebookOAuthCompleted(RequestResult result, OAuthRequest request)
	{
	}

	[Token(Token = "0x600285B")]
	[Address(RVA = "0xA03FE4", Offset = "0xA03FE4", VA = "0xA03FE4")]
	private void OnCompleted(bool success, RequestErrorCode errorCode)
	{
	}
}
