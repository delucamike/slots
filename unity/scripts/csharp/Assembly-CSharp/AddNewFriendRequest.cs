using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x2000687")]
public class AddNewFriendRequest : BaseRequest<AddNewFriendRequest>
{
	[Token(Token = "0x40024FD")]
	[FieldOffset(Offset = "0xC0")]
	private string _requestPlayerId;

	[Token(Token = "0x40024FE")]
	[FieldOffset(Offset = "0xC8")]
	private string _requestFriendId;

	[Token(Token = "0x40024FF")]
	[FieldOffset(Offset = "0xD0")]
	private FriendsList _friendList;

	[Token(Token = "0x1700035D")]
	public string RequestPlayerId
	{
		[Token(Token = "0x600257C")]
		[Address(RVA = "0x1977430", Offset = "0x1977430", VA = "0x1977430")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700035E")]
	public string RequestFriendId
	{
		[Token(Token = "0x600257D")]
		[Address(RVA = "0x1977438", Offset = "0x1977438", VA = "0x1977438")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700035F")]
	public FriendsList FriendList
	{
		[Token(Token = "0x600257E")]
		[Address(RVA = "0x1977440", Offset = "0x1977440", VA = "0x1977440")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600257B")]
	[Address(RVA = "0x19773E0", Offset = "0x19773E0", VA = "0x19773E0")]
	public AddNewFriendRequest()
	{
	}

	[Token(Token = "0x600257F")]
	[Address(RVA = "0x1977448", Offset = "0x1977448", VA = "0x1977448")]
	public void SetupRequest(string[] friendsToAdd)
	{
	}

	[Token(Token = "0x6002580")]
	[Address(RVA = "0x1977630", Offset = "0x1977630", VA = "0x1977630", Slot = "27")]
	public override bool CanSendRequest()
	{
		return default;
	}

	[Token(Token = "0x6002581")]
	[Address(RVA = "0x19776AC", Offset = "0x19776AC", VA = "0x19776AC", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
