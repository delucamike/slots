using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000561")]
public abstract class BaseAnalyticEvent : IAnalyticsEvent
{
	[Token(Token = "0x4001F62")]
	public const string kDownloadStatusStarted = "STARTED";

	[Token(Token = "0x4001F63")]
	public const string kDownloadStatusFailed = "FAILED";

	[Token(Token = "0x4001F64")]
	public const string kDownloadStatusCompleted = "COMPLETED";

	[Token(Token = "0x4001F65")]
	public const string kPlayerOffline = "OFFLINE";

	[Token(Token = "0x600205C")]
	[Address(RVA = "0x18CA3B0", Offset = "0x18CA3B0", VA = "0x18CA3B0")]
	protected BaseAnalyticEvent()
	{
	}

	[Token(Token = "0x600205D")]
	[Address(RVA = "0x18CA570", Offset = "0x18CA570", VA = "0x18CA570")]
	protected static string GetCurrentTimestamp()
	{
		return null;
	}

	[Token(Token = "0x600205E")]
	[Address(RVA = "0x18CA720", Offset = "0x18CA720", VA = "0x18CA720")]
	protected string GetConnectivityString()
	{
		return null;
	}
}
