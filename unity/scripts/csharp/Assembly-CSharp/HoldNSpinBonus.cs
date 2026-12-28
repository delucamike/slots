using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x200024C")]
public class HoldNSpinBonus : BonusGame
{
	[Token(Token = "0x200024D")]
	private class SymbolValue
	{
		[Token(Token = "0x4000D26")]
		[FieldOffset(Offset = "0x10")]
		public StickySymbolHandler.StickySymbol Sticky;

		[Token(Token = "0x4000D27")]
		[FieldOffset(Offset = "0x18")]
		public RandomValueSymbolHandler.SymbolValue Value;

		[Token(Token = "0x6000E86")]
		[Address(RVA = "0x9C0C64", Offset = "0x9C0C64", VA = "0x9C0C64")]
		public SymbolValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200024E")]
	public class StickyThreshold
	{
		[Token(Token = "0x4000D28")]
		[FieldOffset(Offset = "0x10")]
		public int Threshold;

		[Token(Token = "0x4000D29")]
		[FieldOffset(Offset = "0x18")]
		public UnityEvent OnPassed;

		[Token(Token = "0x6000E87")]
		[Address(RVA = "0x9C2A54", Offset = "0x9C2A54", VA = "0x9C2A54")]
		public StickyThreshold()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200024F")]
	public class StickyEvent
	{
		[Token(Token = "0x4000D2A")]
		[FieldOffset(Offset = "0x10")]
		public string Id;

		[Token(Token = "0x4000D2B")]
		[FieldOffset(Offset = "0x18")]
		public UnityEvent OnSticky;

		[Token(Token = "0x6000E88")]
		[Address(RVA = "0x9C2A4C", Offset = "0x9C2A4C", VA = "0x9C2A4C")]
		public StickyEvent()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000250")]
	public class Events
	{
		[Token(Token = "0x4000D2C")]
		[FieldOffset(Offset = "0x10")]
		public UnityEvent OnLastSpin;

		[Token(Token = "0x4000D2D")]
		[FieldOffset(Offset = "0x18")]
		public UnityEvent OnSticky;

		[Token(Token = "0x4000D2E")]
		[FieldOffset(Offset = "0x20")]
		public List<StickyEvent> StickyEvents;

		[Token(Token = "0x4000D2F")]
		[FieldOffset(Offset = "0x28")]
		public List<StickyThreshold> StickyThresholds;

		[Token(Token = "0x4000D30")]
		[FieldOffset(Offset = "0x30")]
		public UnityEvent OnStickyNoThreshold;

		[Token(Token = "0x6000E89")]
		[Address(RVA = "0x9C2A44", Offset = "0x9C2A44", VA = "0x9C2A44")]
		public Events()
		{
		}
	}

	[Token(Token = "0x2000B6F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828DCC", Offset = "0x828DCC")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038A3")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x40038A4")]
		[FieldOffset(Offset = "0x18")]
		internal HoldNSpinBonus _0024this;

