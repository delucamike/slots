using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006A3")]
public class CreateNewPlayerRequest : BaseRequest<CreateNewPlayerRequest>
{
	[Token(Token = "0x4002514")]
	[FieldOffset(Offset = "0xC0")]
	private Player _requestPlayer;

	[Token(Token = "0x4002515")]
	[FieldOffset(Offset = "0xC8")]
	private Player _responsePlayer;

	[Token(Token = "0x17000374")]
	public Player RequestPlayer
	{
		[Token(Token = "0x60025E4")]
		[Address(RVA = "0x94E824", Offset = "0x94E824", VA = "0x94E824")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000375")]
	public Player ResponsePlayer
	{
		[Token(Token = "0x60025E5")]
		[Address(RVA = "0x94E82C", Offset = "0x94E82C", VA = "0x94E82C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025E3")]
	[Address(RVA = "0x94E7D4", Offset = "0x94E7D4", VA = "0x94E7D4")]
	public CreateNewPlayerRequest()
	{
	}

	[Token(Token = "0x60025E6")]
	[Address(RVA = "0x94E834", Offset = "0x94E834", VA = "0x94E834")]
	public void SetupRequest(Player player)
	{
	}

	[Token(Token = "0x60025E7")]
	[Address(RVA = "0x94EA70", Offset = "0x94EA70", VA = "0x94EA70", Slot = "21")]
	public override void PendingUpdate()
	{
	}

	[Token(Token = "0x60025E8")]
	[Address(RVA = "0x94EB74", Offset = "0x94EB74", VA = "0x94EB74", Slot = "26")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x60025E9")]
	[Address(RVA = "0x94EBFC", Offset = "0x94EBFC", VA = "0x94EBFC", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
