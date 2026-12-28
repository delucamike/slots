using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000563")]
public class TestGroupEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F6D")]
	[FieldOffset(Offset = "0x10")]
	public string AbTestCohort;

	[Token(Token = "0x6002060")]
	[Address(RVA = "0x18CF1FC", Offset = "0x18CF1FC", VA = "0x18CF1FC")]
	public TestGroupEvent(string abTestCohort)
	{
	}
}
