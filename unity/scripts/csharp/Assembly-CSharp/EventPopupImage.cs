using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004AE")]
[Attribute(Name = "RequireComponent", RVA = "0x8404A8", Offset = "0x8404A8")]
public class EventPopupImage : MonoBehaviour
{
	[Token(Token = "0x4001CC8")]
	[FieldOffset(Offset = "0x18")]
	private IPopupDefinitionProvider _popupDefProvider;

	[Token(Token = "0x4001CC9")]
	[FieldOffset(Offset = "0x20")]
	private SpriteLoader _iconLoader;

	[Token(Token = "0x6001D5A")]
	[Address(RVA = "0x9F50D4", Offset = "0x9F50D4", VA = "0x9F50D4")]
	public EventPopupImage()
	{
	}

	[Token(Token = "0x6001D5B")]
	[Address(RVA = "0x9F50DC", Offset = "0x9F50DC", VA = "0x9F50DC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001D5C")]
	[Address(RVA = "0x9F520C", Offset = "0x9F520C", VA = "0x9F520C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001D5D")]
	[Address(RVA = "0x9F5310", Offset = "0x9F5310", VA = "0x9F5310")]
	private void OnPopupDefProvided(PopupData.PopupDefinition def)
	{
	}
}
