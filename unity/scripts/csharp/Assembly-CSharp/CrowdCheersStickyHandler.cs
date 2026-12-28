using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200021D")]
public class CrowdCheersStickyHandler : MonoBehaviour, IEnterSectionHandler, IExitSectionHandler, IStartSpinHandler, ICellPopulationOutcomeHandler, IEvaluationResultHandler, IStopSpinHandler, ISpinHandler
{
	[Serializable]
	[Token(Token = "0x200021E")]
	private class CrowdCheersStickySymbol
	{
		[Token(Token = "0x4000BF9")]
		[FieldOffset(Offset = "0x10")]
		public string SymbolId;

		[Token(Token = "0x4000BFA")]
		[FieldOffset(Offset = "0x18")]
		public GameObject SymbolVisual;

		[Token(Token = "0x4000BFB")]
		[FieldOffset(Offset = "0x20")]
		public string DefaultReplacementValue;

		[Token(Token = "0x4000BFC")]
		[FieldOffset(Offset = "0x28")]
		public ReplacementIdValue[] ReplacementValues;

		[NonSerialized]
		[Token(Token = "0x4000BFD")]
		[FieldOffset(Offset = "0x30")]
		public long Duration;

		[Token(Token = "0x6000D95")]
		[Address(RVA = "0x952398", Offset = "0x952398", VA = "0x952398")]
		public CrowdCheersStickySymbol()
		{
		}

		[Token(Token = "0x6000D96")]
		[Address(RVA = "0x950E6C", Offset = "0x950E6C", VA = "0x950E6C")]
		public string GetReplacedIdValue(string originalValue)
		{
			return null;
		}
	}

	[Serializable]
	[Token(Token = "0x200021F")]
	private class ReplacementIdValue
	{
		[Token(Token = "0x4000BFE")]
		[FieldOffset(Offset = "0x10")]
		public string OriginalId;

		[Token(Token = "0x4000BFF")]
		[FieldOffset(Offset = "0x18")]
		public string ReplacedId;

		[Token(Token = "0x6000D97")]
		[Address(RVA = "0x9524B4", Offset = "0x9524B4", VA = "0x9524B4")]
		public ReplacementIdValue()
		{
		}
	}

