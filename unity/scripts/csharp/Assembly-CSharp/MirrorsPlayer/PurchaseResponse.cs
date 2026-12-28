using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006DE")]
public class PurchaseResponse
{
	[Token(Token = "0x20006DF")]
	public class DataContainer
	{
		[Token(Token = "0x400256F")]
		[FieldOffset(Offset = "0x10")]
		public string objectId;

		[Token(Token = "0x4002570")]
		[FieldOffset(Offset = "0x18")]
		public int quantity;

		[Token(Token = "0x60026D5")]
		[Address(RVA = "0xAA976C", Offset = "0xAA976C", VA = "0xAA976C")]
		public DataContainer()
		{
		}
	}

	[Token(Token = "0x400256E")]
	[FieldOffset(Offset = "0x10")]
	public DataContainer data;

	[Token(Token = "0x60026D4")]
	[Address(RVA = "0xAA9764", Offset = "0xAA9764", VA = "0xAA9764")]
	public PurchaseResponse()
	{
	}
}
