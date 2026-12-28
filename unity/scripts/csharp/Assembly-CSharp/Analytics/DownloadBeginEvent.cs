using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000566")]
public class DownloadBeginEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F80")]
	[FieldOffset(Offset = "0x10")]
	public int BundleCount;

	[Token(Token = "0x4001F81")]
	[FieldOffset(Offset = "0x18")]
	public string DownloadID;

	[Token(Token = "0x4001F82")]
	[FieldOffset(Offset = "0x20")]
	public string DataVersion;

	[Token(Token = "0x6002063")]
	[Address(RVA = "0x18CB3B0", Offset = "0x18CB3B0", VA = "0x18CB3B0")]
	public DownloadBeginEvent(int bundleCount, string contentId, string bundleVersion)
	{
	}
}
