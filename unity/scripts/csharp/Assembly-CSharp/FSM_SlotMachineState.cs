using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Analytics;
using Hsm;
using Il2CppDummyDll;

[Token(Token = "0x2000189")]
public class FSM_SlotMachineState : StateT<GameFlowManager, FSMStateData>
{
	[Token(Token = "0x2000ADA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82026C", Offset = "0x82026C")]
	private sealed class _003CPreloadTasks_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40035D0")]
		[FieldOffset(Offset = "0x10")]
		internal string sceneId;

		[Token(Token = "0x40035D1")]
		[FieldOffset(Offset = "0x18")]
		internal FSM_SlotMachineState _0024this;

		[Token(Token = "0x40035D2")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40035D3")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40035D4")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000963")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004ACF")]
			[Address(RVA = "0x18F3E90", Offset = "0x18F3E90", VA = "0x18F3E90", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000964")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004AD0")]
			[Address(RVA = "0x18F3E98", Offset = "0x18F3E98", VA = "0x18F3E98", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004ACD")]
		[Address(RVA = "0x18F2508", Offset = "0x18F2508", VA = "0x18F2508")]
		[DebuggerHidden]
		public _003CPreloadTasks_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004ACE")]
		[Address(RVA = "0x18F3D34", Offset = "0x18F3D34", VA = "0x18F3D34", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004AD1")]
		[Address(RVA = "0x18F3EA0", Offset = "0x18F3EA0", VA = "0x18F3EA0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004AD2")]
		[Address(RVA = "0x18F3EB4", Offset = "0x18F3EB4", VA = "0x18F3EB4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000ADB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8202CC", Offset = "0x8202CC")]
	private sealed class _003CSaveInTransition_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000ADC")]
		private sealed class _003CSaveInTransition_003Ec__AnonStorey2
		{
			[Token(Token = "0x40035DA")]
			[FieldOffset(Offset = "0x10")]
			internal bool saveDone;

			[Token(Token = "0x6004AD9")]
			[Address(RVA = "0x18F4104", Offset = "0x18F4104", VA = "0x18F4104")]
			public _003CSaveInTransition_003Ec__AnonStorey2()
			{
			}

			[Token(Token = "0x6004ADA")]
			[Address(RVA = "0x18F4194", Offset = "0x18F4194", VA = "0x18F4194")]
			internal void _003C_003Em__0(bool success, RequestErrorCode errorCode)
			{
			}
		}

		[Token(Token = "0x40035D5")]
		[FieldOffset(Offset = "0x10")]
		internal string scene;

		[Token(Token = "0x40035D6")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40035D7")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40035D8")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x40035D9")]
		[FieldOffset(Offset = "0x28")]
		private _003CSaveInTransition_003Ec__AnonStorey2 _0024locvar0;

		[Token(Token = "0x17000965")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004AD5")]
			[Address(RVA = "0x18F410C", Offset = "0x18F410C", VA = "0x18F410C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000966")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004AD6")]
			[Address(RVA = "0x18F4114", Offset = "0x18F4114", VA = "0x18F4114", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004AD3")]
		[Address(RVA = "0x18F257C", Offset = "0x18F257C", VA = "0x18F257C")]
		[DebuggerHidden]
		public _003CSaveInTransition_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004AD4")]
		[Address(RVA = "0x18F3F18", Offset = "0x18F3F18", VA = "0x18F3F18", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004AD7")]
		[Address(RVA = "0x18F411C", Offset = "0x18F411C", VA = "0x18F411C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004AD8")]
		[Address(RVA = "0x18F4130", Offset = "0x18F4130", VA = "0x18F4130", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000724")]
	[FieldOffset(Offset = "0x38")]
	private Transition _noneTransition;

	[Token(Token = "0x4000725")]
	[FieldOffset(Offset = "0x50")]
	private Transition _goToInitialBetTransition;

	[Token(Token = "0x4000727")]
	[FieldOffset(Offset = "0x70")]
	private SlotMachineAnalyticsHandler _analyticsHandler;

	[Token(Token = "0x4000728")]
	[FieldOffset(Offset = "0x78")]
	private FreeSpinBonus[] _freeSpinCtrls;

	[Token(Token = "0x4000729")]
	[FieldOffset(Offset = "0x80")]
	private bool _goToInitialBet;

	[Token(Token = "0x400072A")]
	[FieldOffset(Offset = "0x81")]
	private bool _hasSpentLastFreebieSpin;

	[Token(Token = "0x400072B")]
	[FieldOffset(Offset = "0x88")]
	private string _sceneId;

	[Token(Token = "0x400072C")]
	[FieldOffset(Offset = "0x90")]
	private bool _shouldForceShowInitialBetPopup;

	[Token(Token = "0x170000CF")]
	[field: Token(Token = "0x4000726")]
	[field: FieldOffset(Offset = "0x68")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8201F0", Offset = "0x8201F0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8201F0", Offset = "0x8201F0")]
	public SlotMachine CurrentSlotMachine
	{
		[Token(Token = "0x60007DB")]
		[Address(RVA = "0x18F20CC", Offset = "0x18F20CC", VA = "0x18F20CC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82022C", Offset = "0x82022C")]
		get
		{
			return null;
		}
		[Token(Token = "0x60007DC")]
		[Address(RVA = "0x18F20D4", Offset = "0x18F20D4", VA = "0x18F20D4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82023C", Offset = "0x82023C")]
		private set
		{
		}
	}

	[Token(Token = "0x60007DA")]
	[Address(RVA = "0x18F2050", Offset = "0x18F2050", VA = "0x18F2050")]
	public FSM_SlotMachineState()
	{
	}

	[Token(Token = "0x60007DD")]
	[Address(RVA = "0x18F20DC", Offset = "0x18F20DC", VA = "0x18F20DC", Slot = "5")]
	public override void OnEnter(object[] aArgs)
	{
	}

	[Token(Token = "0x60007DE")]
	[Address(RVA = "0x18F247C", Offset = "0x18F247C", VA = "0x18F247C")]
	[DebuggerHidden]
	private IEnumerator PreloadTasks(string sceneId)
	{
		return null;
	}

	[Token(Token = "0x60007DF")]
	[Address(RVA = "0x18F2510", Offset = "0x18F2510", VA = "0x18F2510")]
	[DebuggerHidden]
	private IEnumerator SaveInTransition(string scene)
	{
		return null;
	}

	[Token(Token = "0x60007E0")]
	[Address(RVA = "0x18F2584", Offset = "0x18F2584", VA = "0x18F2584", Slot = "6")]
	public override void OnExit()
	{
	}

	[Token(Token = "0x60007E1")]
	[Address(RVA = "0x18F2D34", Offset = "0x18F2D34", VA = "0x18F2D34", Slot = "7")]
	public override Transition EvaluateTransitions()
	{
		return default;
	}

	[Token(Token = "0x60007E2")]
	[Address(RVA = "0x18F2F2C", Offset = "0x18F2F2C", VA = "0x18F2F2C", Slot = "8")]
	public override void PerformStateActions(float aDeltaTime)
	{
	}

	[Token(Token = "0x60007E3")]
	[Address(RVA = "0x18F2FD0", Offset = "0x18F2FD0", VA = "0x18F2FD0")]
	public void SubscribeUI()
	{
	}

	[Token(Token = "0x60007E4")]
	[Address(RVA = "0x18F2990", Offset = "0x18F2990", VA = "0x18F2990")]
	public void UnsubcribeUI()
	{
	}

	[Token(Token = "0x60007E5")]
	[Address(RVA = "0x18F3364", Offset = "0x18F3364", VA = "0x18F3364")]
	private void LoadSlotComplete(string sceneId)
	{
	}

	[Token(Token = "0x60007E6")]
	[Address(RVA = "0x18F3AF8", Offset = "0x18F3AF8", VA = "0x18F3AF8")]
	private void OnGDPRChecked()
	{
	}

	[Token(Token = "0x60007E7")]
	[Address(RVA = "0x18F3CDC", Offset = "0x18F3CDC", VA = "0x18F3CDC")]
	private void CheckIfTransitionToInitialBetOnSpinEnd(SpinSequenceOutcome outcome)
	{
	}

	[Token(Token = "0x60007E8")]
	[Address(RVA = "0x18F3D28", Offset = "0x18F3D28", VA = "0x18F3D28")]
	private void SetLastFreebieSpin()
	{
	}
}
