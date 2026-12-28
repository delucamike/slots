using System.Collections;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002F5")]
public class SetSymbolHandler : MonoBehaviour, ICellPopulationOutcomeHandler, ISpinHandler
{
	[Token(Token = "0x4001175")]
	[FieldOffset(Offset = "0x18")]
	public List<SymbolData> ReplacementSymbols;

	[Token(Token = "0x6001240")]
	[Address(RVA = "0x97EA50", Offset = "0x97EA50", VA = "0x97EA50")]
	public SetSymbolHandler()
	{
	}

	[Token(Token = "0x6001241")]
	[Address(RVA = "0x97EA58", Offset = "0x97EA58", VA = "0x97EA58", Slot = "4")]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001242")]
	[Address(RVA = "0x97EC1C", Offset = "0x97EC1C", VA = "0x97EC1C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
