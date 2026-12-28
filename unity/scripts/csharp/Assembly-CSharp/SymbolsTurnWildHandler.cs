using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200031D")]
public class SymbolsTurnWildHandler : MonoBehaviour, IStartSpinHandler, ICellPopulationOutcomeHandler, IStopSpinHandler, IEnterSectionHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x2000C4E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83188C", Offset = "0x83188C")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D96")]
		[FieldOffset(Offset = "0x10")]
		internal List<Animator>.Enumerator _0024locvar0;

		[Token(Token = "0x4003D97")]
		[FieldOffset(Offset = "0x28")]
		internal Dictionary<string, List<Animator>>.KeyCollection.Enumerator _0024locvar1;

		[Token(Token = "0x4003D98")]
		[FieldOffset(Offset = "0x48")]
		internal List<SymbolsTurnWildController.WildSymbolSlot>.Enumerator _0024locvar3;

		[Token(Token = "0x4003D99")]
		[FieldOffset(Offset = "0x60")]
		internal SymbolsTurnWildHandler _0024this;

		[Token(Token = "0x4003D9A")]
		[FieldOffset(Offset = "0x68")]
		internal object _0024current;

		[Token(Token = "0x4003D9B")]
		[FieldOffset(Offset = "0x70")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D9C")]
		[FieldOffset(Offset = "0x74")]
		internal int _0024PC;

		[Token(Token = "0x17000B5B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051C5")]
			[Address(RVA = "0xA53478", Offset = "0xA53478", VA = "0xA53478", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B5C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051C6")]
			[Address(RVA = "0xA53480", Offset = "0xA53480", VA = "0xA53480", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60051C3")]
		[Address(RVA = "0xA523F8", Offset = "0xA523F8", VA = "0xA523F8")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60051C4")]
		[Address(RVA = "0xA52E80", Offset = "0xA52E80", VA = "0xA52E80", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051C7")]
		[Address(RVA = "0xA53488", Offset = "0xA53488", VA = "0xA53488", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051C8")]
		[Address(RVA = "0xA5349C", Offset = "0xA5349C", VA = "0xA5349C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C4F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8318EC", Offset = "0x8318EC")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D9D")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x4003D9E")]
		[FieldOffset(Offset = "0x18")]
		internal List<int>.Enumerator _0024locvar1;

		[Token(Token = "0x4003D9F")]
		[FieldOffset(Offset = "0x30")]
		internal SymbolsTurnWildHandler _0024this;

		[Token(Token = "0x4003DA0")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003DA1")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DA2")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000B5D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051CB")]
			[Address(RVA = "0xA52DF8", Offset = "0xA52DF8", VA = "0xA52DF8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B5E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051CC")]
			[Address(RVA = "0xA52E00", Offset = "0xA52E00", VA = "0xA52E00", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60051C9")]
		[Address(RVA = "0xA5248C", Offset = "0xA5248C", VA = "0xA5248C")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60051CA")]
		[Address(RVA = "0xA526A0", Offset = "0xA526A0", VA = "0xA526A0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051CD")]
		[Address(RVA = "0xA52E08", Offset = "0xA52E08", VA = "0xA52E08", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051CE")]
		[Address(RVA = "0xA52E1C", Offset = "0xA52E1C", VA = "0xA52E1C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83194C", Offset = "0x83194C")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DA3")]
		[FieldOffset(Offset = "0x10")]
		internal float _003CactivationDelay_003E__0;

		[Token(Token = "0x4003DA4")]
		[FieldOffset(Offset = "0x18")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003DA5")]
		[FieldOffset(Offset = "0x20")]
		internal List<PopulationEntry> _003CpopulationEntryList_003E__0;

		[Token(Token = "0x4003DA6")]
		[FieldOffset(Offset = "0x28")]
		internal bool _003ChasActivationSymbols_003E__0;

		[Token(Token = "0x4003DA7")]
		[FieldOffset(Offset = "0x30")]
		internal List<SymbolsTurnWildController.WildSymbolSlot>.Enumerator _0024locvar8;

		[Token(Token = "0x4003DA8")]
		[FieldOffset(Offset = "0x48")]
		internal float _003CwildFeedbackDelay_003E__1;

		[Token(Token = "0x4003DA9")]
		[FieldOffset(Offset = "0x50")]
		internal SymbolsTurnWildHandler _0024this;

		[Token(Token = "0x4003DAA")]
		[FieldOffset(Offset = "0x58")]
		internal object _0024current;

		[Token(Token = "0x4003DAB")]
		[FieldOffset(Offset = "0x60")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DAC")]
		[FieldOffset(Offset = "0x64")]
		internal int _0024PC;

		[Token(Token = "0x17000B5F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051D1")]
			[Address(RVA = "0xA5438C", Offset = "0xA5438C", VA = "0xA5438C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B60")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051D2")]
			[Address(RVA = "0xA54394", Offset = "0xA54394", VA = "0xA54394", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60051CF")]
		[Address(RVA = "0xA52520", Offset = "0xA52520", VA = "0xA52520")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60051D0")]
		[Address(RVA = "0xA53500", Offset = "0xA53500", VA = "0xA53500", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051D3")]
		[Address(RVA = "0xA5439C", Offset = "0xA5439C", VA = "0xA5439C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051D4")]
		[Address(RVA = "0xA543B0", Offset = "0xA543B0", VA = "0xA543B0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001239")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private SymbolsTurnWildController _symbolsController;

	[Token(Token = "0x400123A")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x8317A4", Offset = "0x8317A4")]
	[SerializeField]
	private List<string> _activationSymbols;

	[Token(Token = "0x400123B")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private List<int> _restrictedReels;

	[Token(Token = "0x400123C")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _activationAnimBoolName;

	[Token(Token = "0x400123D")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x831810", Offset = "0x831810")]
	[SerializeField]
	private List<int> _wildReels;

	[Token(Token = "0x400123E")]
	[FieldOffset(Offset = "0x40")]
	private Reel[] _reels;

	[Token(Token = "0x400123F")]
	[FieldOffset(Offset = "0x48")]
	private List<Animator> _activatedAnimators;

	[Token(Token = "0x4001240")]
	[FieldOffset(Offset = "0x50")]
	private Dictionary<string, string> _originalSymbolPerWild;

	[Token(Token = "0x4001241")]
	[FieldOffset(Offset = "0x58")]
	private Dictionary<string, List<Animator>> _affectedAnimatorsPerSymbol;

	[Token(Token = "0x4001242")]
	[FieldOffset(Offset = "0x60")]
	private Dictionary<string, SymbolsTurnWildController.WildSymbolData> _wildDataPerSymbol;

	[Token(Token = "0x4001243")]
	[FieldOffset(Offset = "0x68")]
	private List<SymbolsTurnWildController.WildSymbolSlot> _activatedSlots;

	[Token(Token = "0x4001244")]
	[FieldOffset(Offset = "0x70")]
	private Queue<SymbolsTurnWildController.WildSymbolSlot> _wildItemsQueue;

	[Token(Token = "0x4001245")]
	[FieldOffset(Offset = "0x78")]
	private HashSet<int> _activationSymbolsReelIndexes;

	[Token(Token = "0x4001246")]
	[FieldOffset(Offset = "0x80")]
	private HashSet<int> _wildSymbolsReelIndexes;

	[Token(Token = "0x4001247")]
	[FieldOffset(Offset = "0x88")]
	private bool _hasNewWildSymbol;

	[Token(Token = "0x4001248")]
	private const float kNewWildFeedbackDelay = 0.5f;

	[Token(Token = "0x4001249")]
	private const float kDefaultWildFeedbackDelay = 0.7f;

	[Token(Token = "0x400124A")]
	[FieldOffset(Offset = "0x90")]
	private SpinController _spinController;

	[Token(Token = "0x600133F")]
	[Address(RVA = "0xA51F9C", Offset = "0xA51F9C", VA = "0xA51F9C")]
	public SymbolsTurnWildHandler()
	{
	}

	[Token(Token = "0x6001340")]
	[Address(RVA = "0xA51FA4", Offset = "0xA51FA4", VA = "0xA51FA4")]
	private void Start()
	{
	}

	[Token(Token = "0x6001341")]
	[Address(RVA = "0xA52194", Offset = "0xA52194", VA = "0xA52194", Slot = "8")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6001342")]
	[Address(RVA = "0xA52384", Offset = "0xA52384", VA = "0xA52384", Slot = "9")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6001343")]
	[Address(RVA = "0xA5219C", Offset = "0xA5219C", VA = "0xA5219C")]
	private void ActivateHandler(bool shouldActivate)
	{
	}

	[Token(Token = "0x6001344")]
	[Address(RVA = "0xA5238C", Offset = "0xA5238C", VA = "0xA5238C", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6001345")]
	[Address(RVA = "0xA52400", Offset = "0xA52400", VA = "0xA52400", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001346")]
	[Address(RVA = "0xA52494", Offset = "0xA52494", VA = "0xA52494", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6001347")]
	[Address(RVA = "0xA52528", Offset = "0xA52528", VA = "0xA52528")]
	private void OnSymbolWillBecomeWildForNextTriggerHandler(SymbolsTurnWildController.WildSymbolSlot wildSymbolSlot)
	{
	}

	[Token(Token = "0x6001348")]
	[Address(RVA = "0xA52594", Offset = "0xA52594", VA = "0xA52594")]
	private void DequeueActivationData()
	{
	}

	[Token(Token = "0x6001349")]
	[Address(RVA = "0xA52698", Offset = "0xA52698", VA = "0xA52698", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
