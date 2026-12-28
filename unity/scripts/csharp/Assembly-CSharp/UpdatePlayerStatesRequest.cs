using System.Collections.Generic;
using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006B3")]
public class UpdatePlayerStatesRequest : BaseRequest<UpdatePlayerStatesRequest>
{
	[Token(Token = "0x20006B4")]
	private class UpdatePlayerStatesRequestBody
	{
		[Token(Token = "0x400253F")]
		[FieldOffset(Offset = "0x10")]
		public List<State> States;

		[Token(Token = "0x600266B")]
		[Address(RVA = "0x8EBEEC", Offset = "0x8EBEEC", VA = "0x8EBEEC")]
		public UpdatePlayerStatesRequestBody()
		{
		}

		[Token(Token = "0x600266C")]
		[Address(RVA = "0x8EBC70", Offset = "0x8EBC70", VA = "0x8EBC70")]
		public UpdatePlayerStatesRequestBody(List<State> states)
		{
		}
	}

	[Token(Token = "0x400253B")]
	[FieldOffset(Offset = "0xC0")]
	private string _requestPlayerId;

	[Token(Token = "0x400253C")]
	[FieldOffset(Offset = "0xC8")]
	private List<State> _requestStates;

	[Token(Token = "0x400253D")]
	[FieldOffset(Offset = "0xD0")]
	private List<State> _responseStates;

	[Token(Token = "0x400253E")]
	[FieldOffset(Offset = "0xD8")]
	private RequestErrorCode _errorCode;

	[Token(Token = "0x17000398")]
	public RequestErrorCode ErrorCode
	{
		[Token(Token = "0x6002664")]
		[Address(RVA = "0x8EBA2C", Offset = "0x8EBA2C", VA = "0x8EBA2C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000399")]
	public string RequestPlayerId
	{
		[Token(Token = "0x6002665")]
		[Address(RVA = "0x8EBA34", Offset = "0x8EBA34", VA = "0x8EBA34")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700039A")]
	public List<State> RequestStateList
	{
		[Token(Token = "0x6002666")]
		[Address(RVA = "0x8EBA3C", Offset = "0x8EBA3C", VA = "0x8EBA3C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700039B")]
	public List<State> ResponseStateList
	{
		[Token(Token = "0x6002667")]
		[Address(RVA = "0x8EBA44", Offset = "0x8EBA44", VA = "0x8EBA44")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002663")]
	[Address(RVA = "0x8EB9D4", Offset = "0x8EB9D4", VA = "0x8EB9D4")]
	public UpdatePlayerStatesRequest()
	{
	}

	[Token(Token = "0x6002668")]
	[Address(RVA = "0x8EBA4C", Offset = "0x8EBA4C", VA = "0x8EBA4C")]
	public void SetupRequest(List<State> states)
	{
	}

	[Token(Token = "0x6002669")]
	[Address(RVA = "0x8EBCF4", Offset = "0x8EBCF4", VA = "0x8EBCF4", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x600266A")]
	[Address(RVA = "0x8EBE80", Offset = "0x8EBE80", VA = "0x8EBE80", Slot = "24")]
	protected override RequestResult OnFailed()
	{
		return default;
	}
}
