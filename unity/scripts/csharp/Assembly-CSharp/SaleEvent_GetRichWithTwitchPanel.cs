using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x200045C")]
public class SaleEvent_GetRichWithTwitchPanel : MinigameSalePanel
{
	[Token(Token = "0x2000D3A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C888", Offset = "0x83C888")]
	private sealed class _003CResumeWin_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400421B")]
		[FieldOffset(Offset = "0x10")]
		internal SaleEvent_GetRichWithTwitchPanel _0024this;

		[Token(Token = "0x400421C")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400421D")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400421E")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C95")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005641")]
			[Address(RVA = "0xA344D0", Offset = "0xA344D0", VA = "0xA344D0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C96")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005642")]
			[Address(RVA = "0xA344D8", Offset = "0xA344D8", VA = "0xA344D8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600563F")]
		[Address(RVA = "0xA335E0", Offset = "0xA335E0", VA = "0xA335E0")]
		[DebuggerHidden]
		public _003CResumeWin_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005640")]
		[Address(RVA = "0xA34280", Offset = "0xA34280", VA = "0xA34280", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005643")]
		[Address(RVA = "0xA344E0", Offset = "0xA344E0", VA = "0xA344E0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005644")]
		[Address(RVA = "0xA344F4", Offset = "0xA344F4", VA = "0xA344F4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D3B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C8E8", Offset = "0x83C8E8")]
	private sealed class _003CClosePaytableCO_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400421F")]
		[FieldOffset(Offset = "0x10")]
		internal SaleEvent_GetRichWithTwitchPanel _0024this;

		[Token(Token = "0x4004220")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004221")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004222")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C97")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005647")]
			[Address(RVA = "0xA33F98", Offset = "0xA33F98", VA = "0xA33F98", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C98")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005648")]
			[Address(RVA = "0xA33FA0", Offset = "0xA33FA0", VA = "0xA33FA0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005645")]
		[Address(RVA = "0xA33954", Offset = "0xA33954", VA = "0xA33954")]
		[DebuggerHidden]
		public _003CClosePaytableCO_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005646")]
		[Address(RVA = "0xA33EA8", Offset = "0xA33EA8", VA = "0xA33EA8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005649")]
		[Address(RVA = "0xA33FA8", Offset = "0xA33FA8", VA = "0xA33FA8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600564A")]
		[Address(RVA = "0xA33FBC", Offset = "0xA33FBC", VA = "0xA33FBC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D3C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C948", Offset = "0x83C948")]
	private sealed class _003CInitializeMachine_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004223")]
		[FieldOffset(Offset = "0x10")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x4004224")]
		[FieldOffset(Offset = "0x18")]
		internal SaleEvent_GetRichWithTwitchPanel _0024this;

		[Token(Token = "0x4004225")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004226")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004227")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C99")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600564D")]
			[Address(RVA = "0xA341F8", Offset = "0xA341F8", VA = "0xA341F8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C9A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600564E")]
			[Address(RVA = "0xA34200", Offset = "0xA34200", VA = "0xA34200", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600564B")]
		[Address(RVA = "0xA33B0C", Offset = "0xA33B0C", VA = "0xA33B0C")]
		[DebuggerHidden]
		public _003CInitializeMachine_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x600564C")]
		[Address(RVA = "0xA34020", Offset = "0xA34020", VA = "0xA34020", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600564F")]
		[Address(RVA = "0xA34208", Offset = "0xA34208", VA = "0xA34208", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005650")]
		[Address(RVA = "0xA3421C", Offset = "0xA3421C", VA = "0xA3421C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D3D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C9A8", Offset = "0x83C9A8")]
	private sealed class _003CWinAnimationTask_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004228")]
		[FieldOffset(Offset = "0x10")]
		internal long _003CwinAmountToShow_003E__0;

		[Token(Token = "0x4004229")]
		[FieldOffset(Offset = "0x18")]
		internal SaleEvent_GetRichWithTwitchPanel _0024this;

		[Token(Token = "0x400422A")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400422B")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400422C")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C9B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005653")]
			[Address(RVA = "0xA34D00", Offset = "0xA34D00", VA = "0xA34D00", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C9C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005654")]
			[Address(RVA = "0xA34D08", Offset = "0xA34D08", VA = "0xA34D08", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005651")]
		[Address(RVA = "0xA33B80", Offset = "0xA33B80", VA = "0xA33B80")]
		[DebuggerHidden]
		public _003CWinAnimationTask_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6005652")]
		[Address(RVA = "0xA346B4", Offset = "0xA346B4", VA = "0xA346B4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005655")]
		[Address(RVA = "0xA34D10", Offset = "0xA34D10", VA = "0xA34D10", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005656")]
		[Address(RVA = "0xA34D24", Offset = "0xA34D24", VA = "0xA34D24", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D3E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83CA08", Offset = "0x83CA08")]
	private sealed class _003CWaitForAnimAndClose_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400422D")]
		[FieldOffset(Offset = "0x10")]
		internal SaleEvent_GetRichWithTwitchPanel _0024this;

		[Token(Token = "0x400422E")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400422F")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004230")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C9D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005659")]
			[Address(RVA = "0xA3462C", Offset = "0xA3462C", VA = "0xA3462C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C9E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600565A")]
			[Address(RVA = "0xA34634", Offset = "0xA34634", VA = "0xA34634", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005657")]
		[Address(RVA = "0xA33CCC", Offset = "0xA33CCC", VA = "0xA33CCC")]
		[DebuggerHidden]
		public _003CWaitForAnimAndClose_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6005658")]
		[Address(RVA = "0xA34558", Offset = "0xA34558", VA = "0xA34558", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600565B")]
		[Address(RVA = "0xA3463C", Offset = "0xA3463C", VA = "0xA3463C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600565C")]
		[Address(RVA = "0xA34650", Offset = "0xA34650", VA = "0xA34650", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001A58")]
	[FieldOffset(Offset = "0x1B0")]
	[SerializeField]
	private MinigameAnimScheduler _animScheduler;

	[Token(Token = "0x4001A59")]
	[FieldOffset(Offset = "0x1B8")]
	[SerializeField]
	private Text _jackpotWinText;

	[Token(Token = "0x4001A5A")]
	[FieldOffset(Offset = "0x1C0")]
	[SerializeField]
	private Text _jackpotCongratsText;

	[Token(Token = "0x4001A5B")]
	[FieldOffset(Offset = "0x1C8")]
	[SerializeField]
	private GameObject _startSpinButton;

	[Token(Token = "0x4001A5C")]
	[FieldOffset(Offset = "0x1D0")]
	[SerializeField]
	private Text _winAmountText;

	[Token(Token = "0x4001A5D")]
	[FieldOffset(Offset = "0x1D8")]
	[SerializeField]
	private TextLocalizer _levelBonusMessage;

	[Token(Token = "0x4001A5E")]
	[FieldOffset(Offset = "0x1E0")]
	[SerializeField]
	private UnityEvent _onSavedGameResumed;

	[Token(Token = "0x4001A5F")]
	[FieldOffset(Offset = "0x1E8")]
	[SerializeField]
	private UnityEvent _onSavedGameFinished;

	[Token(Token = "0x4001A60")]
	[FieldOffset(Offset = "0x1F0")]
	[SerializeField]
	private int _levelBonusPrecision;

	[Token(Token = "0x4001A61")]
	[FieldOffset(Offset = "0x1F8")]
	[SerializeField]
	private CreditsUpdateVfxData _creditsVfxData;

	[Token(Token = "0x4001A62")]
	[FieldOffset(Offset = "0x218")]
	[SerializeField]
	private Text _finalWinAmountText;

	[Token(Token = "0x4001A63")]
	[FieldOffset(Offset = "0x220")]
	[SerializeField]
	private Text _creditsAddUpText;

	[Token(Token = "0x4001A64")]
	[FieldOffset(Offset = "0x228")]
	[SerializeField]
	private float _resultAnimTime;

	[Token(Token = "0x4001A65")]
	[FieldOffset(Offset = "0x22C")]
	[SerializeField]
	private float _resultCreditPanelRollingUpTime;

	[Token(Token = "0x4001A66")]
	[FieldOffset(Offset = "0x230")]
	[SerializeField]
	private float _creditsVFXDelay;

	[Token(Token = "0x4001A67")]
	[FieldOffset(Offset = "0x238")]
	[SerializeField]
	private string _showPaytableAnimEvent;

	[Token(Token = "0x4001A68")]
	[FieldOffset(Offset = "0x240")]
	[SerializeField]
	private string _hidePaytableAnimEvent;

	[Token(Token = "0x4001A69")]
	[FieldOffset(Offset = "0x248")]
	[SerializeField]
	private string _outAnimEvent;

	[Token(Token = "0x4001A6A")]
	[FieldOffset(Offset = "0x250")]
	[SerializeField]
	private string _gemAnimEventRoot;

	[Token(Token = "0x4001A6B")]
	[FieldOffset(Offset = "0x258")]
	[SerializeField]
	private string _gemAnimEventIdleRoot;

	[Token(Token = "0x4001A6C")]
	[FieldOffset(Offset = "0x260")]
	[SerializeField]
	private string _winAnimEvent;

	[Token(Token = "0x4001A6D")]
	[FieldOffset(Offset = "0x268")]
	[SerializeField]
	private string _outWinAnimEvent;

	[Token(Token = "0x4001A6E")]
	[FieldOffset(Offset = "0x270")]
	[SerializeField]
	private string _closeAnimEvent;

	[Token(Token = "0x4001A6F")]
	[FieldOffset(Offset = "0x278")]
	private SlotLikeMinigame _slotMinigame;

	[Token(Token = "0x4001A70")]
	[FieldOffset(Offset = "0x280")]
	private SpecialEvent.SpecialEventPopupDefinition _currentEventPopupDef;

	[Token(Token = "0x4001A71")]
	[FieldOffset(Offset = "0x288")]
	private bool _isClosing;

	[Token(Token = "0x4001A72")]
	[FieldOffset(Offset = "0x289")]
	private bool _isInPaytable;

	[Token(Token = "0x4001A73")]
	[FieldOffset(Offset = "0x28A")]
	private bool _inWinSequence;

	[Token(Token = "0x4001A74")]
	[FieldOffset(Offset = "0x290")]
	private KeyboardMapping _keyboardMapping;

	[Token(Token = "0x4001A75")]
	[FieldOffset(Offset = "0x298")]
	private KeyboardManager.Action _spinAction;

	[Token(Token = "0x4001A76")]
	[FieldOffset(Offset = "0x2A0")]
	private KeyboardManager.Action _backActionPaytable;

	[Token(Token = "0x6001B33")]
	[Address(RVA = "0xA32920", Offset = "0xA32920", VA = "0xA32920")]
	public SaleEvent_GetRichWithTwitchPanel()
	{
	}

	[Token(Token = "0x6001B34")]
	[Address(RVA = "0xA32A00", Offset = "0xA32A00", VA = "0xA32A00", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001B35")]
	[Address(RVA = "0xA32ADC", Offset = "0xA32ADC", VA = "0xA32ADC", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001B36")]
	[Address(RVA = "0xA32B8C", Offset = "0xA32B8C", VA = "0xA32B8C", Slot = "22")]
	public override void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition eventDef)
	{
	}

	[Token(Token = "0x6001B37")]
	[Address(RVA = "0xA33508", Offset = "0xA33508", VA = "0xA33508")]
	[DebuggerHidden]
	private IEnumerator ResumeWin()
	{
		return null;
	}

	[Token(Token = "0x6001B38")]
	[Address(RVA = "0xA335E8", Offset = "0xA335E8", VA = "0xA335E8")]
	public void StartSpin()
	{
	}

	[Token(Token = "0x6001B39")]
	[Address(RVA = "0xA336DC", Offset = "0xA336DC", VA = "0xA336DC")]
	public void ShowPaytable()
	{
	}

	[Token(Token = "0x6001B3A")]
	[Address(RVA = "0xA3382C", Offset = "0xA3382C", VA = "0xA3382C")]
	public void ClosePaytable()
	{
	}

	[Token(Token = "0x6001B3B")]
	[Address(RVA = "0xA338E8", Offset = "0xA338E8", VA = "0xA338E8")]
	[DebuggerHidden]
	private IEnumerator ClosePaytableCO()
	{
		return null;
	}

	[Token(Token = "0x6001B3C")]
	[Address(RVA = "0xA3395C", Offset = "0xA3395C", VA = "0xA3395C")]
	public void PlayOutAnim()
	{
	}

	[Token(Token = "0x6001B3D")]
	[Address(RVA = "0xA33574", Offset = "0xA33574", VA = "0xA33574")]
	[DebuggerHidden]
	private IEnumerator InitializeMachine()
	{
		return null;
	}

	[Token(Token = "0x6001B3E")]
	[Address(RVA = "0xA33B14", Offset = "0xA33B14", VA = "0xA33B14")]
	[DebuggerHidden]
	private IEnumerator WinAnimationTask(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001B3F")]
	[Address(RVA = "0xA33490", Offset = "0xA33490", VA = "0xA33490")]
	private void ShowSpinGroup(bool isSpinStarted)
	{
	}

	[Token(Token = "0x6001B40")]
	[Address(RVA = "0xA33B88", Offset = "0xA33B88", VA = "0xA33B88", Slot = "29")]
	public override void Close()
	{
	}

	[Token(Token = "0x6001B41")]
	[Address(RVA = "0xA33A8C", Offset = "0xA33A8C", VA = "0xA33A8C")]
	public void ForceClose()
	{
	}

	[Token(Token = "0x6001B42")]
	[Address(RVA = "0xA33C60", Offset = "0xA33C60", VA = "0xA33C60")]
	[DebuggerHidden]
	private IEnumerator WaitForAnimAndClose()
	{
		return null;
	}

	[Token(Token = "0x6001B43")]
	[Address(RVA = "0xA33CD4", Offset = "0xA33CD4", VA = "0xA33CD4", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001B44")]
	[Address(RVA = "0xA33CF8", Offset = "0xA33CF8", VA = "0xA33CF8", Slot = "30")]
	public override void Purchase()
	{
	}

	[Token(Token = "0x6001B45")]
	[Address(RVA = "0xA33D14", Offset = "0xA33D14", VA = "0xA33D14", Slot = "23")]
	protected override void OnPurchase(UnityIAPManager.PurchaseResult result)
	{
	}

	[Token(Token = "0x6001B46")]
	[Address(RVA = "0xA33D7C", Offset = "0xA33D7C", VA = "0xA33D7C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C830", Offset = "0x83C830")]
	private void _003CAwake_003Em__0()
	{
	}

	[Token(Token = "0x6001B47")]
	[Address(RVA = "0xA33E9C", Offset = "0xA33E9C", VA = "0xA33E9C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C840", Offset = "0x83C840")]
	private void _003CShowPaytable_003Em__1()
	{
	}

	[Token(Token = "0x6001B48")]
	[Address(RVA = "0xA33EA0", Offset = "0xA33EA0", VA = "0xA33EA0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83C850", Offset = "0x83C850")]
	[DebuggerHidden]
	private void _003CClose_003E__BaseCallProxy0()
	{
	}
}
