using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000589")]
public class SpecialEventStartedEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4002025")]
	[FieldOffset(Offset = "0x10")]
	public string SpecialEventId;

	[Token(Token = "0x4002026")]
	[FieldOffset(Offset = "0x18")]
	public string SlotId;

	[Token(Token = "0x4002027")]
	[FieldOffset(Offset = "0x20")]
	public string DeviceName;

	[Token(Token = "0x4002028")]
	[FieldOffset(Offset = "0x28")]
	public string DeviceType;

	[Token(Token = "0x4002029")]
	[FieldOffset(Offset = "0x30")]
	public string HardwareVersion;

	[Token(Token = "0x400202A")]
	[FieldOffset(Offset = "0x38")]
	public string OperatingSystem;

	[Token(Token = "0x400202B")]
	[FieldOffset(Offset = "0x40")]
	public string OperatingSystemVersion;

	[Token(Token = "0x400202C")]
	[FieldOffset(Offset = "0x48")]
	public string LoginType;

	[Token(Token = "0x6002093")]
	[Address(RVA = "0x18CEF98", Offset = "0x18CEF98", VA = "0x18CEF98")]
	public SpecialEventStartedEvent(string id)
	{
	}
}
