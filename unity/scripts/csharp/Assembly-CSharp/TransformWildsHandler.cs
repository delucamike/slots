using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200032C")]
public class TransformWildsHandler : MonoBehaviour, ICellPopulationOutcomeHandler, IEvaluationResultHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000C80")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832BAC", Offset = "0x832BAC")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E3F")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x4003E40")]
		[FieldOffset(Offset = "0x18")]
		internal TransformWildsHandler _0024this;

		[Token(Token = "0x4003E41")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003E42")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E43")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B8D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600529C")]
			[Address(RVA = "0x8D4490", Offset = "0x8D4490", VA = "0x8D4490", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B8E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600529D")]
			[Address(RVA = "0x8D4498", Offset = "0x8D4498", VA = "0x8D4498", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600529A")]
		[Address(RVA = "0x8D3BD8", Offset = "0x8D3BD8", VA = "0x8D3BD8")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600529B")]
		[Address(RVA = "0x8D4284", Offset = "0x8D4284", VA = "0x8D4284", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600529E")]
		[Address(RVA = "0x8D44A0", Offset = "0x8D44A0", VA = "0x8D44A0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600529F")]
		[Address(RVA = "0x8D44B4", Offset = "0x8D44B4", VA = "0x8D44B4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C81")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832C0C", Offset = "0x832C0C")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E44")]
		[FieldOffset(Offset = "0x10")]
		internal EvaluationResult evalResult;

		[Token(Token = "0x4003E45")]
		[FieldOffset(Offset = "0x18")]
		internal TransformWildsHandler _0024this;

		[Token(Token = "0x4003E46")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003E47")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E48")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B8F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052A2")]
			[Address(RVA = "0x8D465C", Offset = "0x8D465C", VA = "0x8D465C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B90")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052A3")]
			[Address(RVA = "0x8D4664", Offset = "0x8D4664", VA = "0x8D4664", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052A0")]
		[Address(RVA = "0x8D3C6C", Offset = "0x8D3C6C", VA = "0x8D3C6C")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60052A1")]
		[Address(RVA = "0x8D4518", Offset = "0x8D4518", VA = "0x8D4518", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052A4")]
		[Address(RVA = "0x8D466C", Offset = "0x8D466C", VA = "0x8D466C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052A5")]
		[Address(RVA = "0x8D4670", Offset = "0x8D4670", VA = "0x8D4670", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C82")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x832C6C", Offset = "0x832C6C")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E49")]
		[FieldOffset(Offset = "0x10")]
		internal TransformWildsHandler _0024this;

		[Token(Token = "0x4003E4A")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003E4B")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003E4C")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B91")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052A8")]
			[Address(RVA = "0x8D4950", Offset = "0x8D4950", VA = "0x8D4950", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B92")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052A9")]
			[Address(RVA = "0x8D4958", Offset = "0x8D4958", VA = "0x8D4958", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052A6")]
		[Address(RVA = "0x8D3CE0", Offset = "0x8D3CE0", VA = "0x8D3CE0")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60052A7")]
		[Address(RVA = "0x8D46D4", Offset = "0x8D46D4", VA = "0x8D46D4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052AA")]
		[Address(RVA = "0x8D4960", Offset = "0x8D4960", VA = "0x8D4960", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052AB")]
		[Address(RVA = "0x8D4974", Offset = "0x8D4974", VA = "0x8D4974", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40012EA")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _wildSymbolName;

	[Token(Token = "0x40012EB")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _transformTriggerName;

	[Token(Token = "0x40012EC")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _transformSymbolName;

	[Token(Token = "0x40012ED")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _transformWildAnimTrigger;

	[Token(Token = "0x40012EE")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _transformWildAnimEndState;

	[Token(Token = "0x40012EF")]
	[FieldOffset(Offset = "0x40")]
	private bool _hasWildTransformation;

	[Token(Token = "0x40012F0")]
	[FieldOffset(Offset = "0x41")]
	private bool _hasTransformTrigger;

	[Token(Token = "0x40012F1")]
	[FieldOffset(Offset = "0x48")]
	private List<OutcomeCell> _replacedOutcomeCells;

	[Token(Token = "0x40012F2")]
	[FieldOffset(Offset = "0x50")]
	private List<Animator> _transformedWildsAnimators;

	[Token(Token = "0x40012F3")]
	[FieldOffset(Offset = "0x58")]
	private SpinController _spinController;

	[Token(Token = "0x40012F4")]
	[FieldOffset(Offset = "0x60")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x40012F5")]
	[FieldOffset(Offset = "0x68")]
	private Reel[] _reels;

	[Token(Token = "0x60013FA")]
	[Address(RVA = "0x8D39CC", Offset = "0x8D39CC", VA = "0x8D39CC")]
	public TransformWildsHandler()
	{
	}

	[Token(Token = "0x60013FB")]
	[Address(RVA = "0x8D3A5C", Offset = "0x8D3A5C", VA = "0x8D3A5C")]
	private void Start()
	{
	}

	[Token(Token = "0x60013FC")]
	[Address(RVA = "0x8D3B4C", Offset = "0x8D3B4C", VA = "0x8D3B4C", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60013FD")]
	[Address(RVA = "0x8D3BE0", Offset = "0x8D3BE0", VA = "0x8D3BE0", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult evalResult)
	{
		return null;
	}

	[Token(Token = "0x60013FE")]
	[Address(RVA = "0x8D3C74", Offset = "0x8D3C74", VA = "0x8D3C74", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x60013FF")]
	[Address(RVA = "0x8D3CE8", Offset = "0x8D3CE8", VA = "0x8D3CE8")]
	private void LoopThroughOutcome(List<PopulationEntry> entries, Action<OutcomeCell, int, int> handleCell)
	{
	}

	[Token(Token = "0x6001400")]
	[Address(RVA = "0x8D3E50", Offset = "0x8D3E50", VA = "0x8D3E50")]
	private void IsWild(OutcomeCell cell, int reelIndex, int cellIndex)
	{
	}

	[Token(Token = "0x6001401")]
	[Address(RVA = "0x8D3EFC", Offset = "0x8D3EFC", VA = "0x8D3EFC")]
	private void ReplaceToWildIfNeeded(OutcomeCell cell, int reelIndex, int cellIndex)
	{
	}

	[Token(Token = "0x6001402")]
	[Address(RVA = "0x8D3FE8", Offset = "0x8D3FE8", VA = "0x8D3FE8")]
	private void RestoreOriginalSymbolIfNeeded(OutcomeCell cell, int reelIndex, int cellIndex)
	{
	}

	[Token(Token = "0x6001403")]
	[Address(RVA = "0x8D4084", Offset = "0x8D4084", VA = "0x8D4084")]
	private void AnimateSymbolToWild(OutcomeCell cell)
	{
	}

	[Token(Token = "0x6001404")]
	[Address(RVA = "0x8D427C", Offset = "0x8D427C", VA = "0x8D427C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
