using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000171")]
public class LoyaltyXPBar : MonoBehaviour
{
	[Token(Token = "0x4000671")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Image _fillImg;

	[Token(Token = "0x4000672")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Text _tierInfoLabel;

	[Token(Token = "0x4000673")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject _maxFillCircle;

	[Token(Token = "0x4000674")]
	[FieldOffset(Offset = "0x30")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x81F328", Offset = "0x81F328")]
	[ReadOnly]
	[SerializeField]
	private string _nextTearInfoFormatKey;

	[Token(Token = "0x4000675")]
	[FieldOffset(Offset = "0x38")]
	[ReadOnly]
	[SerializeField]
	private string _maxTearInfoKey;

	[Token(Token = "0x6000711")]
	[Address(RVA = "0x1939F6C", Offset = "0x1939F6C", VA = "0x1939F6C")]
	public LoyaltyXPBar()
	{
	}

	[Token(Token = "0x6000712")]
	[Address(RVA = "0x1939FD4", Offset = "0x1939FD4", VA = "0x1939FD4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000713")]
	[Address(RVA = "0x1939FD8", Offset = "0x1939FD8", VA = "0x1939FD8")]
	private void UpdateLoyaltyXPBar()
	{
	}
}
