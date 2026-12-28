using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000046")]
public class AudioAutoPlayer : MonoBehaviour
{
	[Token(Token = "0x400012B")]
	[FieldOffset(Offset = "0x18")]
	public string SoundId;

	[Token(Token = "0x400012C")]
	[FieldOffset(Offset = "0x20")]
	public string DeactivateSoundId;

	[Token(Token = "0x600013C")]
	[Address(RVA = "0x18DD750", Offset = "0x18DD750", VA = "0x18DD750")]
	public AudioAutoPlayer()
	{
	}

	[Token(Token = "0x600013D")]
	[Address(RVA = "0x18DD758", Offset = "0x18DD758", VA = "0x18DD758")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600013E")]
	[Address(RVA = "0x18DD85C", Offset = "0x18DD85C", VA = "0x18DD85C")]
	private void OnDisable()
	{
	}
}
