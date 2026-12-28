using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000564")]
public class ClientDeviceEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F6E")]
	[FieldOffset(Offset = "0x10")]
	public string DeviceName;

	[Token(Token = "0x4001F6F")]
	[FieldOffset(Offset = "0x18")]
	public string DeviceType;

	[Token(Token = "0x4001F70")]
	[FieldOffset(Offset = "0x20")]
	public string HardwareVersion;

	[Token(Token = "0x4001F71")]
	[FieldOffset(Offset = "0x28")]
	public string OperatingSystem;

	[Token(Token = "0x4001F72")]
	[FieldOffset(Offset = "0x30")]
	public string OperatingSystemVersion;

	[Token(Token = "0x4001F73")]
	[FieldOffset(Offset = "0x38")]
	public string TimezoneOffset;

	[Token(Token = "0x4001F74")]
	[FieldOffset(Offset = "0x40")]
	public string UserLanguage;

	[Token(Token = "0x4001F75")]
	[FieldOffset(Offset = "0x48")]
	public int SystemMemorySize;

	[Token(Token = "0x6002061")]
	[Address(RVA = "0x18CAF2C", Offset = "0x18CAF2C", VA = "0x18CAF2C")]
	public ClientDeviceEvent()
	{
	}
}
