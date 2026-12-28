using Il2CppDummyDll;

[Token(Token = "0x2000644")]
public enum RequestErrorCode
{
	[Token(Token = "0x4002412")]
	Unknown = -2,
	[Token(Token = "0x4002413")]
	None,
	[Token(Token = "0x4002414")]
	EXTERNAL_ERROR_BEGIN,
	[Token(Token = "0x4002415")]
	FatalError,
	[Token(Token = "0x4002416")]
	ServerError,
	[Token(Token = "0x4002417")]
	ServerTimeOut,
	[Token(Token = "0x4002418")]
	ServiceUnavailable,
	[Token(Token = "0x4002419")]
	ConnectionFailed,
	[Token(Token = "0x400241A")]
	ParseJSONFailed,
	[Token(Token = "0x400241B")]
	NotFound,
	[Token(Token = "0x400241C")]
	MethodNotAllowed,
	[Token(Token = "0x400241D")]
	EncodingMismatached,
	[Token(Token = "0x400241E")]
	InvalidCookie,
	[Token(Token = "0x400241F")]
	InvalidRespondData,
	[Token(Token = "0x4002420")]
	ConnectivityNotReachable,
	[Token(Token = "0x4002421")]
	ConditionalRequestFailed,
	[Token(Token = "0x4002422")]
	Conflict,
	[Token(Token = "0x4002423")]
	InvalidUserId,
	[Token(Token = "0x4002424")]
	AuthenticateLoginFailed,
	[Token(Token = "0x4002425")]
	LoginRequired,
	[Token(Token = "0x4002426")]
	AuthenticateLoginCancelled,
	[Token(Token = "0x4002427")]
	ActivePlayerChanged,
	[Token(Token = "0x4002428")]
	InvalidReceipt,
	[Token(Token = "0x4002429")]
	BadHeaders,
	[Token(Token = "0x400242A")]
	EXTERNAL_ERROR_END,
	[Token(Token = "0x400242B")]
	INTERAL_ERROR_BEGIN,
	[Token(Token = "0x400242C")]
	LoginExpired,
	[Token(Token = "0x400242D")]
	AccountAlreadyLoggedIn,
	[Token(Token = "0x400242E")]
	INTERAL_ERROR_END,
	[Token(Token = "0x400242F")]
	KillSwitch
}
