using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200014A")]
public class ButtonIds : MonoBehaviour
{
	[Token(Token = "0x40005C0")]
	[FieldOffset(Offset = "0x18")]
	[ReadOnly]
	public string ButtonGuid;

	[Token(Token = "0x40005C1")]
	[FieldOffset(Offset = "0x20")]
	public string SlotId;

	[Token(Token = "0x6000674")]
	[Address(RVA = "0xA5EEBC", Offset = "0xA5EEBC", VA = "0xA5EEBC")]
	public ButtonIds()
	{
	}
}
