using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x2000696")]
public class GetInventoryRequest : BaseRequest<GetInventoryRequest>
{
	[Token(Token = "0x4002509")]
	[FieldOffset(Offset = "0xC0")]
	private InventoryList _requestedInventory;

	[Token(Token = "0x17000369")]
	public InventoryList RequestedInventory
	{
		[Token(Token = "0x60025B2")]
		[Address(RVA = "0x9A7EC4", Offset = "0x9A7EC4", VA = "0x9A7EC4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025B1")]
	[Address(RVA = "0x9A7E74", Offset = "0x9A7E74", VA = "0x9A7E74")]
	public GetInventoryRequest()
	{
	}

	[Token(Token = "0x60025B3")]
	[Address(RVA = "0x9A7ECC", Offset = "0x9A7ECC", VA = "0x9A7ECC")]
	public void SetupRequest()
	{
	}

	[Token(Token = "0x60025B4")]
	[Address(RVA = "0x9A7F84", Offset = "0x9A7F84", VA = "0x9A7F84", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
