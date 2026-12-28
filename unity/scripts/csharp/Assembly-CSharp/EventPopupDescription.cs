using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004AC")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x8403A4", Offset = "0x8403A4")]
public class EventPopupDescription : MonoBehaviour
{
	[Token(Token = "0x4001CC0")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840408", Offset = "0x840408")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x840408", Offset = "0x840408")]
	private Action m_OnDescriptionChanged;

	[Token(Token = "0x4001CC1")]
	[FieldOffset(Offset = "0x20")]
	private IPopupDefinitionProvider _popupDefProvider;

	[Token(Token = "0x4001CC2")]
	[FieldOffset(Offset = "0x28")]
	private Text _textfield;

	[Token(Token = "0x140000CA")]
	public event Action OnDescriptionChanged
	{
		[Token(Token = "0x6001D4F")]
		[Address(RVA = "0x9F43D4", Offset = "0x9F43D4", VA = "0x9F43D4")]
		add
		{
		}
		[Token(Token = "0x6001D50")]
		[Address(RVA = "0x9F44BC", Offset = "0x9F44BC", VA = "0x9F44BC")]
		remove
		{
		}
	}

	[Token(Token = "0x6001D4E")]
	[Address(RVA = "0x9F43CC", Offset = "0x9F43CC", VA = "0x9F43CC")]
	public EventPopupDescription()
	{
	}

	[Token(Token = "0x6001D51")]
	[Address(RVA = "0x9F45A4", Offset = "0x9F45A4", VA = "0x9F45A4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001D52")]
	[Address(RVA = "0x9F46C8", Offset = "0x9F46C8", VA = "0x9F46C8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001D53")]
	[Address(RVA = "0x9F47CC", Offset = "0x9F47CC", VA = "0x9F47CC")]
	private void OnPopupDefProvided(PopupData.PopupDefinition def)
	{
	}
}
