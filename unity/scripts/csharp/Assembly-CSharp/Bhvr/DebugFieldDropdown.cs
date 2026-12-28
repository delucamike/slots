using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace Bhvr;

[Token(Token = "0x20005C5")]
public class DebugFieldDropdown : DebugField
{
	[Token(Token = "0x400217F")]
	[FieldOffset(Offset = "0x40")]
	public Text ValueLabel;

	[Token(Token = "0x4002180")]
	[FieldOffset(Offset = "0x48")]
	private List<string> _valuesList;

	[Token(Token = "0x4002181")]
	[FieldOffset(Offset = "0x50")]
	public InfoFetcher InfoFetcherObject;

	[Token(Token = "0x4002182")]
	[FieldOffset(Offset = "0x58")]
	private bool hasBeenInitializedOnce;

	[Token(Token = "0x4002183")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private Dropdown _dropdown;

	[Token(Token = "0x600213A")]
	[Address(RVA = "0x191B7C8", Offset = "0x191B7C8", VA = "0x191B7C8")]
	public DebugFieldDropdown()
	{
	}

	[Token(Token = "0x600213B")]
	[Address(RVA = "0x191B7D0", Offset = "0x191B7D0", VA = "0x191B7D0")]
	public void Start()
	{
	}

	[Token(Token = "0x600213C")]
	[Address(RVA = "0x191BB98", Offset = "0x191BB98", VA = "0x191BB98")]
	public void SetItemText(string text)
	{
	}

	[Token(Token = "0x600213D")]
	[Address(RVA = "0x191B894", Offset = "0x191B894", VA = "0x191B894")]
	public void RefreshUIData()
	{
	}

	[Token(Token = "0x600213E")]
	[Address(RVA = "0x191BC58", Offset = "0x191BC58", VA = "0x191BC58")]
	public void OnValueChanged(int selectedIndex)
	{
	}

	[Token(Token = "0x600213F")]
	[Address(RVA = "0x191BD18", Offset = "0x191BD18", VA = "0x191BD18")]
	public void SetFieldValue(string value)
	{
	}
}
