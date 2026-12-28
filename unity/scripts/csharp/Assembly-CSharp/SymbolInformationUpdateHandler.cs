using System;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000246")]
public class SymbolInformationUpdateHandler : MonoBehaviour, IEnterSectionHandler, ISpinHandler
{
	[Serializable]
	[Token(Token = "0x2000247")]
	private class SymbolArrow
	{
		[Token(Token = "0x4000CEA")]
		[FieldOffset(Offset = "0x10")]
		public string TriggerName;

		[Token(Token = "0x4000CEB")]
		[FieldOffset(Offset = "0x18")]
		public Sprite ArrowSprite;

		[Token(Token = "0x4000CEC")]
		[FieldOffset(Offset = "0x20")]
		[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x828B40", Offset = "0x828B40")]
		public Quaternion Rotation;

		[Token(Token = "0x6000E5D")]
		[Address(RVA = "0xA4A720", Offset = "0xA4A720", VA = "0xA4A720")]
		public SymbolArrow()
		{
		}
	}

	[Token(Token = "0x4000CE0")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _creditSymbolIDPrefix;

	[Token(Token = "0x4000CE1")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _multiplierSymbolIDPrefix;

	[Token(Token = "0x4000CE2")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _multiplierTextSymbol;

	[Token(Token = "0x4000CE3")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _normalColorId;

	[Token(Token = "0x4000CE4")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _endColorId;

	[Token(Token = "0x4000CE5")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _endTrigger;

	[Token(Token = "0x4000CE6")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private int _creditAmountDivider;

	[Token(Token = "0x4000CE7")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private List<SymbolArrow> _symbolArrows;

	[Token(Token = "0x4000CE8")]
	[FieldOffset(Offset = "0x58")]
	private SpinController _spinController;

	[Token(Token = "0x4000CE9")]
	[FieldOffset(Offset = "0x60")]
	private Dictionary<string, WinAmount> _symbolIDToWinAmount;

	[Token(Token = "0x6000E52")]
	[Address(RVA = "0xA498D4", Offset = "0xA498D4", VA = "0xA498D4")]
	public SymbolInformationUpdateHandler()
	{
	}

	[Token(Token = "0x6000E53")]
	[Address(RVA = "0xA4997C", Offset = "0xA4997C", VA = "0xA4997C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000E54")]
	[Address(RVA = "0xA49B54", Offset = "0xA49B54", VA = "0xA49B54", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000E55")]
	[Address(RVA = "0xA49B90", Offset = "0xA49B90", VA = "0xA49B90")]
	private void LoadWinsFromPaytableSection(SlotPaytableSection section)
	{
	}

	[Token(Token = "0x6000E56")]
	[Address(RVA = "0xA49A00", Offset = "0xA49A00", VA = "0xA49A00")]
	private void RegisterSwapIn()
	{
	}

	[Token(Token = "0x6000E57")]
	[Address(RVA = "0xA49DFC", Offset = "0xA49DFC", VA = "0xA49DFC")]
	private void OnSwapIn(CellController cell)
	{
	}

	[Token(Token = "0x6000E58")]
	[Address(RVA = "0xA49FF4", Offset = "0xA49FF4", VA = "0xA49FF4")]
	private void UpdateCreditInfo(Symbol cellSymbol, WinAmount winAmount)
	{
	}

	[Token(Token = "0x6000E59")]
	[Address(RVA = "0xA4A2D8", Offset = "0xA4A2D8", VA = "0xA4A2D8")]
	private void UpdateCreditsColor(Symbol symbol, Trigger trigger)
	{
	}

	[Token(Token = "0x6000E5A")]
	[Address(RVA = "0xA4A0FC", Offset = "0xA4A0FC", VA = "0xA4A0FC")]
	private void UpdateMultiplierInfo(Symbol cellSymbol, WinAmount prizeForSymbol)
	{
	}

	[Token(Token = "0x6000E5B")]
	[Address(RVA = "0xA4A408", Offset = "0xA4A408", VA = "0xA4A408")]
	private void UpdateArrowInfo(Symbol symbol, WinAmount prizeForSymbol)
	{
	}

	[Token(Token = "0x6000E5C")]
	[Address(RVA = "0xA4A670", Offset = "0xA4A670", VA = "0xA4A670", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
