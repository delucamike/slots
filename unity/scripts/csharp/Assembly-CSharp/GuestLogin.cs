using System.Runtime.InteropServices;
using Il2CppDummyDll;
using MirrorsAccount;

[Token(Token = "0x200062E")]
public class GuestLogin : BaseLogin
{
	[Token(Token = "0x40023C4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x845864", Offset = "0x845864")]
	[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845864", Offset = "0x845864")]
	private PlayerLogin.OnLoginCompletedHandler m__onCompleted;

	[Token(Token = "0x1700030C")]
	public static string GuestCookie
	{
		[Token(Token = "0x600236D")]
		[Address(RVA = "0x9AE1D4", Offset = "0x9AE1D4", VA = "0x9AE1D4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700030D")]
	public static string GuestUserId
	{
		[Token(Token = "0x600236E")]
		[Address(RVA = "0x9AE254", Offset = "0x9AE254", VA = "0x9AE254")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x140000E0")]
	private event PlayerLogin.OnLoginCompletedHandler _onCompleted
	{
		[Token(Token = "0x600236B")]
		[Address(RVA = "0x9AE004", Offset = "0x9AE004", VA = "0x9AE004")]
		add
		{
		}
		[Token(Token = "0x600236C")]
		[Address(RVA = "0x9AE0EC", Offset = "0x9AE0EC", VA = "0x9AE0EC")]
		remove
		{
		}
	}

	[Token(Token = "0x6002369")]
	[Address(RVA = "0x9ADFAC", Offset = "0x9ADFAC", VA = "0x9ADFAC")]
	public GuestLogin()
	{
	}

	[Token(Token = "0x600236A")]
	[Address(RVA = "0x9ADFB4", Offset = "0x9ADFB4", VA = "0x9ADFB4")]
	public GuestLogin([Optional][DefaultParameterValue(0)] LoginFeedbackMode feedbackMode, [Optional] ClientData clientData)
	{
	}

	[Token(Token = "0x600236F")]
	[Address(RVA = "0x9AE2D4", Offset = "0x9AE2D4", VA = "0x9AE2D4", Slot = "4")]
	public override void Login(PlayerLogin.OnLoginCompletedHandler onLoginCompleted, bool relogin)
	{
	}

	[Token(Token = "0x6002370")]
	[Address(RVA = "0x9AE730", Offset = "0x9AE730", VA = "0x9AE730", Slot = "5")]
	public override BaseLogout CreateLogout()
	{
		return null;
	}

	[Token(Token = "0x6002371")]
	[Address(RVA = "0x9AE794", Offset = "0x9AE794", VA = "0x9AE794")]
	private void OnGuestLoginCompleted(RequestResult result, GuestLoginRequest request)
	{
	}

	[Token(Token = "0x6002372")]
	[Address(RVA = "0x9AE800", Offset = "0x9AE800", VA = "0x9AE800")]
	private void OnSetClientDataCompleted(RequestResult result, SetClientDataRequest request)
	{
	}

	[Token(Token = "0x6002373")]
	[Address(RVA = "0x9AE5DC", Offset = "0x9AE5DC", VA = "0x9AE5DC")]
	private void ExecuteOnCompleted(bool Succeeded, RequestErrorCode errorCode)
	{
	}
}
