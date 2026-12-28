using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000158")]
public class ProgressIconContent : MonoBehaviour
{
	[Token(Token = "0x400060E")]
	[FieldOffset(Offset = "0x18")]
	public Text Username;

	[Token(Token = "0x400060F")]
	[FieldOffset(Offset = "0x20")]
	public Image Avatar;

	[Token(Token = "0x4000610")]
	[FieldOffset(Offset = "0x28")]
	[HideInInspector]
	public string MirrorsID;

	[Token(Token = "0x4000611")]
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	public string SocialID;

	[Token(Token = "0x4000612")]
	[FieldOffset(Offset = "0x38")]
	public float YOffset;

	[Token(Token = "0x4000613")]
	[FieldOffset(Offset = "0x3C")]
	public float XOffset;

	[Token(Token = "0x4000614")]
	[FieldOffset(Offset = "0x40")]
	public Text FriendCount;

	[Token(Token = "0x4000615")]
	[FieldOffset(Offset = "0x48")]
	public GameObject SinglePeg;

	[Token(Token = "0x4000616")]
	[FieldOffset(Offset = "0x50")]
	public GameObject DoublePeg;

	[Token(Token = "0x4000617")]
	[FieldOffset(Offset = "0x58")]
	public GameObject SingleItem;

	[Token(Token = "0x4000618")]
	[FieldOffset(Offset = "0x60")]
	public GameObject StackItem;

	[Token(Token = "0x4000619")]
	[FieldOffset(Offset = "0x68")]
	public GameObject StackBox;

	[Token(Token = "0x60006B4")]
	[Address(RVA = "0x9860C4", Offset = "0x9860C4", VA = "0x9860C4")]
	public ProgressIconContent()
	{
	}
}
