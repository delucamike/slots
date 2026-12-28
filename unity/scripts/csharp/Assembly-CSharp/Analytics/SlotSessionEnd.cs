using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000595")]
public class SlotSessionEnd : BaseAnalyticEvent
{
	[Token(Token = "0x4002066")]
	[FieldOffset(Offset = "0x10")]
	public string SlotID;

	[Token(Token = "0x4002067")]
	[FieldOffset(Offset = "0x18")]
	public string SlotSessionID;

	[Token(Token = "0x4002068")]
	[FieldOffset(Offset = "0x20")]
	public int BetSessions;

	[Token(Token = "0x4002069")]
	[FieldOffset(Offset = "0x28")]
	public string Connectivity;

	[Token(Token = "0x60020A5")]
	[Address(RVA = "0x18CD098", Offset = "0x18CD098", VA = "0x18CD098")]
	public SlotSessionEnd(SlotSessionStart start)
	{
	}
}
