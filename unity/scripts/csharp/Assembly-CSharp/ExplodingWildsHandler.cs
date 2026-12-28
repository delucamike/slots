using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200033E")]
public class ExplodingWildsHandler : MonoBehaviour, IStartSpinHandler, IEvaluationResultHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000C94")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833FA0", Offset = "0x833FA0")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003EC2")]
		[FieldOffset(Offset = "0x10")]
		internal List<WildBurstItem>.Enumerator _0024locvar0;

		[Token(Token = "0x4003EC3")]
		[FieldOffset(Offset = "0x28")]
		internal ExplodingWildsHandler _0024this;

		[Token(Token = "0x4003EC4")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003EC5")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003EC6")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000BB1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600530E")]
			[Address(RVA = "0x9FBBA4", Offset = "0x9FBBA4", VA = "0x9FBBA4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BB2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600530F")]
			[Address(RVA = "0x9FBBAC", Offset = "0x9FBBAC", VA = "0x9FBBAC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600530C")]
		[Address(RVA = "0x9FAB70", Offset = "0x9FAB70", VA = "0x9FAB70")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600530D")]
		[Address(RVA = "0x9FB910", Offset = "0x9FB910", VA = "0x9FB910", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005310")]
		[Address(RVA = "0x9FBBB4", Offset = "0x9FBBB4", VA = "0x9FBBB4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005311")]
		[Address(RVA = "0x9FBBC8", Offset = "0x9FBBC8", VA = "0x9FBBC8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C95")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834000", Offset = "0x834000")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003EC7")]
		[FieldOffset(Offset = "0x10")]
		internal EvaluationResult spinResult;

		[Token(Token = "0x4003EC8")]
		[FieldOffset(Offset = "0x18")]
		internal List<PopulationEntry>.Enumerator _0024locvar0;

		[Token(Token = "0x4003EC9")]
		[FieldOffset(Offset = "0x30")]
		internal ExplodingWildsHandler _0024this;

		[Token(Token = "0x4003ECA")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003ECB")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003ECC")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000BB3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005314")]
			[Address(RVA = "0x9FB888", Offset = "0x9FB888", VA = "0x9FB888", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BB4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005315")]
			[Address(RVA = "0x9FB890", Offset = "0x9FB890", VA = "0x9FB890", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005312")]
		[Address(RVA = "0x9FAC04", Offset = "0x9FAC04", VA = "0x9FAC04")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005313")]
		[Address(RVA = "0x9FB55C", Offset = "0x9FB55C", VA = "0x9FB55C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005316")]
		[Address(RVA = "0x9FB898", Offset = "0x9FB898", VA = "0x9FB898", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005317")]
		[Address(RVA = "0x9FB8AC", Offset = "0x9FB8AC", VA = "0x9FB8AC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C96")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834060", Offset = "0x834060")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003ECD")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003ECE")]
		[FieldOffset(Offset = "0x18")]
		internal List<PopulationEntry>.Enumerator _0024locvar0;

		[Token(Token = "0x4003ECF")]
		[FieldOffset(Offset = "0x30")]
		internal ExplodingWildsHandler _0024this;

		[Token(Token = "0x4003ED0")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003ED1")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003ED2")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000BB5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600531A")]
			[Address(RVA = "0x9FC488", Offset = "0x9FC488", VA = "0x9FC488", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BB6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600531B")]
			[Address(RVA = "0x9FC490", Offset = "0x9FC490", VA = "0x9FC490", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005318")]
		[Address(RVA = "0x9FAC98", Offset = "0x9FAC98", VA = "0x9FAC98")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005319")]
		[Address(RVA = "0x9FBC2C", Offset = "0x9FBC2C", VA = "0x9FBC2C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600531C")]
		[Address(RVA = "0x9FC498", Offset = "0x9FC498", VA = "0x9FC498", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600531D")]
		[Address(RVA = "0x9FC4AC", Offset = "0x9FC4AC", VA = "0x9FC4AC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001382")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _explodingSymbolName;

	[Token(Token = "0x4001383")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _bonusSymbolName;

	[Token(Token = "0x4001384")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _wildSymbolName;

	[Token(Token = "0x4001385")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _bonusWildSymbolName;

	[Token(Token = "0x4001386")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private ExplodingWildsController _uiController;

	[Token(Token = "0x4001387")]
	[FieldOffset(Offset = "0x40")]
	private Reel[] _reels;

	[Token(Token = "0x4001388")]
	[FieldOffset(Offset = "0x48")]
	private ReelsController _reelsController;

	[Token(Token = "0x4001389")]
	[FieldOffset(Offset = "0x50")]
	private SpinController _spinController;

	[Token(Token = "0x400138A")]
	[FieldOffset(Offset = "0x58")]
	private Dictionary<OutcomeCell, CellReplacementData> _replacementDataPerCell;

	[Token(Token = "0x400138B")]
	[FieldOffset(Offset = "0x60")]
	private List<CellReplacementData.CellCoordinates> _triggeringWilds;

	[Token(Token = "0x400138C")]
	[FieldOffset(Offset = "0x0")]
	private static List<WildBurstItem> _kActivatedWilds;

	[Token(Token = "0x400138D")]
	[FieldOffset(Offset = "0x68")]
	public UnityEvent OnExplodingWilds;

	[Token(Token = "0x6001471")]
	[Address(RVA = "0x9FA958", Offset = "0x9FA958", VA = "0x9FA958")]
	public ExplodingWildsHandler()
	{
	}

	[Token(Token = "0x6001472")]
	[Address(RVA = "0x9FA9E0", Offset = "0x9FA9E0", VA = "0x9FA9E0")]
	private void Start()
	{
	}

	[Token(Token = "0x6001473")]
	[Address(RVA = "0x9FAB04", Offset = "0x9FAB04", VA = "0x9FAB04", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6001474")]
	[Address(RVA = "0x9FAB78", Offset = "0x9FAB78", VA = "0x9FAB78", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6001475")]
	[Address(RVA = "0x9FAC0C", Offset = "0x9FAC0C", VA = "0x9FAC0C", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6001476")]
	[Address(RVA = "0x9FACA0", Offset = "0x9FACA0", VA = "0x9FACA0")]
	private List<Transform> GetNewWildsAfterExplosion(CellReplacementData.CellCoordinates explodingWildCoords, int maxRowIndex, int maxReelIndex)
	{
		return null;
	}

	[Token(Token = "0x6001477")]
	[Address(RVA = "0x9FAEC8", Offset = "0x9FAEC8", VA = "0x9FAEC8")]
	public void TriggerWildExplosion(CellPopulationOutcome outcome, Dictionary<OutcomeCell, CellReplacementData> replacementData)
	{
	}

	[Token(Token = "0x6001479")]
	[Address(RVA = "0x9FB554", Offset = "0x9FB554", VA = "0x9FB554", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
