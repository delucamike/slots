using System.Collections.Generic;
using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006A4")]
public class FetchAllPlayersRequest : BaseRequest<FetchAllPlayersRequest>
{
	[Token(Token = "0x4002516")]
	[FieldOffset(Offset = "0xC0")]
	private List<Player> _responsePlayerList;

	[Token(Token = "0x17000376")]
	public List<Player> ResponsePlayerList
	{
		[Token(Token = "0x60025EB")]
		[Address(RVA = "0xA0F5A0", Offset = "0xA0F5A0", VA = "0xA0F5A0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025EA")]
	[Address(RVA = "0xA0F550", Offset = "0xA0F550", VA = "0xA0F550")]
	public FetchAllPlayersRequest()
	{
	}

	[Token(Token = "0x60025EC")]
	[Address(RVA = "0xA0F5A8", Offset = "0xA0F5A8", VA = "0xA0F5A8")]
	public void SetupRequest()
	{
	}

	[Token(Token = "0x60025ED")]
	[Address(RVA = "0xA0F66C", Offset = "0xA0F66C", VA = "0xA0F66C")]
	private string GetRequestUrl()
	{
		return null;
	}

	[Token(Token = "0x60025EE")]
	[Address(RVA = "0xA0F7A4", Offset = "0xA0F7A4", VA = "0xA0F7A4", Slot = "21")]
	public override void PendingUpdate()
	{
	}

	[Token(Token = "0x60025EF")]
	[Address(RVA = "0xA0F8AC", Offset = "0xA0F8AC", VA = "0xA0F8AC", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
