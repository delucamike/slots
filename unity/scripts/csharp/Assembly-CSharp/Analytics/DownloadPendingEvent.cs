using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000568")]
public class DownloadPendingEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F89")]
	[FieldOffset(Offset = "0x10")]
	public string DownloadID;

	[Token(Token = "0x6002066")]
	[Address(RVA = "0x18CB458", Offset = "0x18CB458", VA = "0x18CB458")]
	public DownloadPendingEvent(string id)
	{
	}
}
