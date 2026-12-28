using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000565")]
public class InstallEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F76")]
	[FieldOffset(Offset = "0x10")]
	public string UserCountry;

	[Token(Token = "0x4001F77")]
	[FieldOffset(Offset = "0x18")]
	public string DeviceType;

	[Token(Token = "0x4001F78")]
	[FieldOffset(Offset = "0x20")]
	public string UserLanguage;

	[Token(Token = "0x4001F79")]
	[FieldOffset(Offset = "0x28")]
	public string OperatingSystem;

	[Token(Token = "0x4001F7A")]
	[FieldOffset(Offset = "0x30")]
	public string UserLocale;

	[Token(Token = "0x4001F7B")]
	[FieldOffset(Offset = "0x38")]
	public string ClientVersion;

	[Token(Token = "0x4001F7C")]
	[FieldOffset(Offset = "0x40")]
	public string StartClientVersion;

	[Token(Token = "0x4001F7D")]
	[FieldOffset(Offset = "0x48")]
	public string InstallDate;

	[Token(Token = "0x4001F7E")]
	[FieldOffset(Offset = "0x50")]
	public long BalanceCurrent;

	[Token(Token = "0x4001F7F")]
	[FieldOffset(Offset = "0x58")]
	public long BalancePremium;

	[Token(Token = "0x6002062")]
	[Address(RVA = "0x18CBF28", Offset = "0x18CBF28", VA = "0x18CBF28")]
	public InstallEvent()
	{
	}
}
