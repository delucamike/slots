using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x2000694")]
public class ConsumeInventoryItemRequest : BaseRequest<ConsumeInventoryItemRequest>
{
	[Token(Token = "0x4002507")]
	[FieldOffset(Offset = "0xC0")]
	private ConsumeResponse _consumeResponse;

	[Token(Token = "0x17000367")]
	public ConsumeResponse Response
	{
		[Token(Token = "0x60025AA")]
		[Address(RVA = "0x94DEC8", Offset = "0x94DEC8", VA = "0x94DEC8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025A9")]
	[Address(RVA = "0x94DE78", Offset = "0x94DE78", VA = "0x94DE78")]
	public ConsumeInventoryItemRequest()
	{
	}

	[Token(Token = "0x60025AB")]
	[Address(RVA = "0x94DED0", Offset = "0x94DED0", VA = "0x94DED0")]
	public void SetupRequest(string itemId)
	{
	}

	[Token(Token = "0x60025AC")]
	[Address(RVA = "0x94E000", Offset = "0x94E000", VA = "0x94E000", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
