using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Hsm;
using Il2CppDummyDll;

[Token(Token = "0x200018A")]
public class FSM_SpinningState : StateT<GameFlowManager, FSMStateData>
{
	[Token(Token = "0x2000ADD")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82033C", Offset = "0x82033C")]
	private sealed class _003CForceTrialWatch_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40035DB")]
		[FieldOffset(Offset = "0x10")]
		internal FSM_SpinningState _0024this;

		[Token(Token = "0x40035DC")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40035DD")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40035DE")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000967")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004ADD")]
			[Address(RVA = "0x18F69D4", Offset = "0x18F69D4", VA = "0x18F69D4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000968")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004ADE")]
			[Address(RVA = "0x18F69DC", Offset = "0x18F69DC", VA = "0x18F69DC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004ADB")]
		[Address(RVA = "0x18F6788", Offset = "0x18F6788", VA = "0x18F6788")]
		[DebuggerHidden]
		public _003CForceTrialWatch_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004ADC")]
		[Address(RVA = "0x18F67C0", Offset = "0x18F67C0", VA = "0x18F67C0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004ADF")]
		[Address(RVA = "0x18F69E4", Offset = "0x18F69E4", VA = "0x18F69E4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004AE0")]
		[Address(RVA = "0x18F69F8", Offset = "0x18F69F8", VA = "0x18F69F8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400072D")]
	[FieldOffset(Offset = "0x38")]
	private SlotMachine _currentSlotMachine;

	[Token(Token = "0x400072E")]
	[FieldOffset(Offset = "0x40")]
	private float _idleHelpTimer;

	[Token(Token = "0x400072F")]
	[FieldOffset(Offset = "0x44")]
	private bool _countIdleTime;

	[Token(Token = "0x4000730")]
	[FieldOffset(Offset = "0x45")]
	private bool _hasSpinned;

	[Token(Token = "0x4000731")]
	[FieldOffset(Offset = "0x48")]
	private SlotHUDPanel _slotHUD;

	[Token(Token = "0x4000732")]
	[FieldOffset(Offset = "0x50")]
	private SimpleRoutine _tutorialSequenceRoutine;

	[Token(Token = "0x4000733")]
	[FieldOffset(Offset = "0x58")]
	private SimpleRoutine _piggyRoutine;

	[Token(Token = "0x4000734")]
	[FieldOffset(Offset = "0x60")]
	private KeyboardManager.Action _spaceUpAction;

	[Token(Token = "0x4000735")]
	[FieldOffset(Offset = "0x68")]
	private KeyboardManager.Action _spaceDownAction;

	[Token(Token = "0x4000736")]
	[FieldOffset(Offset = "0x70")]
	private KeyboardManager.Action _escapeInterrupt;

	[Token(Token = "0x4000737")]
	[FieldOffset(Offset = "0x78")]
	private BetsController _betsController;

	[Token(Token = "0x60007E9")]
	[Address(RVA = "0x18F41A0", Offset = "0x18F41A0", VA = "0x18F41A0")]
	public FSM_SpinningState()
	{
	}

	[Token(Token = "0x60007EA")]
	[Address(RVA = "0x18F41F0", Offset = "0x18F41F0", VA = "0x18F41F0", Slot = "5")]
	public override void OnEnter(object[] aArgs)
	{
	}

	[Token(Token = "0x60007EB")]
	[Address(RVA = "0x18F49E8", Offset = "0x18F49E8", VA = "0x18F49E8", Slot = "6")]
	public override void OnExit()
	{
	}

	[Token(Token = "0x60007EC")]
	[Address(RVA = "0x18F4E00", Offset = "0x18F4E00", VA = "0x18F4E00", Slot = "8")]
	public override void PerformStateActions(float aDeltaTime)
	{
	}

	[Token(Token = "0x60007ED")]
	[Address(RVA = "0x18F5498", Offset = "0x18F5498", VA = "0x18F5498")]
	private void OnTutorialOverlayPanelCreated()
	{
	}

	[Token(Token = "0x60007EE")]
	[Address(RVA = "0x18F5560", Offset = "0x18F5560", VA = "0x18F5560")]
	private void OnIntroCompleted()
	{
	}

	[Token(Token = "0x60007EF")]
	[Address(RVA = "0x18F5708", Offset = "0x18F5708", VA = "0x18F5708")]
	private void DisabledTutorialOverlayPanel()
	{
	}

	[Token(Token = "0x60007F0")]
	[Address(RVA = "0x18F5888", Offset = "0x18F5888", VA = "0x18F5888")]
	private void HasSpinned()
	{
	}

	[Token(Token = "0x60007F1")]
	[Address(RVA = "0x18F595C", Offset = "0x18F595C", VA = "0x18F595C")]
	private void OnBetChanged(long value, BetDataPositioning data)
	{
	}

	[Token(Token = "0x60007F2")]
	[Address(RVA = "0x18F4694", Offset = "0x18F4694", VA = "0x18F4694")]
	public void SubscribeUI()
	{
	}

	[Token(Token = "0x60007F3")]
	[Address(RVA = "0x18F4AAC", Offset = "0x18F4AAC", VA = "0x18F4AAC")]
	public void UnsubcribeUI()
	{
	}

	[Token(Token = "0x60007F4")]
	[Address(RVA = "0x18F5A0C", Offset = "0x18F5A0C", VA = "0x18F5A0C")]
	private void SubscribeUIForSpinButton(SpinButton buttonToSubscribe)
	{
	}

	[Token(Token = "0x60007F5")]
	[Address(RVA = "0x18F5CD8", Offset = "0x18F5CD8", VA = "0x18F5CD8")]
	private void UnsubscribeUIForSpinButton(SpinButton buttonToUnsubscribe)
	{
	}

	[Token(Token = "0x60007F6")]
	[Address(RVA = "0x18F5F70", Offset = "0x18F5F70", VA = "0x18F5F70")]
	private void OnSpinSequenceStart(SpinSequenceOutcome spinOutcome)
	{
	}

	[Token(Token = "0x60007F7")]
	[Address(RVA = "0x18F60BC", Offset = "0x18F60BC", VA = "0x18F60BC")]
	private void HandleSpinStart()
	{
	}

	[Token(Token = "0x60007F8")]
	[Address(RVA = "0x18F61B4", Offset = "0x18F61B4", VA = "0x18F61B4")]
	private void HandleSpinEnd()
	{
	}

	[Token(Token = "0x60007F9")]
	[Address(RVA = "0x18F62A8", Offset = "0x18F62A8", VA = "0x18F62A8")]
	private void OnSpinSequenceEnded(SpinSequenceOutcome spinOutcome)
	{
	}

	[Token(Token = "0x60007FA")]
	[Address(RVA = "0x18F6360", Offset = "0x18F6360", VA = "0x18F6360")]
	private void HandleAutospinToggle(bool state)
	{
	}

	[Token(Token = "0x60007FB")]
	[Address(RVA = "0x18F64A4", Offset = "0x18F64A4", VA = "0x18F64A4")]
	private void OnInsufficientFundsHandler()
	{
	}

	[Token(Token = "0x60007FC")]
	[Address(RVA = "0x18F658C", Offset = "0x18F658C", VA = "0x18F658C")]
	private void ActivateForceTrialWatch()
	{
	}

	[Token(Token = "0x60007FD")]
	[Address(RVA = "0x18F671C", Offset = "0x18F671C", VA = "0x18F671C")]
	[DebuggerHidden]
	private IEnumerator ForceTrialWatch()
	{
		return null;
	}

	[Token(Token = "0x60007FE")]
	[Address(RVA = "0x18F6790", Offset = "0x18F6790", VA = "0x18F6790")]
	private void OnPurchaseStarted(string purchaseId)
	{
	}
}
