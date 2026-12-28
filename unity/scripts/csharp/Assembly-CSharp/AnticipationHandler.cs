using System;
using System.Collections;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002E0")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x82F46C", Offset = "0x82F46C")]
public class AnticipationHandler : MonoBehaviour, IEnterSectionHandler, IExitSectionHandler, IEvaluationResultHandler, ISpinHandler
{
	[Serializable]
	[Token(Token = "0x20002E1")]
	public class PrizeEvent
	{
		[Token(Token = "0x4001130")]
		[FieldOffset(Offset = "0x10")]
		public string PrizeName;

		[Token(Token = "0x4001131")]
		[FieldOffset(Offset = "0x18")]
		public UnityEventInt OnSymbolHitEvent;

		[Token(Token = "0x4001132")]
		[FieldOffset(Offset = "0x20")]
		public bool Ignore;

		[Token(Token = "0x4001133")]
		[FieldOffset(Offset = "0x21")]
		public bool AnticipateReels;

		[Token(Token = "0x4001134")]
		[FieldOffset(Offset = "0x22")]
		public bool AnticipateInstantWins;

		[Token(Token = "0x60011F7")]
		[Address(RVA = "0x18D9544", Offset = "0x18D9544", VA = "0x18D9544")]
		public PrizeEvent()
		{
		}
	}

	[Token(Token = "0x20002E2")]
	private enum PatternType
	{
		[Token(Token = "0x4001136")]
		Winline,
		[Token(Token = "0x4001137")]
		Scatter,
		[Token(Token = "0x4001138")]
		Multiway
	}

	[Token(Token = "0x20002E3")]
	private class AnticipationDefinition
	{
		[Token(Token = "0x4001139")]
		[FieldOffset(Offset = "0x10")]
		public string PrizeName;

		[Token(Token = "0x400113A")]
		[FieldOffset(Offset = "0x18")]
		public List<PrizeSymbol> RequiredSymbols;

		[Token(Token = "0x400113B")]
		[FieldOffset(Offset = "0x20")]
		public int MinimumCount;

		[Token(Token = "0x400113C")]
		[FieldOffset(Offset = "0x24")]
		public SlotPrizePayStrategy PayStrategy;

		[Token(Token = "0x400113D")]
		[FieldOffset(Offset = "0x28")]
		public PatternType Type;

		[Token(Token = "0x400113E")]
		[FieldOffset(Offset = "0x2C")]
		public int FailReelId;

		[Token(Token = "0x400113F")]
		[FieldOffset(Offset = "0x30")]
		public bool AnticipateReels;

		[Token(Token = "0x60011F8")]
		[Address(RVA = "0x18D71DC", Offset = "0x18D71DC", VA = "0x18D71DC")]
		public AnticipationDefinition()
		{
		}
	}

	[Token(Token = "0x4001126")]
	[FieldOffset(Offset = "0x18")]
	public bool UseHighlight;

	[Token(Token = "0x4001127")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _highlightOnTrigger;

	[Token(Token = "0x4001128")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _highlightOffTrigger;

	[Token(Token = "0x4001129")]
	[FieldOffset(Offset = "0x30")]
	public bool MaximumOnePerReel;

	[Token(Token = "0x400112A")]
	[FieldOffset(Offset = "0x38")]
	public List<PrizeEvent> PrizeEvents;

	[Token(Token = "0x400112B")]
	[FieldOffset(Offset = "0x40")]
	private List<AnticipationDefinition> _anticipationDefinitions;

	[Token(Token = "0x400112C")]
	[FieldOffset(Offset = "0x48")]
	private List<string> _symbols;

	[Token(Token = "0x400112D")]
	[FieldOffset(Offset = "0x50")]
	private Dictionary<int, List<AnticipationDefinition>> _advancedPrizes;

	[Token(Token = "0x400112E")]
	[FieldOffset(Offset = "0x58")]
	private SpinController _spinController;

	[Token(Token = "0x400112F")]
	[FieldOffset(Offset = "0x60")]
	private int _reelId;

	[Token(Token = "0x170001F2")]
	public int ReelId
	{
		[Token(Token = "0x60011EB")]
		[Address(RVA = "0x18D667C", Offset = "0x18D667C", VA = "0x18D667C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60011EA")]
	[Address(RVA = "0x18D659C", Offset = "0x18D659C", VA = "0x18D659C")]
	public AnticipationHandler()
	{
	}

	[Token(Token = "0x60011EC")]
	[Address(RVA = "0x18D6684", Offset = "0x18D6684", VA = "0x18D6684")]
	private void Awake()
	{
	}

	[Token(Token = "0x60011ED")]
	[Address(RVA = "0x18D66DC", Offset = "0x18D66DC", VA = "0x18D66DC", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x60011EE")]
	[Address(RVA = "0x18D6B6C", Offset = "0x18D6B6C", VA = "0x18D6B6C")]
	private AnticipationDefinition GetDefinition(SlotPrize prize)
	{
		return null;
	}

	[Token(Token = "0x60011EF")]
	[Address(RVA = "0x18D71EC", Offset = "0x18D71EC", VA = "0x18D71EC", Slot = "6")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x60011F0")]
	[Address(RVA = "0x18D731C", Offset = "0x18D731C", VA = "0x18D731C")]
	private List<int> GetPotentialSymbolAmounts(string symbolId, List<Strip> strips, List<PopulationEntry> populationEntries)
	{
		return null;
	}

	[Token(Token = "0x60011F1")]
	[Address(RVA = "0x18D76AC", Offset = "0x18D76AC", VA = "0x18D76AC")]
	private List<int> GetSymbolResultAmounts(string symbolId, List<PopulationEntry> populationEntries)
	{
		return null;
	}

	[Token(Token = "0x60011F2")]
	[Address(RVA = "0x18D789C", Offset = "0x18D789C", VA = "0x18D789C", Slot = "7")]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x60011F3")]
	[Address(RVA = "0x18D8314", Offset = "0x18D8314", VA = "0x18D8314")]
	private void CheckAnticipation(int checkStart, int checkEnd, int rangeStart, int rangeEnd, bool resetOnNone, AnticipationDefinition anticipationDef, Dictionary<string, List<int>> resultSymbols, Dictionary<string, List<int>> potentialSymbols)
	{
	}

	[Token(Token = "0x60011F4")]
	[Address(RVA = "0x18D895C", Offset = "0x18D895C", VA = "0x18D895C")]
	private void AdvancePrize(AnticipationDefinition def, int reelId)
	{
	}

	[Token(Token = "0x60011F5")]
	[Address(RVA = "0x18D8A70", Offset = "0x18D8A70", VA = "0x18D8A70")]
	private void OnReelStop(int reelId)
	{
	}

	[Token(Token = "0x60011F6")]
	[Address(RVA = "0x18D9360", Offset = "0x18D9360", VA = "0x18D9360", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
