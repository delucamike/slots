using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A01")]
public class AkEventCallbackData : ScriptableObject
{
	[Token(Token = "0x4003297")]
	[FieldOffset(Offset = "0x18")]
	public List<int> callbackFlags;

	[Token(Token = "0x4003298")]
	[FieldOffset(Offset = "0x20")]
	public List<string> callbackFunc;

	[Token(Token = "0x4003299")]
	[FieldOffset(Offset = "0x28")]
	public List<GameObject> callbackGameObj;

	[Token(Token = "0x400329A")]
	[FieldOffset(Offset = "0x30")]
	public int uFlags;

	[Token(Token = "0x6004742")]
	[Address(RVA = "0x198A4D4", Offset = "0x198A4D4", VA = "0x198A4D4")]
	public AkEventCallbackData()
	{
	}
}
