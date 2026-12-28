using Il2CppDummyDll;

namespace Analytics;

[Token(Token = "0x2000569")]
public class ToggleSoundEvent : BaseAnalyticEvent
{
	[Token(Token = "0x4001F8A")]
	[FieldOffset(Offset = "0x10")]
	public bool IsMuted;

	[Token(Token = "0x4001F8B")]
	[FieldOffset(Offset = "0x18")]
	public string AudioType;

	[Token(Token = "0x6002067")]
	[Address(RVA = "0x18CF228", Offset = "0x18CF228", VA = "0x18CF228")]
	public ToggleSoundEvent(bool isOn, string soundType)
	{
	}
}
