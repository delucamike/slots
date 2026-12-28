using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000074")]
public class DailyCooldownText : MonoBehaviour
{
	[Token(Token = "0x4000307")]
	[FieldOffset(Offset = "0x18")]
	private Text _cooldownText;

	[Token(Token = "0x4000308")]
	[FieldOffset(Offset = "0x20")]
	private TimeSpan _timeRemain;

	[Token(Token = "0x600043F")]
	[Address(RVA = "0x956A90", Offset = "0x956A90", VA = "0x956A90")]
	public DailyCooldownText()
	{
	}

	[Token(Token = "0x6000440")]
	[Address(RVA = "0x956A98", Offset = "0x956A98", VA = "0x956A98")]
	private void Start()
	{
	}

	[Token(Token = "0x6000441")]
	[Address(RVA = "0x956AF0", Offset = "0x956AF0", VA = "0x956AF0")]
	private void Update()
	{
	}
}
