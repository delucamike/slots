using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x200058C")]
public class TestEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4002043")]
	[FieldOffset(Offset = "0x10")]
	public string Param;

	[Token(Token = "0x6002096")]
	[Address(RVA = "0x18CF1D0", Offset = "0x18CF1D0", VA = "0x18CF1D0")]
	public TestEvent(string param)
	{
	}
}
