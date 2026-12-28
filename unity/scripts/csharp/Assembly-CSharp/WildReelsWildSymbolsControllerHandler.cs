using System.Collections;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200033C")]
public class WildReelsWildSymbolsControllerHandler : MonoBehaviour, ICellPopulationOutcomeHandler, ISpinHandler
{
	[Token(Token = "0x4001379")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _wildSymbolID;

	[Token(Token = "0x400137A")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, int> _reelIndicesByNames;

	[Token(Token = "0x6001468")]
	[Address(RVA = "0x9E6950", Offset = "0x9E6950", VA = "0x9E6950")]
	public WildReelsWildSymbolsControllerHandler()
	{
	}

	[Token(Token = "0x6001469")]
	[Address(RVA = "0x9E6958", Offset = "0x9E6958", VA = "0x9E6958", Slot = "4")]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x600146A")]
	[Address(RVA = "0x9E6AE0", Offset = "0x9E6AE0", VA = "0x9E6AE0")]
	private void ChangeSymbolsToWilds(CellPopulationOutcome outcome)
	{
	}

	[Token(Token = "0x600146B")]
	[Address(RVA = "0x9E6CFC", Offset = "0x9E6CFC", VA = "0x9E6CFC", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
