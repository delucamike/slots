using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000023")]
public class ClockAnim : MonoBehaviour
{
	[Token(Token = "0x400009B")]
	[FieldOffset(Offset = "0x18")]
	public Transform HourHand;

	[Token(Token = "0x400009C")]
	[FieldOffset(Offset = "0x20")]
	public Transform MinuteHand;

	[Token(Token = "0x400009D")]
	[FieldOffset(Offset = "0x28")]
	public Transform SecondHand;

	[Token(Token = "0x60000C1")]
	[Address(RVA = "0xA72208", Offset = "0xA72208", VA = "0xA72208")]
	public ClockAnim()
	{
	}

	[Token(Token = "0x60000C2")]
	[Address(RVA = "0xA72210", Offset = "0xA72210", VA = "0xA72210")]
	private void Update()
	{
	}
}
