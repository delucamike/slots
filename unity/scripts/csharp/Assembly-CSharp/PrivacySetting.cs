using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200048C")]
public class PrivacySetting : MonoBehaviour
{
	[Token(Token = "0x4001C2C")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _consentId;

	[Token(Token = "0x4001C2D")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Toggle _toggle;

	[Token(Token = "0x6001CB2")]
	[Address(RVA = "0x98F614", Offset = "0x98F614", VA = "0x98F614")]
	public PrivacySetting()
	{
	}

	[Token(Token = "0x6001CB3")]
	[Address(RVA = "0x98F61C", Offset = "0x98F61C", VA = "0x98F61C")]
	private void Start()
	{
	}

	[Token(Token = "0x6001CB4")]
	[Address(RVA = "0x98F6D0", Offset = "0x98F6D0", VA = "0x98F6D0")]
	public void ConfirmSetting()
	{
	}
}
