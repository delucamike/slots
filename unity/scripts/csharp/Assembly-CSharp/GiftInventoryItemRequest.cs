using System.Collections.Generic;
using Il2CppDummyDll;
using MirrorsPlayer;

[Token(Token = "0x2000697")]
public class GiftInventoryItemRequest : BaseRequest<GiftInventoryItemRequest>
{
	[Token(Token = "0x60025B5")]
	[Address(RVA = "0x9A9754", Offset = "0x9A9754", VA = "0x9A9754")]
	public GiftInventoryItemRequest()
	{
	}

	[Token(Token = "0x60025B6")]
	[Address(RVA = "0x9A97A4", Offset = "0x9A97A4", VA = "0x9A97A4")]
	public void SetupRequest(string userId, List<InventoryData> items)
	{
	}
}
