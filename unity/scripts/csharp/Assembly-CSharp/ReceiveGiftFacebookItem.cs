using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200048F")]
public class ReceiveGiftFacebookItem : MonoBehaviour
{
	[Token(Token = "0x4001C30")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	public string GiftContentID;

	[Token(Token = "0x4001C31")]
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	public string SocialID;

	[Token(Token = "0x4001C32")]
	[FieldOffset(Offset = "0x28")]
	[HideInInspector]
	public string SenderID;

	[Token(Token = "0x4001C33")]
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	public FriendGift Message;

	[Token(Token = "0x4001C34")]
	[FieldOffset(Offset = "0x38")]
	public Image Avatar;

	[Token(Token = "0x4001C35")]
	[FieldOffset(Offset = "0x40")]
	public Text DescriptionText;

	[Token(Token = "0x6001CBB")]
	[Address(RVA = "0x9A3DD0", Offset = "0x9A3DD0", VA = "0x9A3DD0")]
	public ReceiveGiftFacebookItem()
	{
	}

	[Token(Token = "0x6001CBC")]
	[Address(RVA = "0x9A3E58", Offset = "0x9A3E58", VA = "0x9A3E58")]
	public void OnReceiveGiftAccepted()
	{
	}
}
