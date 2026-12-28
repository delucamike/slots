using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000587")]
public class ExternalNavigationEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4002017")]
	[FieldOffset(Offset = "0x10")]
	public string Destination;

	[Token(Token = "0x6002091")]
	[Address(RVA = "0x18CB540", Offset = "0x18CB540", VA = "0x18CB540")]
	public ExternalNavigationEvent(string destination)
	{
	}
}
