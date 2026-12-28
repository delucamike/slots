using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20009FF")]
public class AkEventCallbackMsg
{
	[Token(Token = "0x400328C")]
	[FieldOffset(Offset = "0x10")]
	public AkCallbackInfo info;

	[Token(Token = "0x400328D")]
	[FieldOffset(Offset = "0x18")]
	public GameObject sender;

	[Token(Token = "0x400328E")]
	[FieldOffset(Offset = "0x20")]
	public AkCallbackType type;

	[Token(Token = "0x600473D")]
	[Address(RVA = "0x198A438", Offset = "0x198A438", VA = "0x198A438")]
	public AkEventCallbackMsg()
	{
	}
}
