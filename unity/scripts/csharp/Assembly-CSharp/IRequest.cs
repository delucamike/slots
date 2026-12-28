using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200064F")]
public interface IRequest
{
	[Token(Token = "0x1700033C")]
	RequestResult Result
	{
		[Token(Token = "0x600247B")]
		get;
	}

	[Token(Token = "0x1700033D")]
	bool BlockRequest
	{
		[Token(Token = "0x600247C")]
		get;
		[Token(Token = "0x600247D")]
		set;
	}

	[Token(Token = "0x1700033E")]
	Flags Condition
	{
		[Token(Token = "0x600247E")]
		get;
	}

	[Token(Token = "0x1700033F")]
	List<IRequest> PostConditionalRequests
	{
		[Token(Token = "0x600247F")]
		get;
	}

	[Token(Token = "0x140000ED")]
	event OnDismissedHandler OnDismissed;

	[Token(Token = "0x140000EE")]
	event OnErrorCodeHandler OnErrorCode;

	[Token(Token = "0x6002480")]
	void PendingUpdate();

	[Token(Token = "0x6002481")]
	bool IsReady();

	[Token(Token = "0x6002482")]
	bool CanSendRequest();

	[Token(Token = "0x6002483")]
	bool RetryDelayIsOver();

	[Token(Token = "0x6002484")]
	void Update();

	[Token(Token = "0x6002485")]
	IEnumerator SendRequest(float timeoutDelay);

	[Token(Token = "0x6002486")]
	void ExecuteCallbacks(RequestResult result, RequestErrorCode errorCode);

	[Token(Token = "0x6002487")]
	RequestErrorCode GetErrorCode();
}
