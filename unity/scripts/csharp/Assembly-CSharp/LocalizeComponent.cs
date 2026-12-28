using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200016A")]
[Attribute(Name = "RequireComponent", RVA = "0x81F1A0", Offset = "0x81F1A0")]
public class LocalizeComponent : MonoBehaviour
{
	[Token(Token = "0x400065D")]
	[FieldOffset(Offset = "0x18")]
	public string LocalizationId;

	[Token(Token = "0x400065E")]
	[FieldOffset(Offset = "0x20")]
	public string[] ParameterList;

	[Token(Token = "0x400065F")]
	[FieldOffset(Offset = "0x28")]
	protected Text _textComponent;

	[Token(Token = "0x4000660")]
	[FieldOffset(Offset = "0x30")]
	protected string _text;

	[Token(Token = "0x60006FE")]
	[Address(RVA = "0x192F514", Offset = "0x192F514", VA = "0x192F514")]
	public LocalizeComponent()
	{
	}

	[Token(Token = "0x60006FF")]
	[Address(RVA = "0x192F51C", Offset = "0x192F51C", VA = "0x192F51C", Slot = "4")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x6000700")]
	[Address(RVA = "0x192F574", Offset = "0x192F574", VA = "0x192F574")]
	private void Start()
	{
	}

	[Token(Token = "0x6000701")]
	[Address(RVA = "0x192F580", Offset = "0x192F580", VA = "0x192F580")]
	public void Refresh()
	{
	}

	[Token(Token = "0x6000702")]
	[Address(RVA = "0x192F58C", Offset = "0x192F58C", VA = "0x192F58C", Slot = "5")]
	protected virtual void UpdateText()
	{
	}
}
