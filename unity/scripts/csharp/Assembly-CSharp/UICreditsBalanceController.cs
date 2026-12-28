using Il2CppDummyDll;

[Token(Token = "0x20004C8")]
public class UICreditsBalanceController : UICurrencyBalanceController
{
	[Token(Token = "0x6001DD9")]
	[Address(RVA = "0x8DA0BC", Offset = "0x8DA0BC", VA = "0x8DA0BC")]
	public UICreditsBalanceController()
	{
	}

	[Token(Token = "0x6001DDA")]
	[Address(RVA = "0x8DA0DC", Offset = "0x8DA0DC", VA = "0x8DA0DC", Slot = "4")]
	protected override long GetBalance()
	{
		return default;
	}

	[Token(Token = "0x6001DDB")]
	[Address(RVA = "0x8DA0F8", Offset = "0x8DA0F8", VA = "0x8DA0F8", Slot = "5")]
	protected override void BindUserState()
	{
	}

	[Token(Token = "0x6001DDC")]
	[Address(RVA = "0x8DA27C", Offset = "0x8DA27C", VA = "0x8DA27C", Slot = "6")]
	protected override void UnbindUserState()
	{
	}
}
