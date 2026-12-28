using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006A9")]
public class PurchaseItemRequest : BaseRequest<PurchaseItemRequest>
{
	[Token(Token = "0x400251D")]
	[FieldOffset(Offset = "0xC0")]
	private PurchaseResponse _purchaseResponse;

	[Token(Token = "0x1700037C")]
	public PurchaseResponse Response
	{
		[Token(Token = "0x6002609")]
		[Address(RVA = "0x9946DC", Offset = "0x9946DC", VA = "0x9946DC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002608")]
	[Address(RVA = "0x99468C", Offset = "0x99468C", VA = "0x99468C")]
	public PurchaseItemRequest()
	{
	}

	[Token(Token = "0x600260A")]
	[Address(RVA = "0x9946E4", Offset = "0x9946E4", VA = "0x9946E4")]
	public void SetupRequest(string itemId, uint oldQuantity, uint wantedQuantity, string currencyType)
	{
	}

	[Token(Token = "0x600260B")]
	[Address(RVA = "0x99490C", Offset = "0x99490C", VA = "0x99490C", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
