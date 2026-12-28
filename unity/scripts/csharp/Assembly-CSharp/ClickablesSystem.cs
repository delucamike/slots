using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200014C")]
[Attribute(Name = "RequireComponent", RVA = "0x81EAF0", Offset = "0x81EAF0")]
public class ClickablesSystem : MonoBehaviour
{
	[Token(Token = "0x40005D0")]
	[FieldOffset(Offset = "0x18")]
	public int MaxClicks;

	[Token(Token = "0x40005D1")]
	[FieldOffset(Offset = "0x1C")]
	[HideInInspector]
	public bool IsClickable;

	[Token(Token = "0x40005D2")]
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	public int ClickCount;

	[Token(Token = "0x40005D3")]
	[FieldOffset(Offset = "0x28")]
	private Animator _animator;

	[Token(Token = "0x40005D4")]
	[FieldOffset(Offset = "0x0")]
	private static int _clickCountHash;

	[Token(Token = "0x40005D5")]
	[FieldOffset(Offset = "0x4")]
	private static int _onClickHash;

	[Token(Token = "0x6000680")]
	[Address(RVA = "0xA718B8", Offset = "0xA718B8", VA = "0xA718B8")]
	public ClickablesSystem()
	{
	}

	[Token(Token = "0x6000681")]
	[Address(RVA = "0xA718C8", Offset = "0xA718C8", VA = "0xA718C8")]
	private void Start()
	{
	}

	[Token(Token = "0x6000682")]
	[Address(RVA = "0xA71924", Offset = "0xA71924", VA = "0xA71924")]
	public void CountClick()
	{
	}
}
