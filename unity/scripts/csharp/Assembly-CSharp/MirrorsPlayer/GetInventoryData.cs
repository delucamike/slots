using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006D6")]
public class GetInventoryData
{
	[Token(Token = "0x4002561")]
	[FieldOffset(Offset = "0x10")]
	public string PlayerId;

	[Token(Token = "0x4002562")]
	[FieldOffset(Offset = "0x18")]
	public List<InventoryEntry> Inventory;

	[Token(Token = "0x60026C6")]
	[Address(RVA = "0xAA832C", Offset = "0xAA832C", VA = "0xAA832C")]
	public GetInventoryData()
	{
	}

	[Token(Token = "0x60026C7")]
	[Address(RVA = "0xAA83D0", Offset = "0xAA83D0", VA = "0xAA83D0", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
