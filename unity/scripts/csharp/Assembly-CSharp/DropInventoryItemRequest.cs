using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x2000695")]
public class DropInventoryItemRequest : BaseRequest<DropInventoryItemRequest>
{
	[Token(Token = "0x4002508")]
	[FieldOffset(Offset = "0xC0")]
	private DropedInventory _dropedInventory;

	[Token(Token = "0x17000368")]
	public DropedInventory DropedInventory
	{
		[Token(Token = "0x60025AE")]
		[Address(RVA = "0x9316E8", Offset = "0x9316E8", VA = "0x9316E8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60025AD")]
	[Address(RVA = "0x931698", Offset = "0x931698", VA = "0x931698")]
	public DropInventoryItemRequest()
	{
	}

	[Token(Token = "0x60025AF")]
	[Address(RVA = "0x9316F0", Offset = "0x9316F0", VA = "0x9316F0")]
	public void SetupRequest(string itemId, uint quantity)
	{
	}

	[Token(Token = "0x60025B0")]
	[Address(RVA = "0x931888", Offset = "0x931888", VA = "0x931888", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}
}
