using Il2CppDummyDll;

[Token(Token = "0x2000659")]
public enum RequestState
{
	[Token(Token = "0x4002479")]
	Pending = -1,
	[Token(Token = "0x400247A")]
	Started,
	[Token(Token = "0x400247B")]
	Preprocessing,
	[Token(Token = "0x400247C")]
	SettingParameters,
	[Token(Token = "0x400247D")]
	WaitingWWWResponse,
	[Token(Token = "0x400247E")]
	HandlingResult,
	[Token(Token = "0x400247F")]
	ExecutingCallbacks,
	[Token(Token = "0x4002480")]
	Completed
}
