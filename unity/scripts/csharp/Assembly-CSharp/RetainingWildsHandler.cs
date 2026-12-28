using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000341")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x834130", Offset = "0x834130")]
public class RetainingWildsHandler : MonoBehaviour, ICellPopulationOutcomeHandler, IEnterSectionHandler, ISpinHandler
{
	[Token(Token = "0x2000C98")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x834310", Offset = "0x834310")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003ED9")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x4003EDA")]
		[FieldOffset(Offset = "0x18")]
		internal List<int> _003CwildRocksIndexes_003E__0;

		[Token(Token = "0x4003EDB")]
		[FieldOffset(Offset = "0x20")]
		internal int _003CleftHalfReelNumber_003E__0;

		[Token(Token = "0x4003EDC")]
		[FieldOffset(Offset = "0x28")]
		internal string _003CpickSectionName_003E__1;

		[Token(Token = "0x4003EDD")]
		[FieldOffset(Offset = "0x30")]
		internal PickPaytableSection _003CnumberOfWildsPickSection_003E__1;

		[Token(Token = "0x4003EDE")]
		[FieldOffset(Offset = "0x38")]
		internal int _003CnumberOfWilds_003E__1;

		[Token(Token = "0x4003EDF")]
		[FieldOffset(Offset = "0x3C")]
		internal bool _003ChasVolcanoSymbol_003E__0;

		[Token(Token = "0x4003EE0")]
		[FieldOffset(Offset = "0x40")]
		internal RetainingWildsHandler _0024this;

