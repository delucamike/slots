using System.Collections.Generic;
using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x20006A8")]
public class PremiumPurchaseRequest : BaseRequest<PremiumPurchaseRequest>
{
	[Token(Token = "0x400251C")]
	[FieldOffset(Offset = "0xC0")]
	private PurchaseResponse _purchaseResponse;

	[Token(Token = "0x1700037B")]
	public PurchaseResponse Response
	{
		[Token(Token = "0x6002603")]
		[Address(RVA = "0x98EC2C", Offset = "0x98EC2C", VA = "0x98EC2C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002602")]
	[Address(RVA = "0x98EBDC", Offset = "0x98EBDC", VA = "0x98EBDC")]
	public PremiumPurchaseRequest()
	{
	}

	[Token(Token = "0x6002604")]
	[Address(RVA = "0x98EC34", Offset = "0x98EC34", VA = "0x98EC34")]
	public void SetupIOSRequest(string itemId, uint oldQuantity, uint wantedQuantity, string receipt, string analyticsUserId, float localPrice, string localCurrency)
	{
	}

	[Token(Token = "0x6002605")]
	[Address(RVA = "0x98F048", Offset = "0x98F048", VA = "0x98F048")]
	public void SetupAndroidRequest(string itemId, uint oldQuantity, uint wantedQuantity, string data, string signature, string analyticsUserId, float localPrice, string localCurrency)
	{
	}

	[Token(Token = "0x6002606")]
	[Address(RVA = "0x98ED38", Offset = "0x98ED38", VA = "0x98ED38")]
	private void SetupRequest(string itemId, uint oldQuantity, uint wantedQuantity, Dictionary<string, object> options, string storeProvider, string analyticsUserId, float localPrice, string localCurrency)
	{
	}

	[Token(Token = "0x6002607")]
	[Address(RVA = "0x98F19C", Offset = "0x98F19C", VA = "0x98F19C", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
