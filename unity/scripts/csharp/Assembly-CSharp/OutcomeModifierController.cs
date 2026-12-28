using System;
using System.Collections;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000221")]
public class OutcomeModifierController : MonoBehaviour, ICellPopulationOutcomeHandler, IVirtualStopsHandler, ISpinHandler
{
	[Token(Token = "0x4000C00")]
	[FieldOffset(Offset = "0x18")]
	public Action<CellPopulationOutcome> CellPopCallback;

	[Token(Token = "0x4000C01")]
	[FieldOffset(Offset = "0x20")]
	public Action<SpinController, List<int>> StopsCallback;

	[Token(Token = "0x6000D9C")]
	[Address(RVA = "0x1862124", Offset = "0x1862124", VA = "0x1862124")]
	public OutcomeModifierController()
	{
	}

	[Token(Token = "0x6000D9D")]
	[Address(RVA = "0x186212C", Offset = "0x186212C", VA = "0x186212C", Slot = "4")]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000D9E")]
	[Address(RVA = "0x18621BC", Offset = "0x18621BC", VA = "0x18621BC", Slot = "6")]
	public IEnumerator HandleVirtualStops(List<int> stops)
	{
		return null;
	}

	[Token(Token = "0x6000D9F")]
	[Address(RVA = "0x1862270", Offset = "0x1862270", VA = "0x1862270", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
