using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003DA")]
public class FacebookFriendItem : MonoBehaviour
{
	[Token(Token = "0x40016E4")]
	[FieldOffset(Offset = "0x18")]
	public Toggle Checkbox;

	[Token(Token = "0x40016E5")]
	[FieldOffset(Offset = "0x20")]
	public Text Username;

	[Token(Token = "0x40016E6")]
	[FieldOffset(Offset = "0x28")]
	public Image AvatarImage;

	[Token(Token = "0x40016E7")]
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	public string SocialID;

	[Token(Token = "0x40016E8")]
	[FieldOffset(Offset = "0x38")]
	[HideInInspector]
	public string PlayerID;

	[Token(Token = "0x6001822")]
	[Address(RVA = "0xA0293C", Offset = "0xA0293C", VA = "0xA0293C")]
	public FacebookFriendItem()
	{
	}
}
