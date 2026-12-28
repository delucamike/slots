using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000152")]
public class FriendIconNotification : MonoBehaviour
{
	[Token(Token = "0x40005E9")]
	[FieldOffset(Offset = "0x18")]
	public GameObject ItemPrefab;

	[Token(Token = "0x40005EA")]
	[FieldOffset(Offset = "0x20")]
	public Transform ContentParent;

	[Token(Token = "0x40005EB")]
	[FieldOffset(Offset = "0x28")]
	public CloseStackBox BGPanel;

	[Token(Token = "0x40005EC")]
	[FieldOffset(Offset = "0x30")]
	public Color PrimaryColor;

	[Token(Token = "0x40005ED")]
	[FieldOffset(Offset = "0x40")]
	public Color SecondaryColor;

	[Token(Token = "0x6000697")]
	[Address(RVA = "0x18E8138", Offset = "0x18E8138", VA = "0x18E8138")]
	public FriendIconNotification()
	{
	}

	[Token(Token = "0x6000698")]
	[Address(RVA = "0x18E7C5C", Offset = "0x18E7C5C", VA = "0x18E7C5C")]
	public void ResizeClosingPanel()
	{
	}
}
