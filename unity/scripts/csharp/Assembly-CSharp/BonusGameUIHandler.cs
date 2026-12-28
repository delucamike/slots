using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x20003C4")]
public class BonusGameUIHandler : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20003C5")]
	public class WinAnimSettings
	{
		[Token(Token = "0x4001679")]
		[FieldOffset(Offset = "0x10")]
		public float Duration;

		[Token(Token = "0x400167A")]
		[FieldOffset(Offset = "0x14")]
		public int PayoutBetMultiplier;

		[Token(Token = "0x400167B")]
		[FieldOffset(Offset = "0x18")]
		public AnimationCurve Acceleration;

		[Token(Token = "0x60017D1")]
		[Address(RVA = "0x1970C8C", Offset = "0x1970C8C", VA = "0x1970C8C")]
		public WinAnimSettings()
		{
		}
	}

	[Token(Token = "0x2000CCF")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x837268", Offset = "0x837268")]
	private sealed class _003CDelayUpdateInstructions_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003FFD")]
		[FieldOffset(Offset = "0x10")]
		internal object[] parameters;

		[Token(Token = "0x4003FFE")]
		[FieldOffset(Offset = "0x18")]
		internal int _003Cmax_003E__1;

		[Token(Token = "0x4003FFF")]
		[FieldOffset(Offset = "0x20")]
		internal string instructionsTextKey;

		[Token(Token = "0x4004000")]
		[FieldOffset(Offset = "0x28")]
		internal BonusGameUIHandler _0024this;

		[Token(Token = "0x4004001")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004002")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4004003")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000C03")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005436")]
			[Address(RVA = "0x19703B0", Offset = "0x19703B0", VA = "0x19703B0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C04")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005437")]
			[Address(RVA = "0x19703B8", Offset = "0x19703B8", VA = "0x19703B8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005434")]
		[Address(RVA = "0x196FC10", Offset = "0x196FC10", VA = "0x196FC10")]
		[DebuggerHidden]
		public _003CDelayUpdateInstructions_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005435")]
		[Address(RVA = "0x1970094", Offset = "0x1970094", VA = "0x1970094", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005438")]
		[Address(RVA = "0x19703C0", Offset = "0x19703C0", VA = "0x19703C0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005439")]
		[Address(RVA = "0x19703D4", Offset = "0x19703D4", VA = "0x19703D4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CD0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8372C8", Offset = "0x8372C8")]
	private sealed class _003CRunWinUpdateAnimation_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004004")]
		[FieldOffset(Offset = "0x10")]
		internal int _003Ccount_003E__0;

		[Token(Token = "0x4004005")]
		[FieldOffset(Offset = "0x18")]
		internal long _003CfirstValue_003E__0;

		[Token(Token = "0x4004006")]
		[FieldOffset(Offset = "0x20")]
		internal long _003CaddedValue_003E__0;

		[Token(Token = "0x4004007")]
		[FieldOffset(Offset = "0x28")]
		internal float _003Cfraction_003E__1;

		[Token(Token = "0x4004008")]
		[FieldOffset(Offset = "0x2C")]
		internal float _003Cprogress_003E__1;

		[Token(Token = "0x4004009")]
		[FieldOffset(Offset = "0x30")]
		internal BonusGameUIHandler _0024this;

		[Token(Token = "0x400400A")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x400400B")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x400400C")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000C05")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600543C")]
			[Address(RVA = "0x1970C04", Offset = "0x1970C04", VA = "0x1970C04", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C06")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600543D")]
			[Address(RVA = "0x1970C0C", Offset = "0x1970C0C", VA = "0x1970C0C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600543A")]
		[Address(RVA = "0x196FE38", Offset = "0x196FE38", VA = "0x196FE38")]
		[DebuggerHidden]
		public _003CRunWinUpdateAnimation_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600543B")]
		[Address(RVA = "0x19707A4", Offset = "0x19707A4", VA = "0x19707A4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600543E")]
		[Address(RVA = "0x1970C14", Offset = "0x1970C14", VA = "0x1970C14", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600543F")]
		[Address(RVA = "0x1970C28", Offset = "0x1970C28", VA = "0x1970C28", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CD1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x837328", Offset = "0x837328")]
	private sealed class _003CDelayUpdateMuliplier_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400400D")]
		[FieldOffset(Offset = "0x10")]
		internal long addedMult;

		[Token(Token = "0x400400E")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameUIHandler _0024this;

		[Token(Token = "0x400400F")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004010")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004011")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C07")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005442")]
			[Address(RVA = "0x197071C", Offset = "0x197071C", VA = "0x197071C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C08")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005443")]
			[Address(RVA = "0x1970724", Offset = "0x1970724", VA = "0x1970724", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005440")]
		[Address(RVA = "0x196FECC", Offset = "0x196FECC", VA = "0x196FECC")]
		[DebuggerHidden]
		public _003CDelayUpdateMuliplier_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005441")]
		[Address(RVA = "0x1970438", Offset = "0x1970438", VA = "0x1970438", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005444")]
		[Address(RVA = "0x197072C", Offset = "0x197072C", VA = "0x197072C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005445")]
		[Address(RVA = "0x1970740", Offset = "0x1970740", VA = "0x1970740", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400165B")]
	[FieldOffset(Offset = "0x18")]
	public List<WinAnimSettings> AnimSettings;

	[Token(Token = "0x400165C")]
	[FieldOffset(Offset = "0x20")]
	public UnityEvent OnMultiplierUpdate;

	[Token(Token = "0x400165D")]
	[FieldOffset(Offset = "0x28")]
	public UnityEvent OnMaxPicksUpdate;

	[Token(Token = "0x400165E")]
	[FieldOffset(Offset = "0x30")]
	public UnityEvent OnMultiplierClick;

	[Token(Token = "0x400165F")]
	[FieldOffset(Offset = "0x38")]
	public UnityEvent OnMaxPicksClick;

	[Token(Token = "0x4001660")]
	[FieldOffset(Offset = "0x40")]
	public UnityEvent OnWinRollUp;

	[Token(Token = "0x4001661")]
	[FieldOffset(Offset = "0x48")]
	public UnityEvent OnWinRollUpEnd;

	[Token(Token = "0x4001662")]
	[FieldOffset(Offset = "0x50")]
	public UnityEvent[] OnMultiplyerXTime;

	[Token(Token = "0x4001663")]
	[FieldOffset(Offset = "0x58")]
	public int RollupTime;

	[Token(Token = "0x4001664")]
	[FieldOffset(Offset = "0x5C")]
	public float UpdateDelay;

	[Token(Token = "0x4001665")]
	[FieldOffset(Offset = "0x60")]
	public int MaxMultVOs;

	[Token(Token = "0x4001666")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private GameObject _picksContainer;

	[Token(Token = "0x4001667")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private GameObject _multiplierContainer;

	[Token(Token = "0x4001668")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private GameObject _bonusWonContainer;

	[Token(Token = "0x4001669")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private Text _instructions;

	[Token(Token = "0x400166A")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private Text _toasterText;

	[Token(Token = "0x400166B")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private Text _description;

	[Token(Token = "0x400166C")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private Text _multiplier;

	[Token(Token = "0x400166D")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private Text _totalBonusWon;

	[Token(Token = "0x400166E")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private Text _instructionsPopupText;

	[Token(Token = "0x400166F")]
	[FieldOffset(Offset = "0xB0")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x8371AC", Offset = "0x8371AC")]
	[ReadOnly]
	[SerializeField]
	private string _multiplierLocalizationKey;

	[Token(Token = "0x4001670")]
	[FieldOffset(Offset = "0xB8")]
	private SimpleRoutine _updateInstructions;

	[Token(Token = "0x4001671")]
	[FieldOffset(Offset = "0xC0")]
	private SimpleRoutine _updateMultiplier;

	[Token(Token = "0x4001672")]
	[FieldOffset(Offset = "0xC8")]
	private SimpleRoutine _updateWinText;

	[Token(Token = "0x4001673")]
	[FieldOffset(Offset = "0xD0")]
	private WinAnimSettings _selectedRange;

	[Token(Token = "0x4001674")]
	[FieldOffset(Offset = "0xD8")]
	private long _winAmount;

	[Token(Token = "0x4001675")]
	[FieldOffset(Offset = "0xE0")]
	private float _timerTick;

	[Token(Token = "0x4001676")]
	[FieldOffset(Offset = "0xE8")]
	private long _winAmountAnim;

	[Token(Token = "0x4001677")]
	[FieldOffset(Offset = "0xF0")]
	private bool _animationStated;

	[Token(Token = "0x4001678")]
	[FieldOffset(Offset = "0xF4")]
	private int _MaxPick;

	[Token(Token = "0x60017C3")]
	[Address(RVA = "0x196F564", Offset = "0x196F564", VA = "0x196F564")]
	public BonusGameUIHandler()
	{
	}

	[Token(Token = "0x60017C4")]
	[Address(RVA = "0x196F5E4", Offset = "0x196F5E4", VA = "0x196F5E4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60017C5")]
	[Address(RVA = "0x196F644", Offset = "0x196F644", VA = "0x196F644")]
	public void PreActivate()
	{
	}

	[Token(Token = "0x60017C6")]
	[Address(RVA = "0x196F88C", Offset = "0x196F88C", VA = "0x196F88C")]
	public void Activate()
	{
	}

	[Token(Token = "0x60017C7")]
	[Address(RVA = "0x196F95C", Offset = "0x196F95C", VA = "0x196F95C")]
	public void UpdateDescription(string subtitleKey, params object[] parameters)
	{
	}

	[Token(Token = "0x60017C8")]
	[Address(RVA = "0x196FA50", Offset = "0x196FA50", VA = "0x196FA50")]
	public void ChangeInformationsVisibility(bool showPicks, bool showMultiplier, bool showBonusWon)
	{
	}

	[Token(Token = "0x60017C9")]
	[Address(RVA = "0x196FAD8", Offset = "0x196FAD8", VA = "0x196FAD8")]
	public void UpdateInstructions(string instructionsTextKey, params object[] parameters)
	{
	}

	[Token(Token = "0x60017CA")]
	[Address(RVA = "0x196FB70", Offset = "0x196FB70", VA = "0x196FB70")]
	[DebuggerHidden]
	private IEnumerator DelayUpdateInstructions(string instructionsTextKey, params object[] parameters)
	{
		return null;
	}

	[Token(Token = "0x60017CB")]
	[Address(RVA = "0x196FC18", Offset = "0x196FC18", VA = "0x196FC18")]
	public void UpdateCoins(long addedCoins, long totalCoins)
	{
	}

	[Token(Token = "0x60017CC")]
	[Address(RVA = "0x196FDCC", Offset = "0x196FDCC", VA = "0x196FDCC")]
	[DebuggerHidden]
	private IEnumerator RunWinUpdateAnimation()
	{
		return null;
	}

	[Token(Token = "0x60017CD")]
	[Address(RVA = "0x196F7FC", Offset = "0x196F7FC", VA = "0x196F7FC")]
	public void UpdateMultiplier(long addedMult)
	{
	}

	[Token(Token = "0x60017CE")]
	[Address(RVA = "0x196FE40", Offset = "0x196FE40", VA = "0x196FE40")]
	[DebuggerHidden]
	private IEnumerator DelayUpdateMuliplier(long addedMult)
	{
		return null;
	}

	[Token(Token = "0x60017CF")]
	[Address(RVA = "0x196FED4", Offset = "0x196FED4", VA = "0x196FED4")]
	public void PreDeactivate(long totalWin)
	{
	}

	[Token(Token = "0x60017D0")]
	[Address(RVA = "0x196FFD8", Offset = "0x196FFD8", VA = "0x196FFD8")]
	public void Deactivate()
	{
	}
}
