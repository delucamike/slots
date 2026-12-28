using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006D7")]
public class InventoryList
{
	[Token(Token = "0x4002563")]
	[FieldOffset(Offset = "0x10")]
	public Dictionary<string, object> Data;

	[Token(Token = "0x60026C8")]
	[Address(RVA = "0xAA8FFC", Offset = "0xAA8FFC", VA = "0xAA8FFC")]
	public InventoryList()
	{
	}

	[Token(Token = "0x60026C9")]
	[Address(RVA = "0xAA9070", Offset = "0xAA9070", VA = "0xAA9070")]
	public GetInventoryData GetInventoryData()
	{
		return null;
	}
}
