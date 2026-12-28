using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006D8")]
public class InventoryData
{
	[Token(Token = "0x4002564")]
	[FieldOffset(Offset = "0x10")]
	public string PlayerId;

	[Token(Token = "0x4002565")]
	[FieldOffset(Offset = "0x18")]
	public string ObjectId;

	[Token(Token = "0x4002566")]
	[FieldOffset(Offset = "0x20")]
	public uint Quantity;

	[Token(Token = "0x60026CA")]
	[Address(RVA = "0xAA89F4", Offset = "0xAA89F4", VA = "0xAA89F4")]
	public InventoryData()
	{
	}

	[Token(Token = "0x60026CB")]
	[Address(RVA = "0xAA8A84", Offset = "0xAA8A84", VA = "0xAA8A84")]
	public InventoryData(string plyaerId, string objectId, uint quantity)
	{
	}

	[Token(Token = "0x60026CC")]
	[Address(RVA = "0xAA8AC4", Offset = "0xAA8AC4", VA = "0xAA8AC4", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
