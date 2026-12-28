using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000562")]
public class GameStartedEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F66")]
	[FieldOffset(Offset = "0x10")]
	public string ClientVersion;

	[Token(Token = "0x4001F67")]
	[FieldOffset(Offset = "0x18")]
	public string UserLocale;

	[Token(Token = "0x4001F68")]
	[FieldOffset(Offset = "0x20")]
	public string PushNotificationToken;

	[Token(Token = "0x4001F69")]
	[FieldOffset(Offset = "0x28")]
	public string AndroidRegistrationID;

	[Token(Token = "0x4001F6A")]
	[FieldOffset(Offset = "0x30")]
	public string LoginType;

	[Token(Token = "0x4001F6B")]
	[FieldOffset(Offset = "0x38")]
	public string Connectivity;

	[Token(Token = "0x4001F6C")]
	[FieldOffset(Offset = "0x40")]
	public string SocialId;

	[Token(Token = "0x600205F")]
	[Address(RVA = "0x18CBA38", Offset = "0x18CBA38", VA = "0x18CBA38")]
	public GameStartedEvent()
	{
	}
}
