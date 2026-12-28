using Il2CppDummyDll;

[Token(Token = "0x2000613")]
public interface IUnityService
{
	[Token(Token = "0x17000306")]
	bool IsPaused
	{
		[Token(Token = "0x6002307")]
		get;
	}

	[Token(Token = "0x6002308")]
	void Start();

	[Token(Token = "0x6002309")]
	void Update();

	[Token(Token = "0x600230A")]
	void OnApplicationPauseOrQuit();

	[Token(Token = "0x600230B")]
	void OnApplicationUnpause();

	[Token(Token = "0x600230C")]
	void Teardown();
}
