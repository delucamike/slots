using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000002")]
public class SpriteMaskExample05 : MonoBehaviour
{
	[Token(Token = "0x4000001")]
	[FieldOffset(Offset = "0x18")]
	public Sprite spriteAnimal1;

	[Token(Token = "0x4000002")]
	[FieldOffset(Offset = "0x20")]
	public Sprite spriteAnimal2;

	[Token(Token = "0x4000003")]
	[FieldOffset(Offset = "0x28")]
	public Sprite spriteCloud;

	[Token(Token = "0x4000004")]
	[FieldOffset(Offset = "0x30")]
	public Sprite spriteTree;

	[Token(Token = "0x4000005")]
	[FieldOffset(Offset = "0x38")]
	public GameObject target;

	[Token(Token = "0x6000001")]
	[Address(RVA = "0xA9E084", Offset = "0xA9E084", VA = "0xA9E084")]
	public SpriteMaskExample05()
	{
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0xA9E08C", Offset = "0xA9E08C", VA = "0xA9E08C")]
	private void Start()
	{
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0xA9E304", Offset = "0xA9E304", VA = "0xA9E304")]
	private SpriteRenderer attachSprite(Sprite sprite, Vector2 position)
	{
		return null;
	}
}
