using Il2CppDummyDll;

namespace Facebook.Unity.Example;

[Token(Token = "0x200083D")]
internal class Pay : MenuBase
{
	[Token(Token = "0x4002A18")]
	[FieldOffset(Offset = "0x60")]
	private string payProduct;

	[Token(Token = "0x60030BC")]
	[Address(RVA = "0xA023BC", Offset = "0xA023BC", VA = "0xA023BC")]
	public Pay()
	{
	}

	[Token(Token = "0x60030BD")]
	[Address(RVA = "0xA02430", Offset = "0xA02430", VA = "0xA02430", Slot = "5")]
	protected override void GetGui()
	{
	}

	[Token(Token = "0x60030BE")]
	[Address(RVA = "0xA024B4", Offset = "0xA024B4", VA = "0xA024B4")]
	private void CallFBPay()
	{
	}
}
