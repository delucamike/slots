using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000257")]
public class LockAndRespinHandler : MonoBehaviour, ICellPopulationOutcomeHandler, IStartSpinHandler, IStopSpinHandler, ISpinHandler
{
	[Serializable]
	[Token(Token = "0x2000258")]
	private class StringList
	{
		[Token(Token = "0x4000D5B")]
		[FieldOffset(Offset = "0x10")]
		public List<string> List;

		[Token(Token = "0x6000EB9")]
		[Address(RVA = "0x1932858", Offset = "0x1932858", VA = "0x1932858")]
		public StringList()
		{
		}
	}

	[Token(Token = "0x2000B76")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8292E8", Offset = "0x8292E8")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038DD")]
		[FieldOffset(Offset = "0x10")]
		internal bool _003CisMainSpin_003E__0;

		[Token(Token = "0x40038DE")]
		[FieldOffset(Offset = "0x18")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x40038DF")]
		[FieldOffset(Offset = "0x20")]
		internal LockAndRespinHandler _0024this;

		[Token(Token = "0x40038E0")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40038E1")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40038E2")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000A3F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DD0")]
			[Address(RVA = "0x1932164", Offset = "0x1932164", VA = "0x1932164", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A40")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DD1")]
			[Address(RVA = "0x193216C", Offset = "0x193216C", VA = "0x193216C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DCE")]
		[Address(RVA = "0x193095C", Offset = "0x193095C", VA = "0x193095C")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004DCF")]
		[Address(RVA = "0x1931F28", Offset = "0x1931F28", VA = "0x1931F28", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DD2")]
		[Address(RVA = "0x1932174", Offset = "0x1932174", VA = "0x1932174", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DD3")]
		[Address(RVA = "0x1932188", Offset = "0x1932188", VA = "0x1932188", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B77")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829348", Offset = "0x829348")]
	private sealed class _003CRespinUntilNoSymbolAdded_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038E3")]
		[FieldOffset(Offset = "0x10")]
		internal CellPopulationOutcome outcome;

		[Token(Token = "0x40038E4")]
		[FieldOffset(Offset = "0x18")]
		internal SpinOutcome _003CspinResults_003E__0;

		[Token(Token = "0x40038E5")]
		[FieldOffset(Offset = "0x20")]
		internal LockAndRespinHandler _0024this;

		[Token(Token = "0x40038E6")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40038E7")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40038E8")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000A41")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DD6")]
			[Address(RVA = "0x19327D0", Offset = "0x19327D0", VA = "0x19327D0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A42")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DD7")]
			[Address(RVA = "0x19327D8", Offset = "0x19327D8", VA = "0x19327D8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DD4")]
		[Address(RVA = "0x19309F0", Offset = "0x19309F0", VA = "0x19309F0")]
		[DebuggerHidden]
		public _003CRespinUntilNoSymbolAdded_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004DD5")]
		[Address(RVA = "0x19325C4", Offset = "0x19325C4", VA = "0x19325C4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DD8")]
		[Address(RVA = "0x19327E0", Offset = "0x19327E0", VA = "0x19327E0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DD9")]
		[Address(RVA = "0x19327F4", Offset = "0x19327F4", VA = "0x19327F4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B79")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8293B8", Offset = "0x8293B8")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038EA")]
		[FieldOffset(Offset = "0x10")]
		internal LockAndRespinHandler _0024this;

		[Token(Token = "0x40038EB")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40038EC")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40038ED")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000A43")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DDE")]
			[Address(RVA = "0x1932428", Offset = "0x1932428", VA = "0x1932428", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A44")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DDF")]
			[Address(RVA = "0x1932430", Offset = "0x1932430", VA = "0x1932430", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DDC")]
		[Address(RVA = "0x1931B2C", Offset = "0x1931B2C", VA = "0x1931B2C")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004DDD")]
		[Address(RVA = "0x19321EC", Offset = "0x19321EC", VA = "0x19321EC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DE0")]
		[Address(RVA = "0x1932438", Offset = "0x1932438", VA = "0x1932438", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DE1")]
		[Address(RVA = "0x193243C", Offset = "0x193243C", VA = "0x193243C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B7A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829418", Offset = "0x829418")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038EE")]
		[FieldOffset(Offset = "0x10")]
		internal LockAndRespinHandler _0024this;

		[Token(Token = "0x40038EF")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40038F0")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40038F1")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000A45")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DE4")]
			[Address(RVA = "0x193254C", Offset = "0x193254C", VA = "0x193254C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A46")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DE5")]
			[Address(RVA = "0x1932554", Offset = "0x1932554", VA = "0x1932554", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DE2")]
		[Address(RVA = "0x1931BA0", Offset = "0x1931BA0", VA = "0x1931BA0")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004DE3")]
		[Address(RVA = "0x19324A0", Offset = "0x19324A0", VA = "0x19324A0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DE6")]
		[Address(RVA = "0x193255C", Offset = "0x193255C", VA = "0x193255C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DE7")]
		[Address(RVA = "0x1932560", Offset = "0x1932560", VA = "0x1932560", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000D4D")]
	[FieldOffset(Offset = "0x18")]
	private Stack<GameObject> _framePool;

	[Token(Token = "0x4000D4E")]
	[FieldOffset(Offset = "0x20")]
	public GameObject StickiedSymbolFramePrefab;

	[Token(Token = "0x4000D4F")]
	[FieldOffset(Offset = "0x28")]
	public UnityEvent OnFeatureActivated;

	[Token(Token = "0x4000D50")]
	[FieldOffset(Offset = "0x30")]
	public UnityEvent OnStickiedSymbol;

	[Token(Token = "0x4000D51")]
	[FieldOffset(Offset = "0x38")]
	public UnityEvent OnFeatureEnd;

	[Token(Token = "0x4000D52")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private List<StringList> _stackedSymbolsToWatchPerReel;

	[Token(Token = "0x4000D53")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private List<string> _symbolsThatAllowNewRespin;

	[Token(Token = "0x4000D54")]
	[FieldOffset(Offset = "0x50")]
	private SpinController _spinController;

	[Token(Token = "0x4000D55")]
	[FieldOffset(Offset = "0x58")]
	private List<CellReplacementData> _stickiedSymbols;

	[Token(Token = "0x4000D56")]
	[FieldOffset(Offset = "0x60")]
	private HashSet<CellReplacementData> _hasVisual;

	[Token(Token = "0x4000D57")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private Transform _stickiedRoot;

	[Token(Token = "0x4000D58")]
	[FieldOffset(Offset = "0x70")]
	private bool _isMainRunning;

	[Token(Token = "0x4000D59")]
	[FieldOffset(Offset = "0x78")]
	private CellPopulationOutcome _finalOutcome;

	[Token(Token = "0x4000D5A")]
	[FieldOffset(Offset = "0x80")]
	private int _cellCount;

	[Token(Token = "0x6000EAB")]
	[Address(RVA = "0x19307B8", Offset = "0x19307B8", VA = "0x19307B8")]
	public LockAndRespinHandler()
	{
	}

	[Token(Token = "0x6000EAC")]
	[Address(RVA = "0x1930828", Offset = "0x1930828", VA = "0x1930828")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000EAD")]
	[Address(RVA = "0x19308D0", Offset = "0x19308D0", VA = "0x19308D0", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000EAE")]
	[Address(RVA = "0x1930964", Offset = "0x1930964", VA = "0x1930964")]
	[DebuggerHidden]
	public IEnumerator RespinUntilNoSymbolAdded(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000EAF")]
	[Address(RVA = "0x19309F8", Offset = "0x19309F8", VA = "0x19309F8")]
	private bool IsFeatureTriggered(CellPopulationOutcome outcome)
	{
		return default;
	}

	[Token(Token = "0x6000EB0")]
	[Address(RVA = "0x1930CDC", Offset = "0x1930CDC", VA = "0x1930CDC")]
	private void ReplaceSymbols(CellPopulationOutcome outcome)
	{
	}

	[Token(Token = "0x6000EB1")]
	[Address(RVA = "0x1930EC4", Offset = "0x1930EC4", VA = "0x1930EC4")]
	private bool CheckForNewSymbols(CellPopulationOutcome outcome)
	{
		return default;
	}

	[Token(Token = "0x6000EB2")]
	[Address(RVA = "0x1931550", Offset = "0x1931550", VA = "0x1931550")]
	private GameObject UnpoolFrame()
	{
		return null;
	}

	[Token(Token = "0x6000EB3")]
	[Address(RVA = "0x1931638", Offset = "0x1931638", VA = "0x1931638")]
	private void PoolFrame(GameObject frame)
	{
	}

	[Token(Token = "0x6000EB4")]
	[Address(RVA = "0x19316EC", Offset = "0x19316EC", VA = "0x19316EC")]
	private void SpawnStickyVisual(CellReplacementData cc)
	{
	}

	[Token(Token = "0x6000EB5")]
	[Address(RVA = "0x1931AC0", Offset = "0x1931AC0", VA = "0x1931AC0", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000EB6")]
	[Address(RVA = "0x1931B34", Offset = "0x1931B34", VA = "0x1931B34", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000EB7")]
	[Address(RVA = "0x1931BA8", Offset = "0x1931BA8", VA = "0x1931BA8")]
	private void ClearStickiedVisuals()
	{
	}

	[Token(Token = "0x6000EB8")]
	[Address(RVA = "0x1931DC4", Offset = "0x1931DC4", VA = "0x1931DC4", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
