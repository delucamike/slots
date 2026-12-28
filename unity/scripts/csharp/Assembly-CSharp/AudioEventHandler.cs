using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000048")]
public class AudioEventHandler : MonoBehaviour
{
	[Token(Token = "0x4000130")]
	[FieldOffset(Offset = "0x18")]
	public string SwitchGroup;

	[Token(Token = "0x6000142")]
	[Address(RVA = "0x18DDA7C", Offset = "0x18DDA7C", VA = "0x18DDA7C")]
	public AudioEventHandler()
	{
	}

	[Token(Token = "0x6000143")]
	[Address(RVA = "0x18DDA84", Offset = "0x18DDA84", VA = "0x18DDA84")]
	public void PlaySound(string soundId)
	{
	}

	[Token(Token = "0x6000144")]
	[Address(RVA = "0x18DDB0C", Offset = "0x18DDB0C", VA = "0x18DDB0C")]
	public void SetSwitch(string switchId)
	{
	}
}
