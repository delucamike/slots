using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002C2")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x82E63C", Offset = "0x82E63C")]
public class RandomValueDisplayHandler : MonoBehaviour, IEnterSectionHandler, IExitSectionHandler, ISpinHandler
{
	[Serializable]
	[Token(Token = "0x20002C3")]
	public class NameConversion
	{
		[Token(Token = "0x4001088")]
		[FieldOffset(Offset = "0x10")]
		public string DataName;

		[Token(Token = "0x4001089")]
		[FieldOffset(Offset = "0x18")]
		public string DisplayName;

		[Token(Token = "0x600110D")]
		[Address(RVA = "0x9A0BD8", Offset = "0x9A0BD8", VA = "0x9A0BD8")]
		public NameConversion()
		{
		}
	}

	[Token(Token = "0x4001083")]
	[FieldOffset(Offset = "0x18")]
	public string DefaultTrigger;

	[Token(Token = "0x4001084")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private List<NameConversion> _nameConversionsData;

	[Token(Token = "0x4001085")]
	[FieldOffset(Offset = "0x28")]
	private Dictionary<string, string> _nameConversions;

	[Token(Token = "0x4001086")]
	[FieldOffset(Offset = "0x30")]
	private SpinController _spinController;

	[Token(Token = "0x4001087")]
	[FieldOffset(Offset = "0x38")]
	private RandomValueSymbolHandler _randomValueHandler;

	[Token(Token = "0x6001106")]
	[Address(RVA = "0x99FEB0", Offset = "0x99FEB0", VA = "0x99FEB0")]
	public RandomValueDisplayHandler()
	{
	}

	[Token(Token = "0x6001107")]
	[Address(RVA = "0x99FF08", Offset = "0x99FF08", VA = "0x99FF08")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001108")]
	[Address(RVA = "0x9A00B0", Offset = "0x9A00B0", VA = "0x9A00B0", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6001109")]
	[Address(RVA = "0x9A050C", Offset = "0x9A050C", VA = "0x9A050C", Slot = "6")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x600110A")]
	[Address(RVA = "0x9A0334", Offset = "0x9A0334", VA = "0x9A0334")]
	public void UpdateValues()
	{
	}

	[Token(Token = "0x600110B")]
	[Address(RVA = "0x9A075C", Offset = "0x9A075C", VA = "0x9A075C")]
	private void SwapIn(CellController cell)
	{
	}

	[Token(Token = "0x600110C")]
	[Address(RVA = "0x9A0BD0", Offset = "0x9A0BD0", VA = "0x9A0BD0", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
