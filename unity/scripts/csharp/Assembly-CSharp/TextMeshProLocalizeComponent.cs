using Il2CppDummyDll;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000170")]
[Attribute(Name = "RequireComponent", RVA = "0x81F294", Offset = "0x81F294")]
public class TextMeshProLocalizeComponent : MonoBehaviour
{
	[Token(Token = "0x400066D")]
	[FieldOffset(Offset = "0x18")]
	public string LocalizationId;

	[Token(Token = "0x400066E")]
	[FieldOffset(Offset = "0x20")]
	public string[] ParameterList;

	[Token(Token = "0x400066F")]
	[FieldOffset(Offset = "0x28")]
	private TextMeshProUGUI _textComponent;

	[Token(Token = "0x4000670")]
	[FieldOffset(Offset = "0x30")]
	private string _text;

	[Token(Token = "0x600070C")]
	[Address(RVA = "0xA5A8E0", Offset = "0xA5A8E0", VA = "0xA5A8E0")]
	public TextMeshProLocalizeComponent()
	{
	}

	[Token(Token = "0x600070D")]
	[Address(RVA = "0xA5A8E8", Offset = "0xA5A8E8", VA = "0xA5A8E8")]
	private void Awake()
	{
	}

	[Token(Token = "0x600070E")]
	[Address(RVA = "0xA5A940", Offset = "0xA5A940", VA = "0xA5A940")]
	private void Start()
	{
	}

	[Token(Token = "0x600070F")]
	[Address(RVA = "0xA5AA80", Offset = "0xA5AA80", VA = "0xA5AA80")]
	public void Refresh()
	{
	}

	[Token(Token = "0x6000710")]
	[Address(RVA = "0xA5A944", Offset = "0xA5A944", VA = "0xA5A944")]
	private void UpdateText()
	{
	}
}
