using Il2CppDummyDll;

[Token(Token = "0x200098F")]
public enum AkGlobalCallbackLocation
{
	[Token(Token = "0x4003073")]
	AkGlobalCallbackLocation_Register = 1,
	[Token(Token = "0x4003074")]
	AkGlobalCallbackLocation_Begin = 2,
	[Token(Token = "0x4003075")]
	AkGlobalCallbackLocation_PreProcessMessageQueueForRender = 4,
	[Token(Token = "0x4003076")]
	AkGlobalCallbackLocation_PostMessagesProcessed = 8,
	[Token(Token = "0x4003077")]
	AkGlobalCallbackLocation_BeginRender = 16,
	[Token(Token = "0x4003078")]
	AkGlobalCallbackLocation_EndRender = 32,
	[Token(Token = "0x4003079")]
	AkGlobalCallbackLocation_End = 64,
	[Token(Token = "0x400307A")]
	AkGlobalCallbackLocation_Term = 128,
	[Token(Token = "0x400307B")]
	AkGlobalCallbackLocation_Monitor = 256,
	[Token(Token = "0x400307C")]
	AkGlobalCallbackLocation_Num = 9
}
