using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x2000698")]
public class RedeemCouponRequest : BaseRequest<RedeemCouponRequest>
{
	[Token(Token = "0x400250A")]
	[FieldOffset(Offset = "0xC0")]
	private InventoryEntry _redeemedItem;

	[Token(Token = "0x1700036A")]
	public InventoryEntry RedeemedItem
	{
		[Token(Token = "0x60025B8")]
		[Address(RVA = "0x9A5AB8", Offset = "0x9A5AB8", VA = "0x9A5AB8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025B7")]
	[Address(RVA = "0x9A5A68", Offset = "0x9A5A68", VA = "0x9A5A68")]
	public RedeemCouponRequest()
	{
	}

	[Token(Token = "0x60025B9")]
	[Address(RVA = "0x9A5AC0", Offset = "0x9A5AC0", VA = "0x9A5AC0")]
	public void SetupRequest(string couponId)
	{
	}

	[Token(Token = "0x60025BA")]
	[Address(RVA = "0x9A5BC0", Offset = "0x9A5BC0", VA = "0x9A5BC0", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
