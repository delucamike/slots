using Il2CppDummyDll;

namespace UnityEngine.Store;

[Token(Token = "0x2000007")]
public class LoginForwardCallback : AndroidJavaProxy
{
	[Token(Token = "0x400001C")]
	[FieldOffset(Offset = "0x20")]
	private ILoginListener loginListener;

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x17E6544", Offset = "0x17E6544", VA = "0x17E6544")]
	public LoginForwardCallback(ILoginListener loginListener)
	{
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x17E65CC", Offset = "0x17E65CC", VA = "0x17E65CC")]
	public void onInitFinished(int resultCode)
	{
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x17E6840", Offset = "0x17E6840", VA = "0x17E6840")]
	public void onLoginFinished(int resultCode, AndroidJavaObject jo)
	{
	}
}
