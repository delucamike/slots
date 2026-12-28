using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000150")]
public class FriendDisplayComponent : MonoBehaviour
{
	[Token(Token = "0x40005DC")]
	private const string _kDefaultFriendName = "DefaultFriendName";

	[Token(Token = "0x40005DD")]
	[FieldOffset(Offset = "0x18")]
	public Image BackgroundImage;

	[Token(Token = "0x40005DE")]
	[FieldOffset(Offset = "0x20")]
	public Image FriendImage;

	[Token(Token = "0x40005DF")]
	[FieldOffset(Offset = "0x28")]
	public Text FriendName;

	[Token(Token = "0x40005E0")]
	[FieldOffset(Offset = "0x30")]
	public int TransparencyValue;

	[Token(Token = "0x600068D")]
	[Address(RVA = "0x18E5B98", Offset = "0x18E5B98", VA = "0x18E5B98")]
	public FriendDisplayComponent()
	{
	}

	[Token(Token = "0x600068E")]
	[Address(RVA = "0x18E5BA8", Offset = "0x18E5BA8", VA = "0x18E5BA8")]
	public void SetFriend(SerializedLocalData.FriendDisplayInfo friend, bool isTransparent)
	{
	}
}
