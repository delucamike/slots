using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004A2")]
public class SlotCollectionStarsProgression : MonoBehaviour
{
	[Token(Token = "0x4001C7D")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Sprite _fullStarImage;

	[Token(Token = "0x4001C7E")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Sprite _emptyStarImage;

	[Token(Token = "0x4001C7F")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private SpriteRenderer _tier1Star;

	[Token(Token = "0x4001C80")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private SpriteRenderer _tier2Star;

	[Token(Token = "0x4001C81")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private SpriteRenderer _tier3Star;

	[Token(Token = "0x6001D0A")]
	[Address(RVA = "0x188C68C", Offset = "0x188C68C", VA = "0x188C68C")]
	public SlotCollectionStarsProgression()
	{
	}

	[Token(Token = "0x6001D0B")]
	[Address(RVA = "0x188C694", Offset = "0x188C694", VA = "0x188C694")]
	private void Start()
	{
	}
}
