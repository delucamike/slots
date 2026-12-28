using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200025C")]
public class LockingStackedSymbolReels : MonoBehaviour, IEnterSectionHandler, IStartSpinHandler, IStopSpinHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x2000B7D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8296B4", Offset = "0x8296B4")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038FA")]
		[FieldOffset(Offset = "0x10")]
		internal LockingStackedSymbolReels _0024this;

		[Token(Token = "0x40038FB")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40038FC")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40038FD")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000A4B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DF6")]
			[Address(RVA = "0x1934A70", Offset = "0x1934A70", VA = "0x1934A70", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A4C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DF7")]
			[Address(RVA = "0x1934A78", Offset = "0x1934A78", VA = "0x1934A78", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DF4")]
		[Address(RVA = "0x19346E4", Offset = "0x19346E4", VA = "0x19346E4")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004DF5")]
		[Address(RVA = "0x19348CC", Offset = "0x19348CC", VA = "0x19348CC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DF8")]
		[Address(RVA = "0x1934A80", Offset = "0x1934A80", VA = "0x1934A80", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DF9")]
		[Address(RVA = "0x1934A84", Offset = "0x1934A84", VA = "0x1934A84", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B7E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829714", Offset = "0x829714")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038FE")]
		[FieldOffset(Offset = "0x10")]
		internal bool _003ChasNewLockedReel_003E__0;

		[Token(Token = "0x40038FF")]
		[FieldOffset(Offset = "0x18")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003900")]
		[FieldOffset(Offset = "0x20")]
		internal List<PopulationEntry> _003Creels_003E__0;

		[Token(Token = "0x4003901")]
		[FieldOffset(Offset = "0x28")]
		internal int[] _0024locvar0;

		[Token(Token = "0x4003902")]
		[FieldOffset(Offset = "0x30")]
		internal int _0024locvar1;

		[Token(Token = "0x4003903")]
		[FieldOffset(Offset = "0x34")]
		internal int _003ClockedReelIndex_003E__1;

		[Token(Token = "0x4003904")]
		[FieldOffset(Offset = "0x38")]
		internal bool _003CcontainsOnlyStackedSymbol_003E__2;

		[Token(Token = "0x4003905")]
		[FieldOffset(Offset = "0x40")]
		internal List<OutcomeCell>.Enumerator _0024locvar2;

		[Token(Token = "0x4003906")]
		[FieldOffset(Offset = "0x58")]
		internal List<int> _003CnotLockedReels_003E__3;

		[Token(Token = "0x4003907")]
		[FieldOffset(Offset = "0x60")]
		internal LockingStackedSymbolReels _0024this;

		[Token(Token = "0x4003908")]
		[FieldOffset(Offset = "0x68")]
		internal object _0024current;

		[Token(Token = "0x4003909")]
		[FieldOffset(Offset = "0x70")]
		internal bool _0024disposing;

		[Token(Token = "0x400390A")]
		[FieldOffset(Offset = "0x74")]
		internal int _0024PC;

		[Token(Token = "0x17000A4D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DFC")]
			[Address(RVA = "0x193529C", Offset = "0x193529C", VA = "0x193529C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A4E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DFD")]
			[Address(RVA = "0x19352A4", Offset = "0x19352A4", VA = "0x19352A4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DFA")]
		[Address(RVA = "0x1934778", Offset = "0x1934778", VA = "0x1934778")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004DFB")]
		[Address(RVA = "0x1934AE8", Offset = "0x1934AE8", VA = "0x1934AE8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DFE")]
		[Address(RVA = "0x19352AC", Offset = "0x19352AC", VA = "0x19352AC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DFF")]
		[Address(RVA = "0x19352C0", Offset = "0x19352C0", VA = "0x19352C0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B7F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829774", Offset = "0x829774")]
	private sealed class _003CStartStackedSymbolsAnimationSequence_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400390B")]
		[FieldOffset(Offset = "0x10")]
		internal int reelIdx;

		[Token(Token = "0x400390C")]
		[FieldOffset(Offset = "0x18")]
		internal LockingStackedSymbolReels _0024this;

		[Token(Token = "0x400390D")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400390E")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400390F")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A4F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E02")]
			[Address(RVA = "0x19354EC", Offset = "0x19354EC", VA = "0x19354EC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A50")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E03")]
			[Address(RVA = "0x19354F4", Offset = "0x19354F4", VA = "0x19354F4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E00")]
		[Address(RVA = "0x193480C", Offset = "0x193480C", VA = "0x193480C")]
		[DebuggerHidden]
		public _003CStartStackedSymbolsAnimationSequence_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004E01")]
		[Address(RVA = "0x1935324", Offset = "0x1935324", VA = "0x1935324", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E04")]
		[Address(RVA = "0x19354FC", Offset = "0x19354FC", VA = "0x19354FC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E05")]
		[Address(RVA = "0x1935510", Offset = "0x1935510", VA = "0x1935510", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000D66")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _stackedSymbol;

	[Token(Token = "0x4000D67")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private int[] _lockedReelsIndices;

	[Token(Token = "0x4000D68")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x8295D4", Offset = "0x8295D4")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x8295D4", Offset = "0x8295D4")]
	[SerializeField]
	private SequencedVFXController _vfxController;

	[Token(Token = "0x4000D69")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private TallSymbolOnReelController _tallSymbolController;

	[Token(Token = "0x4000D6A")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float _delayBetweenStackedSymbolsAnimation;

	[Token(Token = "0x4000D6B")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float _delayBeforeActivatingNonLockedReelsVFX;

	[Token(Token = "0x4000D6C")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float _delayAfterActivatingNonLockedReelsVFX;

	[Token(Token = "0x4000D6D")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private bool _clearLockedReelsOnExitSection;

	[Token(Token = "0x4000D6E")]
	[FieldOffset(Offset = "0x48")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000D6F")]
	[FieldOffset(Offset = "0x50")]
	private SpinController _spinController;

	[Token(Token = "0x4000D70")]
	[FieldOffset(Offset = "0x58")]
	private LockedReelsHandler _lockedReelsHandler;

	[Token(Token = "0x4000D71")]
	[FieldOffset(Offset = "0x60")]
	private bool _resetLockedReels;

	[Token(Token = "0x4000D72")]
	[FieldOffset(Offset = "0x68")]
	private List<int> _lockedReels;

	[Token(Token = "0x4000D73")]
	[FieldOffset(Offset = "0x70")]
	private List<SimpleRoutine> _animationRoutines;

	[Token(Token = "0x6000ECB")]
	[Address(RVA = "0x193410C", Offset = "0x193410C", VA = "0x193410C")]
	public LockingStackedSymbolReels()
	{
	}

	[Token(Token = "0x6000ECC")]
	[Address(RVA = "0x19341CC", Offset = "0x19341CC", VA = "0x19341CC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000ECD")]
	[Address(RVA = "0x1934254", Offset = "0x1934254", VA = "0x1934254", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000ECE")]
	[Address(RVA = "0x19344B4", Offset = "0x19344B4", VA = "0x19344B4", Slot = "8")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6000ECF")]
	[Address(RVA = "0x1934678", Offset = "0x1934678", VA = "0x1934678", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6000ED0")]
	[Address(RVA = "0x19346EC", Offset = "0x19346EC", VA = "0x19346EC", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000ED1")]
	[Address(RVA = "0x1934780", Offset = "0x1934780", VA = "0x1934780")]
	[DebuggerHidden]
	private IEnumerator StartStackedSymbolsAnimationSequence(int reelIdx)
	{
		return null;
	}

	[Token(Token = "0x6000ED2")]
	[Address(RVA = "0x1934814", Offset = "0x1934814", VA = "0x1934814")]
	private void OnReelStart(int reelId)
	{
	}

	[Token(Token = "0x6000ED3")]
	[Address(RVA = "0x19348C4", Offset = "0x19348C4", VA = "0x19348C4", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
