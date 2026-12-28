using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003CD")]
[Attribute(Name = "RequireComponent", RVA = "0x8376F8", Offset = "0x8376F8")]
public class ConvertToCredits : MonoBehaviour
{
	[Token(Token = "0x40016B0")]
	[FieldOffset(Offset = "0x18")]
	private Text _text;

	[Token(Token = "0x60017F2")]
	[Address(RVA = "0x94E38C", Offset = "0x94E38C", VA = "0x94E38C")]
	public ConvertToCredits()
	{
	}

	[Token(Token = "0x60017F3")]
	[Address(RVA = "0x94E394", Offset = "0x94E394", VA = "0x94E394")]
	private void Awake()
	{
	}

	[Token(Token = "0x60017F4")]
	[Address(RVA = "0x94E3EC", Offset = "0x94E3EC", VA = "0x94E3EC")]
	public void SetText(int number)
	{
	}

	[Token(Token = "0x60017F5")]
	[Address(RVA = "0x94E430", Offset = "0x94E430", VA = "0x94E430")]
	public void SetText(long number)
	{
	}
}
