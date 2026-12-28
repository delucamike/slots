using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000594")]
public class SlotSessionStart : BaseAnalyticEvent
{
	[Token(Token = "0x4002061")]
	private const string _kSlotSessionPrefix = "S";

	[Token(Token = "0x4002062")]
	[FieldOffset(Offset = "0x10")]
	public NavigationSources NavigationSource;

	[Token(Token = "0x4002063")]
	[FieldOffset(Offset = "0x18")]
	public string SlotID;

	[Token(Token = "0x4002064")]
	[FieldOffset(Offset = "0x20")]
	public string SlotSessionID;

	[Token(Token = "0x4002065")]
	[FieldOffset(Offset = "0x28")]
	public string Connectivity;

	[Token(Token = "0x60020A4")]
	[Address(RVA = "0x18CCF5C", Offset = "0x18CCF5C", VA = "0x18CCF5C")]
	public SlotSessionStart()
	{
	}
}
