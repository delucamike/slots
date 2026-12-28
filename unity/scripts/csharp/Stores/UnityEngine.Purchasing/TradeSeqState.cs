using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000018")]
internal enum TradeSeqState
{
	[Token(Token = "0x4000020")]
	PAY_FAILED,
	[Token(Token = "0x4000021")]
	PAY_CONFIRM,
	[Token(Token = "0x4000022")]
	ORDER_SUCCEED,
	[Token(Token = "0x4000023")]
	PAY_INIT,
	[Token(Token = "0x4000024")]
	PAY_SELECTED_CHANNEL,
	[Token(Token = "0x4000025")]
	NOTKNOWN
}
