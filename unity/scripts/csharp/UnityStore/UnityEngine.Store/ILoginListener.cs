using Il2CppDummyDll;

namespace UnityEngine.Store;

[Token(Token = "0x2000006")]
public interface ILoginListener
{
	[Token(Token = "0x6000015")]
	void OnInitialized();

	[Token(Token = "0x6000016")]
	void OnInitializeFailed(string message);

	[Token(Token = "0x6000017")]
	void OnLogin(UserInfo userInfo);

	[Token(Token = "0x6000018")]
	void OnLoginFailed(string message);
}