		[Token(Token = "0x40038A5")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40038A6")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40038A7")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A31")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DA6")]
			[Address(RVA = "0x9C29CC", Offset = "0x9C29CC", VA = "0x9C29CC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A32")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DA7")]
			[Address(RVA = "0x9C29D4", Offset = "0x9C29D4", VA = "0x9C29D4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DA4")]
		[Address(RVA = "0x9C053C", Offset = "0x9C053C", VA = "0x9C053C")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004DA5")]
		[Address(RVA = "0x9C259C", Offset = "0x9C259C", VA = "0x9C259C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DA8")]
		[Address(RVA = "0x9C29DC", Offset = "0x9C29DC", VA = "0x9C29DC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DA9")]
		[Address(RVA = "0x9C29E0", Offset = "0x9C29E0", VA = "0x9C29E0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828E2C", Offset = "0x828E2C")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40038A8")]
		[FieldOffset(Offset = "0x10")]
		internal SpinController _003CspinController_003E__0;

		[Token(Token = "0x40038A9")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x40038AA")]
		[FieldOffset(Offset = "0x20")]
		internal bool _003CisAutoPlay_003E__0;

		[Token(Token = "0x40038AB")]
		[FieldOffset(Offset = "0x28")]
		internal long _003CjackpotWin_003E__0;

		[Token(Token = "0x40038AC")]
		[FieldOffset(Offset = "0x30")]
		internal int _003CinitialSpinAmount_003E__0;

		[Token(Token = "0x40038AD")]
		[FieldOffset(Offset = "0x38")]
		internal SpinOutcome _003CspinResult_003E__0;

		[Token(Token = "0x40038AE")]
		[FieldOffset(Offset = "0x40")]
		internal int _003CremainingSpins_003E__1;

		[Token(Token = "0x40038AF")]
		[FieldOffset(Offset = "0x48")]
		internal List<StickySymbolHandler.StickySymbol> _003CstickySymbols_003E__2;

		[Token(Token = "0x40038B0")]
		[FieldOffset(Offset = "0x50")]
		internal List<string> _003CsymbolsToSticky_003E__2;

		[Token(Token = "0x40038B1")]
		[FieldOffset(Offset = "0x58")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x40038B2")]
		[FieldOffset(Offset = "0x60")]
		internal List<SymbolValue>.Enumerator _0024locvar3;

		[Token(Token = "0x40038B3")]
		[FieldOffset(Offset = "0x78")]
		internal SymbolValue _003CstickyValue_003E__3;

		[Token(Token = "0x40038B4")]
		[FieldOffset(Offset = "0x80")]
		internal long _003CwinValue_003E__4;

		[Token(Token = "0x40038B5")]
		[FieldOffset(Offset = "0x88")]
		internal Text _003Ctextfield_003E__5;

		[Token(Token = "0x40038B6")]
		[FieldOffset(Offset = "0x90")]
		internal Animator _003Canimator_003E__5;

		[Token(Token = "0x40038B7")]
		[FieldOffset(Offset = "0x98")]
		internal Animator _003Canimator_003E__6;

		[Token(Token = "0x40038B8")]
		[FieldOffset(Offset = "0xA0")]
		internal HoldNSpinBonus _0024this;

		[Token(Token = "0x40038B9")]
		[FieldOffset(Offset = "0xA8")]
		internal object _0024current;

		[Token(Token = "0x40038BA")]
		[FieldOffset(Offset = "0xB0")]
		internal bool _0024disposing;

		[Token(Token = "0x40038BB")]
		[FieldOffset(Offset = "0xB4")]
		internal int _0024PC;

		[Token(Token = "0x17000A33")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004DAC")]
			[Address(RVA = "0x9C24A4", Offset = "0x9C24A4", VA = "0x9C24A4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A34")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004DAD")]
			[Address(RVA = "0x9C24AC", Offset = "0x9C24AC", VA = "0x9C24AC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004DAA")]
		[Address(RVA = "0x9C05E4", Offset = "0x9C05E4", VA = "0x9C05E4")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004DAB")]
		[Address(RVA = "0x9C1048", Offset = "0x9C1048", VA = "0x9C1048", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004DAE")]
		[Address(RVA = "0x9C24B4", Offset = "0x9C24B4", VA = "0x9C24B4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004DAF")]
		[Address(RVA = "0x9C2538", Offset = "0x9C2538", VA = "0x9C2538", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000D0F")]
	[FieldOffset(Offset = "0x90")]
	private int _previousStickyAmount;

	[Token(Token = "0x4000D10")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private Events _events;

	[Token(Token = "0x4000D11")]
	[FieldOffset(Offset = "0xA0")]
	public Text SpinsDisplay;

	[Token(Token = "0x4000D12")]
	[FieldOffset(Offset = "0xA8")]
	public Animator SpinsDisplayAnimator;

	[Token(Token = "0x4000D13")]
	[FieldOffset(Offset = "0xB0")]
	public StickySymbolHandler StickyHandler;

	[Token(Token = "0x4000D14")]
	[FieldOffset(Offset = "0xB8")]
	public string ASectionName;

	[Token(Token = "0x4000D15")]
	[FieldOffset(Offset = "0xC0")]
	public string BSectionName;

	[Token(Token = "0x4000D16")]
	[FieldOffset(Offset = "0xC8")]
	public string AtoBThresholdSection;

	[Token(Token = "0x4000D17")]
	[FieldOffset(Offset = "0xD0")]
	public string GrandPrizeSection;

	[Token(Token = "0x4000D18")]
	[FieldOffset(Offset = "0xD8")]
	public string GrandPrizeTrigger;

	[Token(Token = "0x4000D19")]
	[FieldOffset(Offset = "0xE0")]
	public string SymbolId;

	[Token(Token = "0x4000D1A")]
	[FieldOffset(Offset = "0xE8")]
	public string RevealTrigger;

	[Token(Token = "0x4000D1B")]
	[FieldOffset(Offset = "0xF0")]
	public string DefaultTrigger;

	[Token(Token = "0x4000D1C")]
	[FieldOffset(Offset = "0xF8")]
	public CurrencyLoggingCategory LogCategory;

	[Token(Token = "0x4000D1D")]
	[FieldOffset(Offset = "0xFC")]
	public float _spinDelay;

	[Token(Token = "0x4000D1E")]
	[FieldOffset(Offset = "0x100")]
	public string InstantLockInTrigger;

	[Token(Token = "0x4000D1F")]
	[FieldOffset(Offset = "0x108")]
	public string FreeSpinsRetriggerAnimName;

	[Token(Token = "0x4000D20")]
	[FieldOffset(Offset = "0x110")]
	public float ResultPause;

	[Token(Token = "0x4000D21")]
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	private SchedulerEvent _onGrandPrizeEvent;

	[Token(Token = "0x4000D22")]
	[FieldOffset(Offset = "0x120")]
	private int _atoBThreshold;

	[Token(Token = "0x4000D23")]
	[FieldOffset(Offset = "0x128")]
	private RandomValueSymbolHandler _bonusRandomValueSymbolHandler;

	[Token(Token = "0x4000D24")]
	[FieldOffset(Offset = "0x130")]
	private PickPaytableSection _grandPrizeSection;

	[Token(Token = "0x4000D25")]
	[FieldOffset(Offset = "0x138")]
	private List<SymbolValue> _symbolValues;

	[Token(Token = "0x6000E7D")]
	[Address(RVA = "0x9C0380", Offset = "0x9C0380", VA = "0x9C0380")]
	public HoldNSpinBonus()
	{
	}

	[Token(Token = "0x6000E7E")]
	[Address(RVA = "0x9C047C", Offset = "0x9C047C", VA = "0x9C047C")]
	public void SetOnGrandPrizeEventName(string name)
	{
	}

	[Token(Token = "0x6000E7F")]
	[Address(RVA = "0x9C04A8", Offset = "0x9C04A8", VA = "0x9C04A8", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}

	[Token(Token = "0x6000E80")]
	[Address(RVA = "0x9C04B0", Offset = "0x9C04B0", VA = "0x9C04B0", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000E81")]
	[Address(RVA = "0x9C0544", Offset = "0x9C0544", VA = "0x9C0544", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000E82")]
	[Address(RVA = "0x9C05EC", Offset = "0x9C05EC", VA = "0x9C05EC")]
	private void ManageStickySymbols(RandomValueSymbolHandler randomValueHandler, List<StickySymbolHandler.StickySymbol> stickySymbols)
	{
	}

	[Token(Token = "0x6000E83")]
	[Address(RVA = "0x9C0C6C", Offset = "0x9C0C6C", VA = "0x9C0C6C", Slot = "6")]
	protected override void CleanUp(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x6000E84")]
	[Address(RVA = "0x9C0D50", Offset = "0x9C0D50", VA = "0x9C0D50")]
	private int SymbolValueComparer(SymbolValue x, SymbolValue y)
	{
		return default;
	}

	[Token(Token = "0x6000E85")]
	[Address(RVA = "0x9C0EC0", Offset = "0x9C0EC0", VA = "0x9C0EC0")]
	public long GetWinValue(string name)
	{
		return default;
	}
}
