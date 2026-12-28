using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004B0")]
[Attribute(Name = "RequireComponent", RVA = "0x84051C", Offset = "0x84051C")]
public class EventPopupTitle : MonoBehaviour
{
	[Token(Token = "0x4001CD1")]
	[FieldOffset(Offset = "0x18")]
	private IPopupDefinitionProvider _popupDefProvider;

	[Token(Token = "0x6001D65")]
	[Address(RVA = "0x9F5C38", Offset = "0x9F5C38", VA = "0x9F5C38")]
	public EventPopupTitle()
	{
	}

	[Token(Token = "0x6001D66")]
	[Address(RVA = "0x9F5C40", Offset = "0x9F5C40", VA = "0x9F5C40")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001D67")]
	[Address(RVA = "0x9F5D58", Offset = "0x9F5D58", VA = "0x9F5D58")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001D68")]
	[Address(RVA = "0x9F5E5C", Offset = "0x9F5E5C", VA = "0x9F5E5C")]
	private void OnPopupDefinitionProvided(PopupData.PopupDefinition def)
	{
	}
}
