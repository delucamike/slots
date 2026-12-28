using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000153")]
public class FriendStackItem : MonoBehaviour
{
	[Token(Token = "0x40005EE")]
	[FieldOffset(Offset = "0x18")]
	public Image Avatar;

	[Token(Token = "0x40005EF")]
	[FieldOffset(Offset = "0x20")]
	public Text Username;

	[Token(Token = "0x40005F0")]
	[FieldOffset(Offset = "0x28")]
	public Text Level;

	[Token(Token = "0x40005F1")]
	[FieldOffset(Offset = "0x30")]
	public Button SendGiftBtn;

	[Token(Token = "0x40005F2")]
	[FieldOffset(Offset = "0x38")]
	public GameObject GiftSentBtn;

	[Token(Token = "0x40005F3")]
	[FieldOffset(Offset = "0x40")]
	[HideInInspector]
	public string PlayerID;

	[Token(Token = "0x40005F4")]
	[FieldOffset(Offset = "0x48")]
	[HideInInspector]
	public string SocialID;

	[Token(Token = "0x40005F5")]
	[FieldOffset(Offset = "0x50")]
	public Image BGImage;

	[Token(Token = "0x6000699")]
	[Address(RVA = "0x18E8140", Offset = "0x18E8140", VA = "0x18E8140")]
	public FriendStackItem()
	{
	}

	[Token(Token = "0x600069A")]
	[Address(RVA = "0x18E7B9C", Offset = "0x18E7B9C", VA = "0x18E7B9C")]
	public void UpdateGiftIcon(bool giftSent)
	{
	}
}
