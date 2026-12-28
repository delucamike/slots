using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000205")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x825B60", Offset = "0x825B60")]
public class BigWinController : MonoBehaviour, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000206")]
	public class BigWinOutcome : BaseOutcome
	{
		[Token(Token = "0x4000B4F")]
		[FieldOffset(Offset = "0x40")]
		public int BetMultiple;

		[Token(Token = "0x4000B50")]
		[FieldOffset(Offset = "0x44")]
		public int WinLevel;

		[Token(Token = "0x4000B51")]
		[FieldOffset(Offset = "0x48")]
		public long BigWinCredits;

		[Token(Token = "0x6000D00")]
		[Address(RVA = "0x196C5F8", Offset = "0x196C5F8", VA = "0x196C5F8")]
		public BigWinOutcome()
		{
		}

		[Token(Token = "0x6000D01")]
		[Address(RVA = "0x196C600", Offset = "0x196C600", VA = "0x196C600", Slot = "5")]
		protected override string OutcomeToString()
		{
			return null;
		}
	}

	[Serializable]
	[Token(Token = "0x2000207")]
	public class BigWinThreshold
	{
		[Token(Token = "0x4000B52")]
		[FieldOffset(Offset = "0x10")]
		public BigWinThresholdData Data;

		[Token(Token = "0x4000B53")]
		[FieldOffset(Offset = "0x18")]
		public string OverrideVoiceOverName;

		[NonSerialized]
		[Token(Token = "0x4000B54")]
		[FieldOffset(Offset = "0x20")]
		public long BigWinValue;

		[Token(Token = "0x6000D02")]
		[Address(RVA = "0x196C8A4", Offset = "0x196C8A4", VA = "0x196C8A4")]
		public BigWinThreshold()
		{
		}
	}

	[Token(Token = "0x2000B20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825CC8", Offset = "0x825CC8")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003700")]
		[FieldOffset(Offset = "0x10")]
		internal int _003CbiggestWinIndex_003E__0;

		[Token(Token = "0x4003701")]
		[FieldOffset(Offset = "0x14")]
		internal int _003CthresholdsCount_003E__0;

		[Token(Token = "0x4003702")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CresultMultiple_003E__0;

		[Token(Token = "0x4003703")]
		[FieldOffset(Offset = "0x20")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003704")]
		[FieldOffset(Offset = "0x28")]
		internal long _003CtotalWin_003E__0;

		[Token(Token = "0x4003705")]
		[FieldOffset(Offset = "0x30")]
		internal long _003Cbet_003E__0;

		[Token(Token = "0x4003706")]
		[FieldOffset(Offset = "0x38")]
		internal float _003CbigWinMultiplierValue_003E__1;

		[Token(Token = "0x4003707")]
		[FieldOffset(Offset = "0x40")]
		internal BigWinController _0024this;

		[Token(Token = "0x4003708")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4003709")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x400370A")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x170009B1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C02")]
			[Address(RVA = "0x196C570", Offset = "0x196C570", VA = "0x196C570", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009B2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C03")]
			[Address(RVA = "0x196C578", Offset = "0x196C578", VA = "0x196C578", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C00")]
		[Address(RVA = "0x196B7C0", Offset = "0x196B7C0", VA = "0x196B7C0")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004C01")]
		[Address(RVA = "0x196BCFC", Offset = "0x196BCFC", VA = "0x196BCFC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C04")]
		[Address(RVA = "0x196C580", Offset = "0x196C580", VA = "0x196C580", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C05")]
		[Address(RVA = "0x196C594", Offset = "0x196C594", VA = "0x196C594", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B21")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825D28", Offset = "0x825D28")]
	private sealed class _003CCreateWinPopup_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400370B")]
		[FieldOffset(Offset = "0x10")]
		internal WinsPanel _003CbigWinRoot_003E__0;

		[Token(Token = "0x400370C")]
		[FieldOffset(Offset = "0x18")]
		internal long totalCreditsWon;

		[Token(Token = "0x400370D")]
		[FieldOffset(Offset = "0x20")]
		internal float bigWinMultiplierValue;

		[Token(Token = "0x400370E")]
		[FieldOffset(Offset = "0x28")]
		internal BigWinController _0024this;

		[Token(Token = "0x400370F")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003710")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003711")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x170009B3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C08")]
			[Address(RVA = "0x196BC74", Offset = "0x196BC74", VA = "0x196BC74", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009B4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C09")]
			[Address(RVA = "0x196BC7C", Offset = "0x196BC7C", VA = "0x196BC7C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C06")]
		[Address(RVA = "0x196B870", Offset = "0x196B870", VA = "0x196B870")]
		[DebuggerHidden]
		public _003CCreateWinPopup_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004C07")]
		[Address(RVA = "0x196B880", Offset = "0x196B880", VA = "0x196B880", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C0A")]
		[Address(RVA = "0x196BC84", Offset = "0x196BC84", VA = "0x196BC84", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C0B")]
		[Address(RVA = "0x196BC98", Offset = "0x196BC98", VA = "0x196BC98", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000B44")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private bool _isInBaseGame;

	[Token(Token = "0x4000B45")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x825BD4", Offset = "0x825BD4")]
	public BigWinThreshold[] bigWinThresholds;

	[Token(Token = "0x4000B46")]
	[FieldOffset(Offset = "0x28")]
	public bool ShowPopup;

	[Token(Token = "0x4000B47")]
	[FieldOffset(Offset = "0x29")]
	public bool AddBigWinOutcome;

	[Token(Token = "0x4000B48")]
	private const int kInvalidIndex = -1;

	[Token(Token = "0x4000B49")]
	[FieldOffset(Offset = "0x2C")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x825C0C", Offset = "0x825C0C")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x825C0C", Offset = "0x825C0C")]
	public int ForceBigWinOnNextSpin;

	[Token(Token = "0x4000B4A")]
	[FieldOffset(Offset = "0x30")]
	private SimpleRoutine _popUpCreationRoutine;

	[Token(Token = "0x4000B4B")]
	[FieldOffset(Offset = "0x38")]
	public UnityEventInt OnResultMultiple;

	[Token(Token = "0x4000B4C")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825C6C", Offset = "0x825C6C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825C6C", Offset = "0x825C6C")]
	private Action<BigWinOutcome> m_OnBigWinOutcome;

	[Token(Token = "0x4000B4D")]
	[FieldOffset(Offset = "0x48")]
	public RuntimeAnimatorController _winPanelOverrideAnimator;

	[Token(Token = "0x4000B4E")]
	[FieldOffset(Offset = "0x50")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x1700018F")]
	public bool IsInBaseGame
	{
		[Token(Token = "0x6000CFB")]
		[Address(RVA = "0x196B720", Offset = "0x196B720", VA = "0x196B720")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000CFC")]
		[Address(RVA = "0x196B728", Offset = "0x196B728", VA = "0x196B728")]
		set
		{
		}
	}

	[Token(Token = "0x1400007C")]
	public event Action<BigWinOutcome> OnBigWinOutcome
	{
		[Token(Token = "0x6000CF7")]
		[Address(RVA = "0x196B4E4", Offset = "0x196B4E4", VA = "0x196B4E4")]
		add
		{
		}
		[Token(Token = "0x6000CF8")]
		[Address(RVA = "0x196B5CC", Offset = "0x196B5CC", VA = "0x196B5CC")]
		remove
		{
		}
	}

	[Token(Token = "0x6000CF6")]
	[Address(RVA = "0x196B4C4", Offset = "0x196B4C4", VA = "0x196B4C4")]
	public BigWinController()
	{
	}

	[Token(Token = "0x6000CF9")]
	[Address(RVA = "0x196B6B4", Offset = "0x196B6B4", VA = "0x196B6B4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000CFA")]
	[Address(RVA = "0x196B70C", Offset = "0x196B70C", VA = "0x196B70C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000CFD")]
	[Address(RVA = "0x196B734", Offset = "0x196B734", VA = "0x196B734", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000CFE")]
	[Address(RVA = "0x196B7C8", Offset = "0x196B7C8", VA = "0x196B7C8")]
	[DebuggerHidden]
	public IEnumerator CreateWinPopup(long totalCreditsWon, float bigWinMultiplierValue)
	{
		return null;
	}

	[Token(Token = "0x6000CFF")]
	[Address(RVA = "0x196B878", Offset = "0x196B878", VA = "0x196B878", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
