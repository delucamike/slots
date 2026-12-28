using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006B2")]
public class UpdatePlayerStateRequest : BaseRequest<UpdatePlayerStateRequest>
{
	[Token(Token = "0x4002537")]
	[FieldOffset(Offset = "0xC0")]
	private string _requestPlayerId;

	[Token(Token = "0x4002538")]
	[FieldOffset(Offset = "0xC8")]
	private State _requestState;

	[Token(Token = "0x4002539")]
	[FieldOffset(Offset = "0xD0")]
	private State _responseState;

	[Token(Token = "0x400253A")]
	[FieldOffset(Offset = "0xD8")]
	private RequestErrorCode _errorCode;

	[Token(Token = "0x17000394")]
	public RequestErrorCode ErrorCode
	{
		[Token(Token = "0x600265C")]
		[Address(RVA = "0x8EB604", Offset = "0x8EB604", VA = "0x8EB604")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000395")]
	public string RequestPlayerId
	{
		[Token(Token = "0x600265D")]
		[Address(RVA = "0x8EB60C", Offset = "0x8EB60C", VA = "0x8EB60C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000396")]
	public State RequestState
	{
		[Token(Token = "0x600265E")]
		[Address(RVA = "0x8EB614", Offset = "0x8EB614", VA = "0x8EB614")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000397")]
	public State ResponseState
	{
		[Token(Token = "0x600265F")]
		[Address(RVA = "0x8EB61C", Offset = "0x8EB61C", VA = "0x8EB61C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600265B")]
	[Address(RVA = "0x8EB5AC", Offset = "0x8EB5AC", VA = "0x8EB5AC")]
	public UpdatePlayerStateRequest()
	{
	}

	[Token(Token = "0x6002660")]
	[Address(RVA = "0x8EB624", Offset = "0x8EB624", VA = "0x8EB624")]
	public void SetupRequest(State state)
	{
	}

	[Token(Token = "0x6002661")]
	[Address(RVA = "0x8EB82C", Offset = "0x8EB82C", VA = "0x8EB82C", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x6002662")]
	[Address(RVA = "0x8EB968", Offset = "0x8EB968", VA = "0x8EB968", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
