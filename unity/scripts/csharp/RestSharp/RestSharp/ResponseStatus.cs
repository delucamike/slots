using Il2CppDummyDll;

namespace RestSharp;

[Token(Token = "0x200000B")]
public enum ResponseStatus
{
	[Token(Token = "0x4000058")]
	None,
	[Token(Token = "0x4000059")]
	Completed,
	[Token(Token = "0x400005A")]
	Error,
	[Token(Token = "0x400005B")]
	TimedOut,
	[Token(Token = "0x400005C")]
	Aborted
}
