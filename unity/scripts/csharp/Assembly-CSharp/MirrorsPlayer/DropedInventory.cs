using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006D9")]
public class DropedInventory
{
	[Token(Token = "0x4002567")]
	[FieldOffset(Offset = "0x10")]
	public Dictionary<string, object> Data;

	[Token(Token = "0x60026CD")]
	[Address(RVA = "0xAA7798", Offset = "0xAA7798", VA = "0xAA7798")]
	public DropedInventory()
	{
	}

	[Token(Token = "0x60026CE")]
	[Address(RVA = "0xAA780C", Offset = "0xAA780C", VA = "0xAA780C")]
	public InventoryData GetDroppedInventoryData()
	{
		return null;
	}
}
