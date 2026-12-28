using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000334")]
public class SlotBackgroundController : MonoBehaviour
{
	[Token(Token = "0x4001320")]
	[FieldOffset(Offset = "0x18")]
	public GameObject baseGameBackground;

	[Token(Token = "0x4001321")]
	[FieldOffset(Offset = "0x20")]
	public GameObject pickerBackground;

	[Token(Token = "0x600142C")]
	[Address(RVA = "0x1884AF0", Offset = "0x1884AF0", VA = "0x1884AF0")]
	public SlotBackgroundController()
	{
	}

	[Token(Token = "0x600142D")]
	[Address(RVA = "0x1884AF8", Offset = "0x1884AF8", VA = "0x1884AF8")]
	public void OnFreeSpinUpdated(int amountLeft)
	{
	}
}
