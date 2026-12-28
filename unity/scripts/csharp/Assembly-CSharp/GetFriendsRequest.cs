using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x2000688")]
public class GetFriendsRequest : BaseRequest<GetFriendsRequest>
{
	[Token(Token = "0x4002500")]
	[FieldOffset(Offset = "0xC0")]
	private FriendsList _requestFriendsList;

	[Token(Token = "0x17000360")]
	public FriendsList RequestFriendsList
	{
		[Token(Token = "0x6002583")]
		[Address(RVA = "0x9A7C2C", Offset = "0x9A7C2C", VA = "0x9A7C2C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002582")]
	[Address(RVA = "0x9A7BDC", Offset = "0x9A7BDC", VA = "0x9A7BDC")]
	public GetFriendsRequest()
	{
	}

	[Token(Token = "0x6002584")]
	[Address(RVA = "0x9A7C34", Offset = "0x9A7C34", VA = "0x9A7C34")]
	public void SetupRequest(bool includePublicStates = true, string providers = "facebook")
	{
	}

	[Token(Token = "0x6002585")]
	[Address(RVA = "0x9A7DC4", Offset = "0x9A7DC4", VA = "0x9A7DC4", Slot = "26")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x6002586")]
	[Address(RVA = "0x9A7DCC", Offset = "0x9A7DCC", VA = "0x9A7DCC", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
