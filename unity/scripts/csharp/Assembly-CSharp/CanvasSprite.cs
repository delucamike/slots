using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x20004F0")]
[Attribute(Name = "RequireComponent", RVA = "0x842640", Offset = "0x842640")]
public class CanvasSprite : MonoBehaviour
{
	[Token(Token = "0x4001DF8")]
	[FieldOffset(Offset = "0x18")]
	public int SortingOffset;

	[Token(Token = "0x4001DF9")]
	[FieldOffset(Offset = "0x20")]
	private Canvas _canvas;

	[Token(Token = "0x4001DFA")]
	[FieldOffset(Offset = "0x28")]
	private SpriteRenderer _spriteRenderer;

	[Token(Token = "0x4001DFB")]
	[FieldOffset(Offset = "0x30")]
	private SortingGroup _sortingGroup;

	[Token(Token = "0x6001ED6")]
	[Address(RVA = "0xA5F7C8", Offset = "0xA5F7C8", VA = "0xA5F7C8")]
	public CanvasSprite()
	{
	}

	[Token(Token = "0x6001ED7")]
	[Address(RVA = "0xA5F7D0", Offset = "0xA5F7D0", VA = "0xA5F7D0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001ED8")]
	[Address(RVA = "0xA5F9B0", Offset = "0xA5F9B0", VA = "0xA5F9B0")]
	private void OnTransformParentChanged()
	{
	}

	[Token(Token = "0x6001ED9")]
	[Address(RVA = "0xA5F844", Offset = "0xA5F844", VA = "0xA5F844")]
	private void UpdateSortingGroup()
	{
	}

	[Token(Token = "0x6001EDA")]
	[Address(RVA = "0xA5F9B4", Offset = "0xA5F9B4", VA = "0xA5F9B4")]
	private void Update()
	{
	}
}
