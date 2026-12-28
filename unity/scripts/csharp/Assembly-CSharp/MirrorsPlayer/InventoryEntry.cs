using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006D5")]
public class InventoryEntry
{
	[Token(Token = "0x400255F")]
	[FieldOffset(Offset = "0x10")]
	public string ObjectId;

	[Token(Token = "0x4002560")]
	[FieldOffset(Offset = "0x18")]
	public uint Quantity;

	[Token(Token = "0x60026C4")]
	[Address(RVA = "0xAA8D68", Offset = "0xAA8D68", VA = "0xAA8D68")]
	public InventoryEntry()
	{
	}

	[Token(Token = "0x60026C5")]
	[Address(RVA = "0xAA8DE8", Offset = "0xAA8DE8", VA = "0xAA8DE8", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
