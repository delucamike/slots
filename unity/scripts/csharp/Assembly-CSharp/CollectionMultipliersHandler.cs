using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000219")]
public class CollectionMultipliersHandler : MonoBehaviour, IEnterSectionHandler, IStartSpinHandler, IStopSpinHandler, IEvaluationResultHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x2000B36")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826EA8", Offset = "0x826EA8")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003784")]
		[FieldOffset(Offset = "0x10")]
		internal CollectionMultipliersHandler _0024this;

		[Token(Token = "0x4003785")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003786")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003787")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x170009D9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C80")]
			[Address(RVA = "0xA7A390", Offset = "0xA7A390", VA = "0xA7A390", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009DA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C81")]
			[Address(RVA = "0xA7A398", Offset = "0xA7A398", VA = "0xA7A398", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C7E")]
		[Address(RVA = "0xA79820", Offset = "0xA79820", VA = "0xA79820")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004C7F")]
		[Address(RVA = "0xA7A254", Offset = "0xA7A254", VA = "0xA7A254", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C82")]
		[Address(RVA = "0xA7A3A0", Offset = "0xA7A3A0", VA = "0xA7A3A0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C83")]
		[Address(RVA = "0xA7A3A4", Offset = "0xA7A3A4", VA = "0xA7A3A4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B37")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826F08", Offset = "0x826F08")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003788")]
		[FieldOffset(Offset = "0x10")]
		internal EvaluationResult spinResult;

		[Token(Token = "0x4003789")]
		[FieldOffset(Offset = "0x18")]
		internal CollectionMultipliersHandler _0024this;

		[Token(Token = "0x400378A")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400378B")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400378C")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009DB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C86")]
			[Address(RVA = "0xA7A1DC", Offset = "0xA7A1DC", VA = "0xA7A1DC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009DC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C87")]
			[Address(RVA = "0xA7A1E4", Offset = "0xA7A1E4", VA = "0xA7A1E4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C84")]
		[Address(RVA = "0xA798B4", Offset = "0xA798B4", VA = "0xA798B4")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004C85")]
		[Address(RVA = "0xA79DF0", Offset = "0xA79DF0", VA = "0xA79DF0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C88")]
		[Address(RVA = "0xA7A1EC", Offset = "0xA7A1EC", VA = "0xA7A1EC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C89")]
		[Address(RVA = "0xA7A1F0", Offset = "0xA7A1F0", VA = "0xA7A1F0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826F68", Offset = "0x826F68")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400378D")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x400378E")]
		[FieldOffset(Offset = "0x18")]
		internal CollectionMultipliersHandler _0024this;

		[Token(Token = "0x400378F")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003790")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003791")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009DD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C8C")]
			[Address(RVA = "0xA7A908", Offset = "0xA7A908", VA = "0xA7A908", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009DE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C8D")]
			[Address(RVA = "0xA7A910", Offset = "0xA7A910", VA = "0xA7A910", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C8A")]
		[Address(RVA = "0xA79948", Offset = "0xA79948", VA = "0xA79948")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004C8B")]
		[Address(RVA = "0xA7A408", Offset = "0xA7A408", VA = "0xA7A408", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C8E")]
		[Address(RVA = "0xA7A918", Offset = "0xA7A918", VA = "0xA7A918", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C8F")]
		[Address(RVA = "0xA7A92C", Offset = "0xA7A92C", VA = "0xA7A92C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000BCC")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<string> _multiplierSymbols;

	[Token(Token = "0x4000BCD")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private int[] _restrictedReels;

	[Token(Token = "0x4000BCE")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x826D64", Offset = "0x826D64")]
	[SerializeField]
	private int _minNumberSymbols;

	[Token(Token = "0x4000BCF")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x826DB0", Offset = "0x826DB0")]
	[SerializeField]
	private string _bonusOddsSectionName;

	[Token(Token = "0x4000BD0")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _bonusActivationPickName;

	[Token(Token = "0x4000BD1")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _pickBonusTriggerName;

	[Token(Token = "0x4000BD2")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _picksPayoutSectionName;

	[Token(Token = "0x4000BD3")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x826E2C", Offset = "0x826E2C")]
	[SerializeField]
	private CollectionMultipliersController _controller;

	[Token(Token = "0x4000BD4")]
	[FieldOffset(Offset = "0x58")]
	private bool _shouldActivateBonus;

	[Token(Token = "0x4000BD5")]
	[FieldOffset(Offset = "0x60")]
	private Pick _lastOddsPick;

	[Token(Token = "0x4000BD6")]
	[FieldOffset(Offset = "0x68")]
	private Reel[] _reels;

	[Token(Token = "0x4000BD7")]
	[FieldOffset(Offset = "0x70")]
	private SpinController _spinController;

	[Token(Token = "0x4000BD8")]
	[FieldOffset(Offset = "0x78")]
	private TriggerHandler _triggerHandler;

	[Token(Token = "0x4000BD9")]
	[FieldOffset(Offset = "0x80")]
	private List<SimpleRoutine> _routines;

	[Token(Token = "0x4000BDA")]
	[FieldOffset(Offset = "0x88")]
	private List<OutcomeCell> _multiplierCells;

	[Token(Token = "0x4000BDB")]
	[FieldOffset(Offset = "0x90")]
	private List<Transform> _cellsMultiplierTransform;

	[Token(Token = "0x4000BDC")]
	[FieldOffset(Offset = "0x98")]
	private BetsController _betsController;

	[Token(Token = "0x6000D61")]
	[Address(RVA = "0xA78E8C", Offset = "0xA78E8C", VA = "0xA78E8C")]
	public CollectionMultipliersHandler()
	{
	}

	[Token(Token = "0x6000D62")]
	[Address(RVA = "0xA78F94", Offset = "0xA78F94", VA = "0xA78F94")]
	private void Start()
	{
	}

	[Token(Token = "0x6000D63")]
	[Address(RVA = "0xA78F98", Offset = "0xA78F98", VA = "0xA78F98")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000D64")]
	[Address(RVA = "0xA790DC", Offset = "0xA790DC", VA = "0xA790DC", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000D65")]
	[Address(RVA = "0xA79654", Offset = "0xA79654", VA = "0xA79654", Slot = "9")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6000D66")]
	[Address(RVA = "0xA797B4", Offset = "0xA797B4", VA = "0xA797B4", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000D67")]
	[Address(RVA = "0xA79828", Offset = "0xA79828", VA = "0xA79828", Slot = "8")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000D68")]
	[Address(RVA = "0xA798BC", Offset = "0xA798BC", VA = "0xA798BC", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000D69")]
	[Address(RVA = "0xA79950", Offset = "0xA79950", VA = "0xA79950")]
	private bool ShouldTriggerBonus()
	{
		return default;
	}

	[Token(Token = "0x6000D6A")]
	[Address(RVA = "0xA79A88", Offset = "0xA79A88", VA = "0xA79A88")]
	private void OnBetChanged(long newBet, BetDataPositioning positioning)
	{
	}

	[Token(Token = "0x6000D6B")]
	[Address(RVA = "0xA793B0", Offset = "0xA793B0", VA = "0xA793B0")]
	private void UpdateJackpotPrizes()
	{
	}

	[Token(Token = "0x6000D6C")]
	[Address(RVA = "0xA79A8C", Offset = "0xA79A8C", VA = "0xA79A8C")]
	private void OnReelStop(int reelId)
	{
	}

	[Token(Token = "0x6000D6D")]
	[Address(RVA = "0xA79DE8", Offset = "0xA79DE8", VA = "0xA79DE8", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
