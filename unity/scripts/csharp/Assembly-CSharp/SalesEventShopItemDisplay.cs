using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000383")]
public class SalesEventShopItemDisplay : MonoBehaviour
{
	[Token(Token = "0x4001591")]
	[FieldOffset(Offset = "0x18")]
	public Image Background;

	[Token(Token = "0x4001592")]
	[FieldOffset(Offset = "0x20")]
	public Image Gradient;

	[Token(Token = "0x4001593")]
	[FieldOffset(Offset = "0x28")]
	public Image CreditField;

	[Token(Token = "0x4001594")]
	[FieldOffset(Offset = "0x30")]
	public Image LoyaltyPointField;

	[Token(Token = "0x600166F")]
	[Address(RVA = "0xA36394", Offset = "0xA36394", VA = "0xA36394")]
	public SalesEventShopItemDisplay()
	{
	}
}