		[Token(Token = "0x4003EE1")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4003EE2")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4003EE3")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000BB9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005326")]
			[Address(RVA = "0xA26624", Offset = "0xA26624", VA = "0xA26624", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BBA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005327")]
			[Address(RVA = "0xA2662C", Offset = "0xA2662C", VA = "0xA2662C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005324")]
		[Address(RVA = "0xA24EFC", Offset = "0xA24EFC", VA = "0xA24EFC")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005325")]
		[Address(RVA = "0xA2505C", Offset = "0xA2505C", VA = "0xA2505C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005328")]
		[Address(RVA = "0xA26634", Offset = "0xA26634", VA = "0xA26634", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005329")]
		[Address(RVA = "0xA26648", Offset = "0xA26648", VA = "0xA26648", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600532A")]
		[Address(RVA = "0xA266AC", Offset = "0xA266AC", VA = "0xA266AC")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x4001394")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _wildSymbolName;

	[Token(Token = "0x4001395")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _scatterSymbolName;

	[Token(Token = "0x4001396")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Animator _leftWildAnimator;

	[Token(Token = "0x4001397")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Transform _leftVfxSourcePosition;

	[Token(Token = "0x4001398")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Animator _rightWildAnimator;

	[Token(Token = "0x4001399")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Transform _rightVfxSourcePosition;

	[Token(Token = "0x400139A")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _hitAnimatorTriggerName;

	[Token(Token = "0x400139B")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private string _scatterWithWildSymbolName;

	[Token(Token = "0x400139C")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private string _volcanoSymbolName;

	[Token(Token = "0x400139D")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private string _volcanoWithWildSymbolName;

	[Token(Token = "0x400139E")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private int _volcanoSymbolReelIndex;

	[Token(Token = "0x400139F")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private string _reelPickSectionName;

	[Token(Token = "0x40013A0")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private string _numberOfReelsPickSectionName;

	[Token(Token = "0x40013A1")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private string _reelsTurningWildPickSectionName;

	[Token(Token = "0x40013A2")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private int _maxNumberOfWildsPerReelReserve;

	[Token(Token = "0x40013A3")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private VfxTrailsController _vfxTrailsController;

	[Token(Token = "0x40013A4")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private bool _isBaseGame;

	[Token(Token = "0x40013A6")]
	[FieldOffset(Offset = "0xA8")]
	private int[] _wildReserves;

	[Token(Token = "0x40013A7")]
	[FieldOffset(Offset = "0xB0")]
	private int _numberOfReels;

	[Token(Token = "0x40013A8")]
	[FieldOffset(Offset = "0xB8")]
	private SpinController _spinController;

	[Token(Token = "0x40013A9")]
	[FieldOffset(Offset = "0xC0")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x40013AA")]
	[FieldOffset(Offset = "0xC8")]
	private BetsController _betsController;

	[Token(Token = "0x40013AB")]
	[FieldOffset(Offset = "0xD0")]
	private bool _hasAnimatedLeftBallSource;

	[Token(Token = "0x40013AC")]
	[FieldOffset(Offset = "0xD1")]
	private bool _hasAnimatedRightBallSource;

	[Token(Token = "0x40013AD")]
	[FieldOffset(Offset = "0xD8")]
	private List<SimpleRoutine> _trailsVFXRoutines;

	[Token(Token = "0x40013AE")]
	[FieldOffset(Offset = "0xE0")]
	private WildReelVFXController _vfxController;

	[Token(Token = "0x40013AF")]
	[FieldOffset(Offset = "0xE8")]
	private string _currentSlotId;

	[Token(Token = "0x40013B0")]
	[FieldOffset(Offset = "0xF0")]
	private string _currentRetainingWildsSaveId;

	[Token(Token = "0x40013B1")]
	[FieldOffset(Offset = "0xF8")]
	private SerializedLavaRocksPositions _serializedLavaRocksPositions;

	[Token(Token = "0x40013B2")]
	[FieldOffset(Offset = "0x100")]
	private List<int> _wildRocksIndexes;

	[Token(Token = "0x17000233")]
	[field: Token(Token = "0x40013A5")]
	[field: FieldOffset(Offset = "0xA0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8342A4", Offset = "0x8342A4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8342A4", Offset = "0x8342A4")]
	public bool[] IsReelWildRocksReserveFull
	{
		[Token(Token = "0x600148F")]
		[Address(RVA = "0xA243B0", Offset = "0xA243B0", VA = "0xA243B0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8342E0", Offset = "0x8342E0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001490")]
		[Address(RVA = "0xA243B8", Offset = "0xA243B8", VA = "0xA243B8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8342F0", Offset = "0x8342F0")]
		private set
		{
		}
	}

	[Token(Token = "0x600148E")]
	[Address(RVA = "0xA24278", Offset = "0xA24278", VA = "0xA24278")]
	public RetainingWildsHandler()
	{
	}

	[Token(Token = "0x6001491")]
	[Address(RVA = "0xA243C0", Offset = "0xA243C0", VA = "0xA243C0")]
	private void Start()
	{
	}

	[Token(Token = "0x6001492")]
	[Address(RVA = "0xA24674", Offset = "0xA24674", VA = "0xA24674", Slot = "6")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6001493")]
	[Address(RVA = "0xA24868", Offset = "0xA24868", VA = "0xA24868")]
	private void OnBetChanged(long bet, BetDataPositioning positioning)
	{
	}

	[Token(Token = "0x6001494")]
	[Address(RVA = "0xA2486C", Offset = "0xA2486C", VA = "0xA2486C")]
	private void ResetAndSpawnSavedWildLavaRocks()
	{
	}

	[Token(Token = "0x6001495")]
	[Address(RVA = "0xA24A58", Offset = "0xA24A58", VA = "0xA24A58")]
	private void Destroy()
	{
	}

	[Token(Token = "0x6001496")]
	[Address(RVA = "0xA248D8", Offset = "0xA248D8", VA = "0xA248D8")]
	private void RemoveAllLavaRocksInBaseGame()
	{
	}

	[Token(Token = "0x6001497")]
	[Address(RVA = "0xA24684", Offset = "0xA24684", VA = "0xA24684")]
	private void RemoveAllLavaRocks()
	{
	}

	[Token(Token = "0x6001498")]
	[Address(RVA = "0xA24CC0", Offset = "0xA24CC0", VA = "0xA24CC0")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001499")]
	[Address(RVA = "0xA248E8", Offset = "0xA248E8", VA = "0xA248E8")]
	private void SpawnSavedWildLavaRocks()
	{
	}

	[Token(Token = "0x600149A")]
	[Address(RVA = "0xA24D1C", Offset = "0xA24D1C", VA = "0xA24D1C")]
	private List<int> GetSavedLavaRocksIndexes()
	{
		return null;
	}

	[Token(Token = "0x600149B")]
	[Address(RVA = "0xA24DD4", Offset = "0xA24DD4", VA = "0xA24DD4")]
	public void OnSlamStop()
	{
	}

	[Token(Token = "0x600149C")]
	[Address(RVA = "0xA24E70", Offset = "0xA24E70", VA = "0xA24E70", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x600149D")]
	[Address(RVA = "0xA24F04", Offset = "0xA24F04", VA = "0xA24F04")]
	private void SaveWildReserves()
	{
	}

	[Token(Token = "0x600149E")]
	[Address(RVA = "0xA25054", Offset = "0xA25054", VA = "0xA25054", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
