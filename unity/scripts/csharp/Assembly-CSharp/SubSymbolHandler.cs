using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000311")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x830CE8", Offset = "0x830CE8")]
public class SubSymbolHandler : MonoBehaviour, IEnterSectionHandler, ICellPopulationOutcomeHandler, IEvaluationResultHandler, IStopSpinHandler, IExitSectionHandler, ISpinHandler
{
	[Serializable]
	[Token(Token = "0x2000312")]
	public class SymbolToScatterSymbol
	{
		[Token(Token = "0x4001200")]
		[FieldOffset(Offset = "0x10")]
		public string OriginalSymbolID;

		[Token(Token = "0x4001201")]
		[FieldOffset(Offset = "0x18")]
		public string ScatterSymbolID;

		[Token(Token = "0x6001303")]
		[Address(RVA = "0xA45144", Offset = "0xA45144", VA = "0xA45144")]
		public SymbolToScatterSymbol()
		{
		}
	}

	[Token(Token = "0x2000C3A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831078", Offset = "0x831078")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D50")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x4003D51")]
		[FieldOffset(Offset = "0x18")]
		internal SubSymbolHandler _0024this;

		[Token(Token = "0x4003D52")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003D53")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D54")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B45")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600516F")]
			[Address(RVA = "0xA4472C", Offset = "0xA4472C", VA = "0xA4472C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B46")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005170")]
			[Address(RVA = "0xA44734", Offset = "0xA44734", VA = "0xA44734", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600516D")]
		[Address(RVA = "0xA43548", Offset = "0xA43548", VA = "0xA43548")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600516E")]
		[Address(RVA = "0xA441DC", Offset = "0xA441DC", VA = "0xA441DC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005171")]
		[Address(RVA = "0xA4473C", Offset = "0xA4473C", VA = "0xA4473C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005172")]
		[Address(RVA = "0xA44750", Offset = "0xA44750", VA = "0xA44750", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C3B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8310D8", Offset = "0x8310D8")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D55")]
		[FieldOffset(Offset = "0x10")]
		internal SubSymbolHandler _0024this;

		[Token(Token = "0x4003D56")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003D57")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D58")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B47")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005175")]
			[Address(RVA = "0xA44CF4", Offset = "0xA44CF4", VA = "0xA44CF4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B48")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005176")]
			[Address(RVA = "0xA44CFC", Offset = "0xA44CFC", VA = "0xA44CFC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005173")]
		[Address(RVA = "0xA435BC", Offset = "0xA435BC", VA = "0xA435BC")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005174")]
		[Address(RVA = "0xA4485C", Offset = "0xA4485C", VA = "0xA4485C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005177")]
		[Address(RVA = "0xA44D04", Offset = "0xA44D04", VA = "0xA44D04", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005178")]
		[Address(RVA = "0xA44D08", Offset = "0xA44D08", VA = "0xA44D08", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C3C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831138", Offset = "0x831138")]
	private sealed class _003CActivateSubSymbolsOnReel_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000C41")]
		private sealed class _003CActivateSubSymbolsOnReel_003Ec__AnonStorey7
		{
			[Token(Token = "0x4003D6C")]
			[FieldOffset(Offset = "0x10")]
			internal OutcomeCell outcomeCell;

			[Token(Token = "0x4003D6D")]
			[FieldOffset(Offset = "0x18")]
			internal _003CActivateSubSymbolsOnReel_003Ec__Iterator2 _003C_003Ef__ref_00242;

			[Token(Token = "0x600518A")]
			[Address(RVA = "0xA44040", Offset = "0xA44040", VA = "0xA44040")]
			public _003CActivateSubSymbolsOnReel_003Ec__AnonStorey7()
			{
			}

			[Token(Token = "0x600518B")]
			[Address(RVA = "0xA44134", Offset = "0xA44134", VA = "0xA44134")]
			internal bool _003C_003Em__0(SymbolToScatterSymbol symbolMap)
			{
				return default;
			}
		}

		[Token(Token = "0x4003D59")]
		[FieldOffset(Offset = "0x10")]
		internal int reelIndex;

		[Token(Token = "0x4003D5A")]
		[FieldOffset(Offset = "0x18")]
		internal List<OutcomeCell>.Enumerator _0024locvar0;

		[Token(Token = "0x4003D5B")]
		[FieldOffset(Offset = "0x30")]
		internal CellController _003CcellController_003E__2;

		[Token(Token = "0x4003D5C")]
		[FieldOffset(Offset = "0x38")]
		internal SubSymbolAnimationHandler _003CsubSymbolAnimHandlerItem_003E__2;

		[Token(Token = "0x4003D5D")]
		[FieldOffset(Offset = "0x40")]
		internal SubSymbolHandler _0024this;

		[Token(Token = "0x4003D5E")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4003D5F")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D60")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x4003D61")]
		[FieldOffset(Offset = "0x58")]
		private _003CActivateSubSymbolsOnReel_003Ec__AnonStorey7 _0024locvar1;

		[Token(Token = "0x17000B49")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600517B")]
			[Address(RVA = "0xA44048", Offset = "0xA44048", VA = "0xA44048", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B4A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600517C")]
			[Address(RVA = "0xA44050", Offset = "0xA44050", VA = "0xA44050", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005179")]
		[Address(RVA = "0xA43650", Offset = "0xA43650", VA = "0xA43650")]
		[DebuggerHidden]
		public _003CActivateSubSymbolsOnReel_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x600517A")]
		[Address(RVA = "0xA43AA4", Offset = "0xA43AA4", VA = "0xA43AA4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600517D")]
		[Address(RVA = "0xA44058", Offset = "0xA44058", VA = "0xA44058", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600517E")]
		[Address(RVA = "0xA440D0", Offset = "0xA440D0", VA = "0xA440D0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C3D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831198", Offset = "0x831198")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D62")]
		[FieldOffset(Offset = "0x10")]
		internal SubSymbolHandler _0024this;

		[Token(Token = "0x4003D63")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003D64")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D65")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B4B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005181")]
			[Address(RVA = "0xA450CC", Offset = "0xA450CC", VA = "0xA450CC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B4C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005182")]
			[Address(RVA = "0xA450D4", Offset = "0xA450D4", VA = "0xA450D4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600517F")]
		[Address(RVA = "0xA436C4", Offset = "0xA436C4", VA = "0xA436C4")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6005180")]
		[Address(RVA = "0xA44E60", Offset = "0xA44E60", VA = "0xA44E60", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005183")]
		[Address(RVA = "0xA450DC", Offset = "0xA450DC", VA = "0xA450DC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005184")]
		[Address(RVA = "0xA450E0", Offset = "0xA450E0", VA = "0xA450E0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40011EE")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string[] _pickSectionPerReel;

	[Token(Token = "0x40011EF")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private List<string> _ignoredSymbols;

	[Token(Token = "0x40011F0")]
	[FieldOffset(Offset = "0x28")]
	[ReadOnly]
	[SerializeField]
	private string _validPickName;

	[Token(Token = "0x40011F1")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private List<SymbolToScatterSymbol> _symbolToScatterSymbolMap;

	[Token(Token = "0x40011F9")]
	[FieldOffset(Offset = "0x40")]
	private SpinController _spinController;

	[Token(Token = "0x40011FA")]
	[FieldOffset(Offset = "0x48")]
	private List<SubSymbolAnimationHandler> _activatedSymbolsList;

	[Token(Token = "0x40011FB")]
	[FieldOffset(Offset = "0x50")]
	private Reel[] _reels;

	[Token(Token = "0x40011FC")]
	[FieldOffset(Offset = "0x58")]
	private CellPopulationOutcome _cellPopulationOutcome;

	[Token(Token = "0x40011FD")]
	[FieldOffset(Offset = "0x60")]
	private Dictionary<int, KeyValuePair<int, string>> _originalStopIds;

	[Token(Token = "0x40011FE")]
	[FieldOffset(Offset = "0x68")]
	private List<int> _ReelsToAddFakeSubSymbol;

	[Token(Token = "0x40011FF")]
	[FieldOffset(Offset = "0x70")]
	private Dictionary<CellController, SubSymbolAnimationHandler> _subSymbolPerCell;

	[Token(Token = "0x1700020A")]
	[field: Token(Token = "0x40011F2")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830DB4", Offset = "0x830DB4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x830DB4", Offset = "0x830DB4")]
	public bool IsAnyBonusGameCheatActivated
	{
		[Token(Token = "0x60012EB")]
		[Address(RVA = "0xA43104", Offset = "0xA43104", VA = "0xA43104")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830F58", Offset = "0x830F58")]
		get
		{
			return default;
		}
		[Token(Token = "0x60012EC")]
		[Address(RVA = "0xA4310C", Offset = "0xA4310C", VA = "0xA4310C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830F68", Offset = "0x830F68")]
		private set
		{
		}
	}

	[Token(Token = "0x1700020B")]
	[field: Token(Token = "0x40011F3")]
	[field: FieldOffset(Offset = "0x39")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830DF0", Offset = "0x830DF0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x830DF0", Offset = "0x830DF0")]
	public bool IsBigWinCheatActivated
	{
		[Token(Token = "0x60012ED")]
		[Address(RVA = "0xA43118", Offset = "0xA43118", VA = "0xA43118")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830F78", Offset = "0x830F78")]
		get
		{
			return default;
		}
		[Token(Token = "0x60012EE")]
		[Address(RVA = "0xA43120", Offset = "0xA43120", VA = "0xA43120")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830F88", Offset = "0x830F88")]
		private set
		{
		}
	}

	[Token(Token = "0x1700020C")]
	[field: Token(Token = "0x40011F4")]
	[field: FieldOffset(Offset = "0x3A")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830E2C", Offset = "0x830E2C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x830E2C", Offset = "0x830E2C")]
	public bool IsPayDayCheatActivated
	{
		[Token(Token = "0x60012EF")]
		[Address(RVA = "0xA4312C", Offset = "0xA4312C", VA = "0xA4312C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830F98", Offset = "0x830F98")]
		get
		{
			return default;
		}
		[Token(Token = "0x60012F0")]
		[Address(RVA = "0xA43134", Offset = "0xA43134", VA = "0xA43134")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830FA8", Offset = "0x830FA8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700020D")]
	[field: Token(Token = "0x40011F5")]
	[field: FieldOffset(Offset = "0x3B")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830E68", Offset = "0x830E68")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x830E68", Offset = "0x830E68")]
	public bool IsWildReelsCheatActivated
	{
		[Token(Token = "0x60012F1")]
		[Address(RVA = "0xA43140", Offset = "0xA43140", VA = "0xA43140")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830FB8", Offset = "0x830FB8")]
		get
		{
			return default;
		}
		[Token(Token = "0x60012F2")]
		[Address(RVA = "0xA43148", Offset = "0xA43148", VA = "0xA43148")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830FC8", Offset = "0x830FC8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700020E")]
	[field: Token(Token = "0x40011F6")]
	[field: FieldOffset(Offset = "0x3C")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830EA4", Offset = "0x830EA4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x830EA4", Offset = "0x830EA4")]
	public bool IsWildDoubleReelsCheatActivated
	{
		[Token(Token = "0x60012F3")]
		[Address(RVA = "0xA43154", Offset = "0xA43154", VA = "0xA43154")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830FD8", Offset = "0x830FD8")]
		get
		{
			return default;
		}
		[Token(Token = "0x60012F4")]
		[Address(RVA = "0xA4315C", Offset = "0xA4315C", VA = "0xA4315C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830FE8", Offset = "0x830FE8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700020F")]
	[field: Token(Token = "0x40011F7")]
	[field: FieldOffset(Offset = "0x3D")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830EE0", Offset = "0x830EE0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x830EE0", Offset = "0x830EE0")]
	public bool IsFreeSpinsCheatActivated
	{
		[Token(Token = "0x60012F5")]
		[Address(RVA = "0xA43168", Offset = "0xA43168", VA = "0xA43168")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830FF8", Offset = "0x830FF8")]
		get
		{
			return default;
		}
		[Token(Token = "0x60012F6")]
		[Address(RVA = "0xA43170", Offset = "0xA43170", VA = "0xA43170")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831008", Offset = "0x831008")]
		private set
		{
		}
	}

	[Token(Token = "0x17000210")]
	[field: Token(Token = "0x40011F8")]
	[field: FieldOffset(Offset = "0x3E")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830F1C", Offset = "0x830F1C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x830F1C", Offset = "0x830F1C")]
	public bool IsFreeSpinsMultiplierCheatActivated
	{
		[Token(Token = "0x60012F7")]
		[Address(RVA = "0xA4317C", Offset = "0xA4317C", VA = "0xA4317C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831018", Offset = "0x831018")]
		get
		{
			return default;
		}
		[Token(Token = "0x60012F8")]
		[Address(RVA = "0xA43184", Offset = "0xA43184", VA = "0xA43184")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831028", Offset = "0x831028")]
		private set
		{
		}
	}

	[Token(Token = "0x60012EA")]
	[Address(RVA = "0xA430AC", Offset = "0xA430AC", VA = "0xA430AC")]
	public SubSymbolHandler()
	{
	}

	[Token(Token = "0x60012F9")]
	[Address(RVA = "0xA43190", Offset = "0xA43190", VA = "0xA43190")]
	private void Awake()
	{
	}

	[Token(Token = "0x60012FA")]
	[Address(RVA = "0xA43288", Offset = "0xA43288", VA = "0xA43288", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x60012FB")]
	[Address(RVA = "0xA434BC", Offset = "0xA434BC", VA = "0xA434BC", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x60012FC")]
	[Address(RVA = "0xA43550", Offset = "0xA43550", VA = "0xA43550", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult evalResult)
	{
		return null;
	}

	[Token(Token = "0x60012FD")]
	[Address(RVA = "0xA435C4", Offset = "0xA435C4", VA = "0xA435C4")]
	[DebuggerHidden]
	private IEnumerator ActivateSubSymbolsOnReel(int reelIndex)
	{
		return null;
	}

	[Token(Token = "0x60012FE")]
	[Address(RVA = "0xA43658", Offset = "0xA43658", VA = "0xA43658", Slot = "8")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x60012FF")]
	[Address(RVA = "0xA436CC", Offset = "0xA436CC", VA = "0xA436CC")]
	private void OnReelStopHandler(int reelIndex)
	{
	}

	[Token(Token = "0x6001300")]
	[Address(RVA = "0xA4375C", Offset = "0xA4375C", VA = "0xA4375C")]
	private void OnCellSwapOutHandler(CellController cell)
	{
	}

	[Token(Token = "0x6001301")]
	[Address(RVA = "0xA438C8", Offset = "0xA438C8", VA = "0xA438C8", Slot = "9")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6001302")]
	[Address(RVA = "0xA43A9C", Offset = "0xA43A9C", VA = "0xA43A9C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
