using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000332")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x833028", Offset = "0x833028")]
public class HoldNSpinJackpotDisplayer : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000333")]
	public class JackpotDisplay
	{
		[Token(Token = "0x400131E")]
		[FieldOffset(Offset = "0x10")]
		public string Name;

		[Token(Token = "0x400131F")]
		[FieldOffset(Offset = "0x18")]
		public Text Textfield;

		[Token(Token = "0x600142B")]
		[Address(RVA = "0x9C2DB0", Offset = "0x9C2DB0", VA = "0x9C2DB0")]
		public JackpotDisplay()
		{
		}
	}

	[Token(Token = "0x400131C")]
	[FieldOffset(Offset = "0x18")]
	private HoldNSpinBonus _holdNSpinBonus;

	[Token(Token = "0x400131D")]
	[FieldOffset(Offset = "0x20")]
	public List<JackpotDisplay> JackpotDisplays;

	[Token(Token = "0x6001427")]
	[Address(RVA = "0x9C2A5C", Offset = "0x9C2A5C", VA = "0x9C2A5C")]
	public HoldNSpinJackpotDisplayer()
	{
	}

	[Token(Token = "0x6001428")]
	[Address(RVA = "0x9C2A64", Offset = "0x9C2A64", VA = "0x9C2A64")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001429")]
	[Address(RVA = "0x9C2B14", Offset = "0x9C2B14", VA = "0x9C2B14")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600142A")]
	[Address(RVA = "0x9C2BF8", Offset = "0x9C2BF8", VA = "0x9C2BF8")]
	private void PopulateJackpotPanel(BonusGame bonus)
	{
	}
}
