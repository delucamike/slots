using Il2CppDummyDll;

[Token(Token = "0x2000A02")]
public class WwiseEventTracker
{
	[Token(Token = "0x400329B")]
	[FieldOffset(Offset = "0x10")]
	public float currentDuration;

	[Token(Token = "0x400329C")]
	[FieldOffset(Offset = "0x14")]
	public float currentDurationProportion;

	[Token(Token = "0x400329D")]
	[FieldOffset(Offset = "0x18")]
	public bool eventIsPlaying;

	[Token(Token = "0x400329E")]
	[FieldOffset(Offset = "0x19")]
	public bool fadeoutTriggered;

	[Token(Token = "0x400329F")]
	[FieldOffset(Offset = "0x1C")]
	public uint playingID;

	[Token(Token = "0x40032A0")]
	[FieldOffset(Offset = "0x20")]
	public float previousEventStartTime;

	[Token(Token = "0x6004743")]
	[Address(RVA = "0x1768228", Offset = "0x1768228", VA = "0x1768228")]
	public WwiseEventTracker()
	{
	}

	[Token(Token = "0x6004744")]
	[Address(RVA = "0x176823C", Offset = "0x176823C", VA = "0x176823C")]
	public void CallbackHandler(object in_cookie, AkCallbackType in_type, object in_info)
	{
	}
}
