using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200020D")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x826224", Offset = "0x826224")]
public class BonusGameController : MonoBehaviour, IEvaluationResultHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000B27")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82645C", Offset = "0x82645C")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400372D")]
		[FieldOffset(Offset = "0x10")]
		internal bool _003CautoPlay_003E__0;

		[Token(Token = "0x400372E")]
		[FieldOffset(Offset = "0x18")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x400372F")]
		[FieldOffset(Offset = "0x20")]
		internal BonusGameParameters _003Cparameters_003E__0;

		[Token(Token = "0x4003730")]
		[FieldOffset(Offset = "0x28")]
		internal BonusGameOutcome _003Coutcome_003E__0;

		[Token(Token = "0x4003731")]
		[FieldOffset(Offset = "0x30")]
		internal BonusGameController _0024this;

		[Token(Token = "0x4003732")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003733")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003734")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x170009BF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C2C")]
			[Address(RVA = "0x196F4CC", Offset = "0x196F4CC", VA = "0x196F4CC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009C0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C2D")]
			[Address(RVA = "0x196F4D4", Offset = "0x196F4D4", VA = "0x196F4D4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C2A")]
		[Address(RVA = "0x196EDA0", Offset = "0x196EDA0", VA = "0x196EDA0")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004C2B")]
		[Address(RVA = "0x196F044", Offset = "0x196F044", VA = "0x196F044", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C2E")]
		[Address(RVA = "0x196F4DC", Offset = "0x196F4DC", VA = "0x196F4DC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C2F")]
		[Address(RVA = "0x196F4F0", Offset = "0x196F4F0", VA = "0x196F4F0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000B76")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x826288", Offset = "0x826288")]
	public string SymbolName;

	[Token(Token = "0x4000B77")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x8262C0", Offset = "0x8262C0")]
	[AttributeAttribute(Name = "RangeAttribute", RVA = "0x8262C0", Offset = "0x8262C0")]
	public int MinNumber;

	[Token(Token = "0x4000B78")]
	[FieldOffset(Offset = "0x24")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x826314", Offset = "0x826314")]
	[AttributeAttribute(Name = "RangeAttribute", RVA = "0x826314", Offset = "0x826314")]
	public int MaxNumberPerReel;

	[Token(Token = "0x4000B79")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x826368", Offset = "0x826368")]
	public int[] RestrictedReels;

	[Token(Token = "0x4000B7A")]
	[FieldOffset(Offset = "0x30")]
	public bool RefreshCellsAfterBonus;

	[Token(Token = "0x4000B7B")]
	[FieldOffset(Offset = "0x31")]
	public bool ExitSectionOnTrigger;

	[Token(Token = "0x4000B7C")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x8263A0", Offset = "0x8263A0")]
	public BonusGame BonusGameHandler;

	[Token(Token = "0x4000B7D")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x8263D8", Offset = "0x8263D8")]
	public bool IsBetDenomination;

	[Token(Token = "0x4000B7E")]
	[FieldOffset(Offset = "0x48")]
	public UnityEvent OnBonusGameStarted;

	[Token(Token = "0x4000B7F")]
	[FieldOffset(Offset = "0x50")]
	public SchedulerEvent OnBonusStartAnim;

	[Token(Token = "0x4000B80")]
	[FieldOffset(Offset = "0x58")]
	public UnityEvent OnBonusGameEnded;

	[Token(Token = "0x4000B81")]
	[FieldOffset(Offset = "0x60")]
	public SchedulerEvent OnBonusEndAnim;

	[Token(Token = "0x4000B82")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826410", Offset = "0x826410")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x826410", Offset = "0x826410")]
	private Action<BonusGameOutcome> m_OnBonusGameHandlerOutcome;

	[Token(Token = "0x4000B83")]
	[FieldOffset(Offset = "0x70")]
	private int _bonusCount;

	[Token(Token = "0x4000B84")]
	[FieldOffset(Offset = "0x78")]
	private SpinController _spinController;

	[Token(Token = "0x4000B85")]
	[FieldOffset(Offset = "0x0")]
	private static readonly string[] _sSymbolNameSeparators;

	[Token(Token = "0x14000081")]
	public event Action<BonusGameOutcome> OnBonusGameHandlerOutcome
	{
		[Token(Token = "0x6000D1F")]
		[Address(RVA = "0x196E830", Offset = "0x196E830", VA = "0x196E830")]
		add
		{
		}
		[Token(Token = "0x6000D20")]
		[Address(RVA = "0x196E918", Offset = "0x196E918", VA = "0x196E918")]
		remove
		{
		}
	}

	[Token(Token = "0x6000D1E")]
	[Address(RVA = "0x196E814", Offset = "0x196E814", VA = "0x196E814")]
	public BonusGameController()
	{
	}

	[Token(Token = "0x6000D21")]
	[Address(RVA = "0x196EA00", Offset = "0x196EA00", VA = "0x196EA00")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000D22")]
	[Address(RVA = "0x196EA58", Offset = "0x196EA58", VA = "0x196EA58")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000D23")]
	[Address(RVA = "0x196EA5C", Offset = "0x196EA5C", VA = "0x196EA5C", Slot = "4")]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000D24")]
	[Address(RVA = "0x196ED14", Offset = "0x196ED14", VA = "0x196ED14", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000D25")]
	[Address(RVA = "0x196EAA8", Offset = "0x196EAA8", VA = "0x196EAA8")]
	private int GetBonusSymbolsCount(CellPopulationOutcome outcome)
	{
		return default;
	}

	[Token(Token = "0x6000D26")]
	[Address(RVA = "0x196EDA8", Offset = "0x196EDA8", VA = "0x196EDA8")]
	private static int CountOccurencesOnReel(PopulationEntry reel, string symbol)
	{
		return default;
	}

	[Token(Token = "0x6000D28")]
	[Address(RVA = "0x196EFA0", Offset = "0x196EFA0", VA = "0x196EFA0", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
