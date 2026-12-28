using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20009F4")]
public class AkMultiPosEvent
{
	[Token(Token = "0x400326C")]
	[FieldOffset(Offset = "0x10")]
	public bool eventIsPlaying;

	[Token(Token = "0x400326D")]
	[FieldOffset(Offset = "0x18")]
	public List<AkAmbient> list;

	[Token(Token = "0x6004706")]
	[Address(RVA = "0xB3453C", Offset = "0xB3453C", VA = "0xB3453C")]
	public AkMultiPosEvent()
	{
	}

	[Token(Token = "0x6004707")]
	[Address(RVA = "0xB345AC", Offset = "0xB345AC", VA = "0xB345AC")]
	public void FinishedPlaying(object in_cookie, AkCallbackType in_type, object in_info)
	{
	}
}
