using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006B1")]
public class FetchPlayerStateRequest : BaseRequest<FetchPlayerStateRequest>
{
	[Token(Token = "0x4002533")]
	[FieldOffset(Offset = "0xC0")]
	private State _responseState;

	[Token(Token = "0x4002534")]
	[FieldOffset(Offset = "0xC8")]
	private string _key;

	[Token(Token = "0x4002535")]
	[FieldOffset(Offset = "0xD0")]
	private string _id;

	[Token(Token = "0x4002536")]
	[FieldOffset(Offset = "0xD8")]
	private RequestErrorCode _errorCode;

	[Token(Token = "0x17000391")]
	public State ResponseState
	{
		[Token(Token = "0x6002654")]
		[Address(RVA = "0xA114B0", Offset = "0xA114B0", VA = "0xA114B0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000392")]
	public string Key
	{
		[Token(Token = "0x6002655")]
		[Address(RVA = "0xA114B8", Offset = "0xA114B8", VA = "0xA114B8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000393")]
	public RequestErrorCode ErrorCode
	{
		[Token(Token = "0x6002656")]
		[Address(RVA = "0xA114C0", Offset = "0xA114C0", VA = "0xA114C0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6002653")]
	[Address(RVA = "0xA11418", Offset = "0xA11418", VA = "0xA11418")]
	public FetchPlayerStateRequest()
	{
	}

	[Token(Token = "0x6002657")]
	[Address(RVA = "0xA114C8", Offset = "0xA114C8", VA = "0xA114C8")]
	public void SetupRequest(string key, string id = "me")
	{
	}

	[Token(Token = "0x6002658")]
	[Address(RVA = "0xA115D4", Offset = "0xA115D4", VA = "0xA115D4", Slot = "21")]
	public override void PendingUpdate()
	{
	}

	[Token(Token = "0x6002659")]
	[Address(RVA = "0xA116D8", Offset = "0xA116D8", VA = "0xA116D8", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x600265A")]
	[Address(RVA = "0xA1175C", Offset = "0xA1175C", VA = "0xA1175C", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
