using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000535")]
public class SetTextOn : MonoBehaviour
{
	[Token(Token = "0x4001E93")]
	[FieldOffset(Offset = "0x18")]
	public bool Localized;

	[Token(Token = "0x4001E94")]
	[FieldOffset(Offset = "0x20")]
	public string LocalizationId;

	[Token(Token = "0x4001E95")]
	[FieldOffset(Offset = "0x28")]
	public Text[] Textfields;

	[Token(Token = "0x6001FB3")]
	[Address(RVA = "0x97EEA8", Offset = "0x97EEA8", VA = "0x97EEA8")]
	public SetTextOn()
	{
	}

	[Token(Token = "0x6001FB4")]
	[Address(RVA = "0x97EEB0", Offset = "0x97EEB0", VA = "0x97EEB0")]
	public void SetText(string text)
	{
	}
}