	[Token(Token = "0x2000B3A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8270CC", Offset = "0x8270CC")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003793")]
		[FieldOffset(Offset = "0x10")]
		internal EvaluationResult spinResult;

		[Token(Token = "0x4003794")]
		[FieldOffset(Offset = "0x18")]
		internal List<PopulationEntry>.Enumerator _0024locvar0;

		[Token(Token = "0x4003795")]
		[FieldOffset(Offset = "0x30")]
		internal CrowdCheersStickyHandler _0024this;

		[Token(Token = "0x4003796")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003797")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003798")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x170009DF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C94")]
			[Address(RVA = "0x952110", Offset = "0x952110", VA = "0x952110", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009E0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C95")]
			[Address(RVA = "0x952118", Offset = "0x952118", VA = "0x952118", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C92")]
		[Address(RVA = "0x951104", Offset = "0x951104", VA = "0x951104")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004C93")]
		[Address(RVA = "0x951DE4", Offset = "0x951DE4", VA = "0x951DE4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C96")]
		[Address(RVA = "0x952120", Offset = "0x952120", VA = "0x952120", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C97")]
		[Address(RVA = "0x952134", Offset = "0x952134", VA = "0x952134", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B3B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82712C", Offset = "0x82712C")]
	private sealed class _003CRefreshStickiedSymbols_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003799")]
		[FieldOffset(Offset = "0x10")]
		internal CrowdCheersStickyHandler _0024this;

		[Token(Token = "0x400379A")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400379B")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400379C")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x170009E1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C9A")]
			[Address(RVA = "0x952234", Offset = "0x952234", VA = "0x952234", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009E2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C9B")]
			[Address(RVA = "0x95223C", Offset = "0x95223C", VA = "0x95223C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C98")]
		[Address(RVA = "0x9516B8", Offset = "0x9516B8", VA = "0x9516B8")]
		[DebuggerHidden]
		public _003CRefreshStickiedSymbols_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004C99")]
		[Address(RVA = "0x952198", Offset = "0x952198", VA = "0x952198", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C9C")]
		[Address(RVA = "0x952244", Offset = "0x952244", VA = "0x952244", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C9D")]
		[Address(RVA = "0x952258", Offset = "0x952258", VA = "0x952258", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000BE5")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<CrowdCheersStickySymbol> _stickySymbols;

	[Token(Token = "0x4000BE6")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private bool _shouldSaveStickySymbols;

	[Token(Token = "0x4000BE7")]
	[FieldOffset(Offset = "0x28")]
	private Dictionary<string, CrowdCheersStickySymbol> _cachedStickySymbols;

	[Token(Token = "0x4000BE8")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Transform _stickyLayer;

	[Token(Token = "0x4000BE9")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private StickyCamera _stickyCamera;

	[Token(Token = "0x4000BEA")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private int _stickyLayerIndex;

	[Token(Token = "0x4000BEB")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _pickSectionName;

	[Token(Token = "0x4000BEC")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private CrowdCheersEqualizerController[] _equalizers;

	[Token(Token = "0x4000BED")]
	[FieldOffset(Offset = "0x58")]
	private SerializedStickySymbols _stickySymbolsSave;

	[Token(Token = "0x4000BEE")]
	[FieldOffset(Offset = "0x60")]
	private string _currentSlotId;

	[Token(Token = "0x4000BEF")]
	[FieldOffset(Offset = "0x68")]
	private string _currentStickySymbolsSaveId;

	[Token(Token = "0x4000BF0")]
	[FieldOffset(Offset = "0x70")]
	private List<SerializedStickySymbols.StickiedSymbol> _stickiedPopulation;

	[Token(Token = "0x4000BF1")]
	[FieldOffset(Offset = "0x78")]
	private List<SerializedStickySymbols.StickiedSymbol> _newStickiedSymbols;

	[Token(Token = "0x4000BF2")]
	[FieldOffset(Offset = "0x80")]
	private List<List<GameObject>> _stickiedPopulationVisuals;

	[Token(Token = "0x4000BF3")]
	[FieldOffset(Offset = "0x88")]
	private Dictionary<OutcomeCell, CellReplacementData> _replacementDataPerCell;

	[Token(Token = "0x4000BF4")]
	[FieldOffset(Offset = "0x90")]
	private SpinController _spinController;

	[Token(Token = "0x4000BF5")]
	[FieldOffset(Offset = "0x98")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000BF6")]
	[FieldOffset(Offset = "0xA0")]
	private Reel[] _reels;

	[Token(Token = "0x4000BF7")]
	[FieldOffset(Offset = "0xA8")]
	private bool _enterSectionDone;

	[Token(Token = "0x4000BF8")]
	[FieldOffset(Offset = "0xB0")]
	private List<WildBurstItem> _activatedWilds;

	[Token(Token = "0x6000D79")]
	[Address(RVA = "0x94F53C", Offset = "0x94F53C", VA = "0x94F53C")]
	public CrowdCheersStickyHandler()
	{
	}

	[Token(Token = "0x6000D7A")]
	[Address(RVA = "0x94F544", Offset = "0x94F544", VA = "0x94F544")]
	private void Start()
	{
	}

	[Token(Token = "0x6000D7B")]
	[Address(RVA = "0x94FE40", Offset = "0x94FE40", VA = "0x94FE40")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000D7C")]
	[Address(RVA = "0x94FFD8", Offset = "0x94FFD8", VA = "0x94FFD8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000D7D")]
	[Address(RVA = "0x950094", Offset = "0x950094", VA = "0x950094", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000D7E")]
	[Address(RVA = "0x9501D8", Offset = "0x9501D8", VA = "0x9501D8", Slot = "6")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6000D7F")]
	[Address(RVA = "0x950270", Offset = "0x950270", VA = "0x950270", Slot = "7")]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6000D80")]
	[Address(RVA = "0x950790", Offset = "0x950790", VA = "0x950790", Slot = "8")]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000D81")]
	[Address(RVA = "0x951078", Offset = "0x951078", VA = "0x951078", Slot = "9")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000D82")]
	[Address(RVA = "0x95110C", Offset = "0x95110C", VA = "0x95110C", Slot = "10")]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000D83")]
	[Address(RVA = "0x950BA8", Offset = "0x950BA8", VA = "0x950BA8")]
	private void SaveOriginalSymbol(OutcomeCell outcomeCell)
	{
	}

	[Token(Token = "0x6000D84")]
	[Address(RVA = "0x94FBC4", Offset = "0x94FBC4", VA = "0x94FBC4")]
	private void RecoverStickyDurations()
	{
	}

	[Token(Token = "0x6000D85")]
	[Address(RVA = "0x951308", Offset = "0x951308", VA = "0x951308")]
	private void OnBetChanged(long totalBet, BetDataPositioning positioning)
	{
	}

	[Token(Token = "0x6000D86")]
	[Address(RVA = "0x94FD88", Offset = "0x94FD88", VA = "0x94FD88")]
	private void UpdateStickiedSymbolsFromBet(long totalBet)
	{
	}

	[Token(Token = "0x6000D87")]
	[Address(RVA = "0x95164C", Offset = "0x95164C", VA = "0x95164C")]
	[DebuggerHidden]
	private IEnumerator RefreshStickiedSymbols(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000D88")]
	[Address(RVA = "0x950AC4", Offset = "0x950AC4", VA = "0x950AC4")]
	private SerializedStickySymbols.StickiedSymbol TryGetStickiedSymbol(int reelIndex, int cellIndex)
	{
		return null;
	}

	[Token(Token = "0x6000D89")]
	[Address(RVA = "0x950CE8", Offset = "0x950CE8", VA = "0x950CE8")]
	private CrowdCheersStickySymbol TryGetStickySymbol(string symbolId)
	{
		return null;
	}

	[Token(Token = "0x6000D8A")]
	[Address(RVA = "0x950F54", Offset = "0x950F54", VA = "0x950F54")]
	private SerializedStickySymbols.StickiedSymbol StickSymbol(string symbolID, int reelIndex, int cellIndex)
	{
		return null;
	}

	[Token(Token = "0x6000D8B")]
	[Address(RVA = "0x951184", Offset = "0x951184", VA = "0x951184")]
	private void DecrementStickiedSymbols()
	{
	}

	[Token(Token = "0x6000D8C")]
	[Address(RVA = "0x950448", Offset = "0x950448", VA = "0x950448")]
	private void RemoveFinishedStickiedSymbols()
	{
	}

	[Token(Token = "0x6000D8D")]
	[Address(RVA = "0x950538", Offset = "0x950538", VA = "0x950538")]
	private void UpdateStickiedVisuals(bool updateReelSymbols = true, bool showStateInstantaneously = false)
	{
	}

	[Token(Token = "0x6000D8E")]
	[Address(RVA = "0x951BDC", Offset = "0x951BDC", VA = "0x951BDC")]
	private void UpdateReelSymbol(int reelIndex, int cellIndex, int value, bool showStateInstantaneously = false)
	{
	}

	[Token(Token = "0x6000D8F")]
	[Address(RVA = "0x951368", Offset = "0x951368", VA = "0x951368")]
	private void ResetAllWildBurst()
	{
	}

	[Token(Token = "0x6000D90")]
	[Address(RVA = "0x9517E8", Offset = "0x9517E8", VA = "0x9517E8")]
	private void UpdateStickiedVisual(int reelIndex, int cellIndex, CrowdCheersStickySymbol stickySymbol, int value, bool hasBetChanged)
	{
	}

	[Token(Token = "0x6000D91")]
	[Address(RVA = "0x9516D0", Offset = "0x9516D0", VA = "0x9516D0")]
	private void ClearStickiedVisual(int reelIndex, int cellIndex)
	{
	}

	[Token(Token = "0x6000D92")]
	[Address(RVA = "0x94FEB0", Offset = "0x94FEB0", VA = "0x94FEB0")]
	private void ClearStickiedVisuals()
	{
	}

	[Token(Token = "0x6000D93")]
	[Address(RVA = "0x951020", Offset = "0x951020", VA = "0x951020")]
	private void SaveStickiedSymbols()
	{
	}

	[Token(Token = "0x6000D94")]
	[Address(RVA = "0x951DDC", Offset = "0x951DDC", VA = "0x951DDC", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
