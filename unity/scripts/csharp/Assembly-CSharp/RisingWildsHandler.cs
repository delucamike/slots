using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000343")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x8343E0", Offset = "0x8343E0")]
public abstract class RisingWildsHandler : MonoBehaviour, IEnterSectionHandler, IExitSectionHandler, IStartSpinHandler, ICellPopulationOutcomeHandler, IEvaluationResultHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000C9E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834514", Offset = "0x834514")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003EE9")]
		[FieldOffset(Offset = "0x10")]
		internal List<WildBurstItem>.Enumerator _0024locvar0;

		[Token(Token = "0x4003EEA")]
		[FieldOffset(Offset = "0x28")]
		internal RisingWildsHandler _0024this;

		[Token(Token = "0x4003EEB")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003EEC")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003EED")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x4003EEE")]
		[FieldOffset(Offset = "0x0")]
		private static Predicate<CellReplacementData.CellCoordinates> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000BBB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005337")]
			[Address(RVA = "0xA31584", Offset = "0xA31584", VA = "0xA31584", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BBC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005338")]
			[Address(RVA = "0xA3158C", Offset = "0xA3158C", VA = "0xA3158C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005335")]
		[Address(RVA = "0xA2F7B8", Offset = "0xA2F7B8", VA = "0xA2F7B8")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005336")]
		[Address(RVA = "0xA31008", Offset = "0xA31008", VA = "0xA31008", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005339")]
		[Address(RVA = "0xA31594", Offset = "0xA31594", VA = "0xA31594", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600533A")]
		[Address(RVA = "0xA315A8", Offset = "0xA315A8", VA = "0xA315A8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600533B")]
		[Address(RVA = "0xA3160C", Offset = "0xA3160C", VA = "0xA3160C")]
		private static bool _003C_003Em__0(CellReplacementData.CellCoordinates x)
		{
			return default;
		}
	}

	[Token(Token = "0x2000C9F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834574", Offset = "0x834574")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003EEF")]
		[FieldOffset(Offset = "0x10")]
		internal List<CellReplacementData.CellCoordinates>.Enumerator _0024locvar0;

		[Token(Token = "0x4003EF0")]
		[FieldOffset(Offset = "0x28")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x4003EF1")]
		[FieldOffset(Offset = "0x30")]
		internal RisingWildsHandler _0024this;

		[Token(Token = "0x4003EF2")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003EF3")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003EF4")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000BBD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600533E")]
			[Address(RVA = "0xA30B68", Offset = "0xA30B68", VA = "0xA30B68", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BBE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600533F")]
			[Address(RVA = "0xA30B70", Offset = "0xA30B70", VA = "0xA30B70", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600533C")]
		[Address(RVA = "0xA2F84C", Offset = "0xA2F84C", VA = "0xA2F84C")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600533D")]
		[Address(RVA = "0xA30824", Offset = "0xA30824", VA = "0xA30824", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005340")]
		[Address(RVA = "0xA30B78", Offset = "0xA30B78", VA = "0xA30B78", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005341")]
		[Address(RVA = "0xA30B8C", Offset = "0xA30B8C", VA = "0xA30B8C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CA0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8345D4", Offset = "0x8345D4")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003EF5")]
		[FieldOffset(Offset = "0x10")]
		internal EvaluationResult spinResult;

		[Token(Token = "0x4003EF6")]
		[FieldOffset(Offset = "0x18")]
		internal List<PopulationEntry>.Enumerator _0024locvar0;

		[Token(Token = "0x4003EF7")]
		[FieldOffset(Offset = "0x30")]
		internal RisingWildsHandler _0024this;

		[Token(Token = "0x4003EF8")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003EF9")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003EFA")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000BBF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005344")]
			[Address(RVA = "0xA30F80", Offset = "0xA30F80", VA = "0xA30F80", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BC0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005345")]
			[Address(RVA = "0xA30F88", Offset = "0xA30F88", VA = "0xA30F88", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005342")]
		[Address(RVA = "0xA2F8E0", Offset = "0xA2F8E0", VA = "0xA2F8E0")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005343")]
		[Address(RVA = "0xA30BF0", Offset = "0xA30BF0", VA = "0xA30BF0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005346")]
		[Address(RVA = "0xA30F90", Offset = "0xA30F90", VA = "0xA30F90", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005347")]
		[Address(RVA = "0xA30FA4", Offset = "0xA30FA4", VA = "0xA30FA4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CA1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834634", Offset = "0x834634")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003EFB")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003EFC")]
		[FieldOffset(Offset = "0x18")]
		internal List<PopulationEntry>.Enumerator _0024locvar0;

		[Token(Token = "0x4003EFD")]
		[FieldOffset(Offset = "0x30")]
		internal RisingWildsHandler _0024this;

		[Token(Token = "0x4003EFE")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003EFF")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F00")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000BC1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600534A")]
			[Address(RVA = "0xA31BC4", Offset = "0xA31BC4", VA = "0xA31BC4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BC2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600534B")]
			[Address(RVA = "0xA31BCC", Offset = "0xA31BCC", VA = "0xA31BCC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005348")]
		[Address(RVA = "0xA2F974", Offset = "0xA2F974", VA = "0xA2F974")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6005349")]
		[Address(RVA = "0xA3163C", Offset = "0xA3163C", VA = "0xA3163C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600534C")]
		[Address(RVA = "0xA31BD4", Offset = "0xA31BD4", VA = "0xA31BD4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600534D")]
		[Address(RVA = "0xA31BE8", Offset = "0xA31BE8", VA = "0xA31BE8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40013B8")]
	private const string _kValidation = "Yes";

	[Token(Token = "0x40013B9")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _risingWildsPickPaytableSectionName;

	[Token(Token = "0x40013BA")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _extraRisingWildsPickPaytableSectionName;

	[Token(Token = "0x40013BB")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _extraRisingWildsPositionSectionName;

	[Token(Token = "0x40013BC")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private int _minimumExtraBubblesInPickPaytable;

	[Token(Token = "0x40013BD")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private int _maximumAvailableCells;

	[Token(Token = "0x40013BE")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _bonusSymbolName;

	[Token(Token = "0x40013BF")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _wildSymbolName;

	[Token(Token = "0x40013C0")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _bonusWildSymbolName;

	[Token(Token = "0x40013C1")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	protected RisingWildsController _risingWildsController;

	[Token(Token = "0x40013C2")]
	[FieldOffset(Offset = "0x58")]
	protected Reel[] _reels;

	[Token(Token = "0x40013C3")]
	[FieldOffset(Offset = "0x60")]
	protected SlotMachine _slotMachine;

	[Token(Token = "0x40013C4")]
	[FieldOffset(Offset = "0x68")]
	protected SpinController _spinController;

	[Token(Token = "0x40013C5")]
	[FieldOffset(Offset = "0x70")]
	protected MultiSpinControllerHandler _multiSpinController;

	[Token(Token = "0x40013C6")]
	[FieldOffset(Offset = "0x78")]
	protected Dictionary<OutcomeCell, CellReplacementData> _replacementDataPerCell;

	[Token(Token = "0x40013C7")]
	[FieldOffset(Offset = "0x80")]
	private PickPaytableSection[] _pickPaytableSections;

	[Token(Token = "0x40013C8")]
	[FieldOffset(Offset = "0x88")]
	private ExplodingWildsHandler _explodingWildsHandler;

	[Token(Token = "0x40013C9")]
	[FieldOffset(Offset = "0x90")]
	private List<CellReplacementData.CellCoordinates> _wildsPositions;

	[Token(Token = "0x40013CA")]
	[FieldOffset(Offset = "0x98")]
	private List<uint> _alreadyPickedExtraBubbles;

	[Token(Token = "0x40013CB")]
	[FieldOffset(Offset = "0x0")]
	private static List<WildBurstItem> _sActivatedWilds;

	[Token(Token = "0x60014AB")]
	[Address(RVA = "0xA2F004", Offset = "0xA2F004", VA = "0xA2F004")]
	protected RisingWildsHandler()
	{
	}

	[Token(Token = "0x60014AC")]
	[Address(RVA = "0xA2F0B4", Offset = "0xA2F0B4", VA = "0xA2F0B4", Slot = "11")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x60014AD")]
	[Address(RVA = "0xA2F1E4", Offset = "0xA2F1E4", VA = "0xA2F1E4", Slot = "12")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x60014AE")]
	[Address(RVA = "0xA2F1E8", Offset = "0xA2F1E8", VA = "0xA2F1E8", Slot = "13")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x60014AF")]
	protected abstract List<CellReplacementData.CellCoordinates> GetSavedWilds();

	[Token(Token = "0x60014B0")]
	[Address(RVA = "0xA2F268", Offset = "0xA2F268", VA = "0xA2F268")]
	private void SaveWildsPositions()
	{
	}

	[Token(Token = "0x60014B1")]
	protected abstract void OnSaveWildsPositions(List<CellReplacementData.CellCoordinates> wildsPositions);

	[Token(Token = "0x60014B2")]
	[Address(RVA = "0xA2F27C", Offset = "0xA2F27C", VA = "0xA2F27C")]
	private void InitializePickPaytableSections()
	{
	}

	[Token(Token = "0x60014B3")]
	[Address(RVA = "0xA2F444", Offset = "0xA2F444", VA = "0xA2F444", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x60014B4")]
	[Address(RVA = "0xA2F5E0", Offset = "0xA2F5E0", VA = "0xA2F5E0", Slot = "16")]
	protected virtual void OnSectionEntered()
	{
	}

	[Token(Token = "0x60014B5")]
	[Address(RVA = "0xA2F5E4", Offset = "0xA2F5E4", VA = "0xA2F5E4", Slot = "6")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x60014B6")]
	[Address(RVA = "0xA2F6A4", Offset = "0xA2F6A4", VA = "0xA2F6A4", Slot = "17")]
	protected virtual void OnSectionExited()
	{
	}

	[Token(Token = "0x60014B7")]
	[Address(RVA = "0xA2F6A8", Offset = "0xA2F6A8", VA = "0xA2F6A8")]
	private void Clear()
	{
	}

	[Token(Token = "0x60014B8")]
	[Address(RVA = "0xA2F74C", Offset = "0xA2F74C", VA = "0xA2F74C", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x60014B9")]
	[Address(RVA = "0xA2F7C0", Offset = "0xA2F7C0", VA = "0xA2F7C0", Slot = "8")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60014BA")]
	[Address(RVA = "0xA2F854", Offset = "0xA2F854", VA = "0xA2F854", Slot = "9")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x60014BB")]
	[Address(RVA = "0xA2F8E8", Offset = "0xA2F8E8", VA = "0xA2F8E8", Slot = "10")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x60014BC")]
	[Address(RVA = "0xA2F97C", Offset = "0xA2F97C", VA = "0xA2F97C")]
	private void TurnSymbolToRisingWild(OutcomeCell outcomeCell)
	{
	}

	[Token(Token = "0x60014BD")]
	[Address(RVA = "0xA2FB3C", Offset = "0xA2FB3C", VA = "0xA2FB3C")]
	private void AddBubblesInLastRow(CellPopulationOutcome outcome)
	{
	}

	[Token(Token = "0x60014BE")]
	[Address(RVA = "0xA2FE0C", Offset = "0xA2FE0C", VA = "0xA2FE0C")]
	private void AddExtraBubbles(CellPopulationOutcome outcome)
	{
	}

	[Token(Token = "0x60014BF")]
	[Address(RVA = "0xA304BC", Offset = "0xA304BC", VA = "0xA304BC")]
	private void GetAvailableCells(ref CellReplacementData.CellCoordinates[] availableCells)
	{
	}

	[Token(Token = "0x60014C1")]
	[Address(RVA = "0xA307B0", Offset = "0xA307B0", VA = "0xA307B0", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
