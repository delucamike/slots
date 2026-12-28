using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000567")]
public class DownloadEndEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F83")]
	[FieldOffset(Offset = "0x10")]
	public string ErrorCode;

	[Token(Token = "0x4001F84")]
	[FieldOffset(Offset = "0x18")]
	public string DataVersion;

	[Token(Token = "0x4001F85")]
	[FieldOffset(Offset = "0x20")]
	public int BundleCount;

	[Token(Token = "0x4001F86")]
	[FieldOffset(Offset = "0x24")]
	public int Duration;

	[Token(Token = "0x4001F87")]
	[FieldOffset(Offset = "0x28")]
	public string DownloadID;

	[Token(Token = "0x4001F88")]
	[FieldOffset(Offset = "0x30")]
	public string DownloadStatus;

	[Token(Token = "0x6002064")]
	[Address(RVA = "0x18CB3F0", Offset = "0x18CB3F0", VA = "0x18CB3F0")]
	public DownloadEndEvent()
	{
	}

	[Token(Token = "0x6002065")]
	[Address(RVA = "0x18CB3F8", Offset = "0x18CB3F8", VA = "0x18CB3F8")]
	public DownloadEndEvent(string errorCode, string bundleVersion, int count, int duration, string id, string status)
	{
	}
}
