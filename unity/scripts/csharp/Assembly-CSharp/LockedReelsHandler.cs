using System.Collections;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000259")]
public class LockedReelsHandler : MonoBehaviour, IEnterSectionHandler, IExitSectionHandler, IStartSpinHandler, ICellPopulationOutcomeHandler, ISpinHandler
{
	[Token(Token = "0x4000D5C")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _lockedReelsPaytableSectionName;

	[Token(Token = "0x4000D5D")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x829488", Offset = "0x829488")]
	private List<int> _reelsToLockIndexes;

	[Token(Token = "0x4000D5E")]
	[FieldOffset(Offset = "0x28")]
	private List<int> _lockedReelsIndexes;

	[Token(Token = "0x4000D5F")]
	[FieldOffset(Offset = "0x30")]
	private Dictionary<int, PopulationEntry> _lockedReelPopulation;

	[Token(Token = "0x4000D60")]
	[FieldOffset(Offset = "0x38")]
	private SpinController _spinController;

	[Token(Token = "0x6000EBA")]
	[Address(RVA = "0x1932B58", Offset = "0x1932B58", VA = "0x1932B58")]
	public LockedReelsHandler()
	{
	}

	[Token(Token = "0x6000EBB")]
	[Address(RVA = "0x1932BF0", Offset = "0x1932BF0", VA = "0x1932BF0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000EBC")]
	[Address(RVA = "0x1932C48", Offset = "0x1932C48", VA = "0x1932C48", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000EBD")]
	[Address(RVA = "0x1932FBC", Offset = "0x1932FBC", VA = "0x1932FBC", Slot = "6")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6000EBE")]
	[Address(RVA = "0x1932EA8", Offset = "0x1932EA8", VA = "0x1932EA8")]
	public void LockReel(int reelId)
	{
	}

	[Token(Token = "0x6000EBF")]
	[Address(RVA = "0x1933158", Offset = "0x1933158", VA = "0x1933158")]
	public void UnlockReel(int reelId)
	{
	}

	[Token(Token = "0x6000EC0")]
	[Address(RVA = "0x1933268", Offset = "0x1933268", VA = "0x1933268", Slot = "7")]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6000EC1")]
	[Address(RVA = "0x1933420", Offset = "0x1933420", VA = "0x1933420", Slot = "8")]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000EC2")]
	[Address(RVA = "0x1933590", Offset = "0x1933590", VA = "0x1933590", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
