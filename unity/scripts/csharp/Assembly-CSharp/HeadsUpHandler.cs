using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000249")]
public class HeadsUpHandler : MonoBehaviour, ICellPopulationOutcomeHandler, IEvaluationResultHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000B6C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828C48", Offset = "0x828C48")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003897")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003898")]
		[FieldOffset(Offset = "0x18")]
		internal HeadsUpHandler _0024this;

		[Token(Token = "0x4003899")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400389A")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400389B")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A2D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D96")]
			[Address(RVA = "0x9B0ACC", Offset = "0x9B0ACC", VA = "0x9B0ACC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A2E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D97")]
			[Address(RVA = "0x9B0AD4", Offset = "0x9B0AD4", VA = "0x9B0AD4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D94")]
		[Address(RVA = "0x9B0048", Offset = "0x9B0048", VA = "0x9B0048")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004D95")]
		[Address(RVA = "0x9B0058", Offset = "0x9B0058", VA = "0x9B0058", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D98")]
		[Address(RVA = "0x9B0ADC", Offset = "0x9B0ADC", VA = "0x9B0ADC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D99")]
		[Address(RVA = "0x9B0AF0", Offset = "0x9B0AF0", VA = "0x9B0AF0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000CF1")]
	private const string _kWildBurst = "RandWild";

	[Token(Token = "0x4000CF2")]
	private const string _kWildReel = "WildReel";

	[Token(Token = "0x4000CF3")]
	private const string _kMultiplier = "Multiplier";

	[Token(Token = "0x4000CF4")]
	private const string _kPickBonus = "PickBonus";

	[Token(Token = "0x4000CF5")]
	private const char _kWildBurstReplacementCharacter = 'X';

	[Token(Token = "0x4000CF6")]
	[FieldOffset(Offset = "0x18")]
	public string HeadsUpSymbolId;

	[Token(Token = "0x4000CF7")]
	[FieldOffset(Offset = "0x20")]
	public string PickerGameTrigger;

	[Token(Token = "0x4000CF8")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _headsUpTableName;

	[Token(Token = "0x4000CF9")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _wildBurstTableName;

	[Token(Token = "0x4000CFA")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _multiplierTableName;

	[Token(Token = "0x4000CFB")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _wildSymbolId;

	[Token(Token = "0x4000CFC")]
	[FieldOffset(Offset = "0x48")]
	private bool _symbolFound;

	[Token(Token = "0x4000CFD")]
	[FieldOffset(Offset = "0x50")]
	private string _headsUpResult;

	[Token(Token = "0x4000CFE")]
	[FieldOffset(Offset = "0x58")]
	private SpinController _spinController;

	[Token(Token = "0x4000CFF")]
	[FieldOffset(Offset = "0x60")]
	private CascadingHandler _cascadingHandler;

	[Token(Token = "0x4000D00")]
	[FieldOffset(Offset = "0x68")]
	private List<SymbolData> _replacements;

	[Token(Token = "0x4000D01")]
	[FieldOffset(Offset = "0x70")]
	private SymbolData _headsUpSymbol;

	[Token(Token = "0x4000D02")]
	[FieldOffset(Offset = "0x78")]
	private TriggerHandler _triggerHandler;

	[Token(Token = "0x4000D03")]
	[FieldOffset(Offset = "0x80")]
	private long _multiplier;

	[Token(Token = "0x4000D04")]
	[FieldOffset(Offset = "0x88")]
	public UnityEvent OnRandomWilds;

	[Token(Token = "0x6000E63")]
	[Address(RVA = "0x9AEB10", Offset = "0x9AEB10", VA = "0x9AEB10")]
	public HeadsUpHandler()
	{
	}

	[Token(Token = "0x6000E64")]
	[Address(RVA = "0x9AEBE8", Offset = "0x9AEBE8", VA = "0x9AEBE8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000E65")]
	[Address(RVA = "0x9AEC70", Offset = "0x9AEC70", VA = "0x9AEC70", Slot = "4")]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000E66")]
	[Address(RVA = "0x9AFBB4", Offset = "0x9AFBB4", VA = "0x9AFBB4", Slot = "6")]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000E67")]
	[Address(RVA = "0x9AFFBC", Offset = "0x9AFFBC", VA = "0x9AFFBC", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000E68")]
	[Address(RVA = "0x9AF374", Offset = "0x9AF374", VA = "0x9AF374")]
	private void BurstWildsForEvaluation(CellPopulationOutcome outcome)
	{
	}

	[Token(Token = "0x6000E69")]
	[Address(RVA = "0x9AF890", Offset = "0x9AF890", VA = "0x9AF890")]
	private void TransformHeadsUpIntoWildForEvaluation()
	{
	}

	[Token(Token = "0x6000E6A")]
	[Address(RVA = "0x9AF6A0", Offset = "0x9AF6A0", VA = "0x9AF6A0")]
	private void WildReelForEvaluation(CellPopulationOutcome outcome)
	{
	}

	[Token(Token = "0x6000E6B")]
	[Address(RVA = "0x9AF8F0", Offset = "0x9AF8F0", VA = "0x9AF8F0")]
	private void RollMultiplier()
	{
	}

	[Token(Token = "0x6000E6C")]
	[Address(RVA = "0x9AFE40", Offset = "0x9AFE40", VA = "0x9AFE40")]
	private void ApplyMultiplier(EvaluationResult spinResult)
	{
	}

	[Token(Token = "0x6000E6D")]
	[Address(RVA = "0x9AFC80", Offset = "0x9AFC80", VA = "0x9AFC80")]
	private void RevertWilds(CellPopulationOutcome outcome)
	{
	}

	[Token(Token = "0x6000E6E")]
	[Address(RVA = "0x9AF9F4", Offset = "0x9AF9F4", VA = "0x9AF9F4")]
	private void ApplyWilds(CellPopulationOutcome outcome)
	{
	}

	[Token(Token = "0x6000E6F")]
	[Address(RVA = "0x9B0050", Offset = "0x9B0050", VA = "0x9B0050", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
