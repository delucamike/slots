using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006A5")]
public class FetchPlayerInfoRequest : BaseRequest<FetchPlayerInfoRequest>
{
	[Token(Token = "0x4002517")]
	[FieldOffset(Offset = "0xC0")]
	private bool _updateCache;

	[Token(Token = "0x4002518")]
	[FieldOffset(Offset = "0xC8")]
	private Player _responsePlayer;

	[Token(Token = "0x17000377")]
	public Player ResponsePlayer
	{
		[Token(Token = "0x60025F1")]
		[Address(RVA = "0xA10BB8", Offset = "0xA10BB8", VA = "0xA10BB8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025F0")]
	[Address(RVA = "0xA10B68", Offset = "0xA10B68", VA = "0xA10B68")]
	public FetchPlayerInfoRequest()
	{
	}

	[Token(Token = "0x60025F2")]
	[Address(RVA = "0xA10BC0", Offset = "0xA10BC0", VA = "0xA10BC0")]
	public void SetupRequest(string playerId)
	{
	}

	[Token(Token = "0x60025F3")]
	[Address(RVA = "0xA10CC4", Offset = "0xA10CC4", VA = "0xA10CC4")]
	public void SetupRequest()
	{
	}

	[Token(Token = "0x60025F4")]
	[Address(RVA = "0xA10DA0", Offset = "0xA10DA0", VA = "0xA10DA0")]
	private string GetRequestUrl()
	{
		return null;
	}

	[Token(Token = "0x60025F5")]
	[Address(RVA = "0xA10F58", Offset = "0xA10F58", VA = "0xA10F58", Slot = "21")]
	public override void PendingUpdate()
	{
	}

	[Token(Token = "0x60025F6")]
	[Address(RVA = "0xA11060", Offset = "0xA11060", VA = "0xA11060", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
