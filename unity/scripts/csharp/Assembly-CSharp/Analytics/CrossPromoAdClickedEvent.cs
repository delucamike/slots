using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200058F")]
public class CrossPromoAdClickedEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4002049")]
	[FieldOffset(Offset = "0x10")]
	public string OperatingSystem;

	[Token(Token = "0x400204A")]
	[FieldOffset(Offset = "0x18")]
	public long BalanceCurrent;

	[Token(Token = "0x6002099")]
	[Address(RVA = "0x18CB23C", Offset = "0x18CB23C", VA = "0x18CB23C")]
	public CrossPromoAdClickedEvent()
	{
	}
}
