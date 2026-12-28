using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006A7")]
public class UpdatePlayerInfoRequest : BaseRequest<UpdatePlayerInfoRequest>
{
	[Token(Token = "0x400251A")]
	[FieldOffset(Offset = "0xC0")]
	private Player _requestPlayer;

	[Token(Token = "0x400251B")]
	[FieldOffset(Offset = "0xC8")]
	private Player _responsePlayer;

	[Token(Token = "0x17000379")]
	public Player RequestPlayer
	{
		[Token(Token = "0x60025FD")]
		[Address(RVA = "0x8EB2EC", Offset = "0x8EB2EC", VA = "0x8EB2EC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700037A")]
	public Player ResponsePlayer
	{
		[Token(Token = "0x60025FE")]
		[Address(RVA = "0x8EB2F4", Offset = "0x8EB2F4", VA = "0x8EB2F4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025FC")]
	[Address(RVA = "0x8EB29C", Offset = "0x8EB29C", VA = "0x8EB29C")]
	public UpdatePlayerInfoRequest()
	{
	}

	[Token(Token = "0x60025FF")]
	[Address(RVA = "0x8EB2FC", Offset = "0x8EB2FC", VA = "0x8EB2FC")]
	public void SetupRequest(Player player)
	{
	}

	[Token(Token = "0x6002600")]
	[Address(RVA = "0x8EB3F8", Offset = "0x8EB3F8", VA = "0x8EB3F8", Slot = "21")]
	public override void PendingUpdate()
	{
	}

	[Token(Token = "0x6002601")]
	[Address(RVA = "0x8EB504", Offset = "0x8EB504", VA = "0x8EB504", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
