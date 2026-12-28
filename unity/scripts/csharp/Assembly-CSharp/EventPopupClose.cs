using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004AB")]
public class EventPopupClose : MonoBehaviour
{
	[Token(Token = "0x4001CBF")]
	[FieldOffset(Offset = "0x18")]
	private IPopupDefinitionProvider _popupDefProvider;

	[Token(Token = "0x6001D4A")]
	[Address(RVA = "0x9F4164", Offset = "0x9F4164", VA = "0x9F4164")]
	public EventPopupClose()
	{
	}

	[Token(Token = "0x6001D4B")]
	[Address(RVA = "0x9F416C", Offset = "0x9F416C", VA = "0x9F416C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001D4C")]
	[Address(RVA = "0x9F4284", Offset = "0x9F4284", VA = "0x9F4284")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001D4D")]
	[Address(RVA = "0x9F4388", Offset = "0x9F4388", VA = "0x9F4388")]
	private void OnPopupDefProvided(PopupData.PopupDefinition def)
	{
	}
}
