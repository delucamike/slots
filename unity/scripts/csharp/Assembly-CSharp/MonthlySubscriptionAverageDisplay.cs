using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000409")]
[Attribute(Name = "RequireComponent", RVA = "0x839604", Offset = "0x839604")]
public class MonthlySubscriptionAverageDisplay : MonoBehaviour
{
	[Token(Token = "0x4001809")]
	private const long _kMonthlySeconds = 2419200L;

	[Token(Token = "0x400180A")]
	private const long _kRoundingValue = 250000L;

	[Token(Token = "0x400180B")]
	[FieldOffset(Offset = "0x18")]
	private Text _text;

	[Token(Token = "0x60018FF")]
	[Address(RVA = "0xAD003C", Offset = "0xAD003C", VA = "0xAD003C")]
	public MonthlySubscriptionAverageDisplay()
	{
	}

	[Token(Token = "0x6001900")]
	[Address(RVA = "0xAD0044", Offset = "0xAD0044", VA = "0xAD0044")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001901")]
	[Address(RVA = "0xAD009C", Offset = "0xAD009C", VA = "0xAD009C")]
	private void OnEnable()
	{
	}
}
