using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Analytics;
using Bhvr;
using Hsm;
using Il2CppDummyDll;
using UnityEngine.Events;

[Token(Token = "0x2000185")]
public class FSM_LobbyState : StateT<GameFlowManager, FSMStateData>
{
	[Token(Token = "0x2000AD7")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820130", Offset = "0x820130")]
	private sealed class _003CPreloadTasks_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40035BF")]
		[FieldOffset(Offset = "0x10")]
		internal string sceneId;

		[Token(Token = "0x40035C0")]
		[FieldOffset(Offset = "0x18")]
		internal SlotDatabase _003CslotDB_003E__0;

		[Token(Token = "0x40035C1")]
		[FieldOffset(Offset = "0x20")]
		internal List<string> _003CslotIds_003E__0;

		[Token(Token = "0x40035C2")]
		[FieldOffset(Offset = "0x28")]
		internal List<string>.Enumerator _0024locvar0;

		[Token(Token = "0x40035C3")]
		[FieldOffset(Offset = "0x40")]
		internal string _003CslotId_003E__1;

		[Token(Token = "0x40035C4")]
		[FieldOffset(Offset = "0x48")]
		internal CollectionsDatabase _003CslotCollections_003E__2;

		[Token(Token = "0x40035C5")]
		[FieldOffset(Offset = "0x50")]
		internal FSM_LobbyState _0024this;

		[Token(Token = "0x40035C6")]
		[FieldOffset(Offset = "0x58")]
		internal object _0024current;

		[Token(Token = "0x40035C7")]
		[FieldOffset(Offset = "0x60")]
		internal bool _0024disposing;

		[Token(Token = "0x40035C8")]
		[FieldOffset(Offset = "0x64")]
		internal int _0024PC;

		[Token(Token = "0x1700095F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004AC0")]
			[Address(RVA = "0x18F0DA4", Offset = "0x18F0DA4", VA = "0x18F0DA4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000960")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004AC1")]
			[Address(RVA = "0x18F0DAC", Offset = "0x18F0DAC", VA = "0x18F0DAC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004ABE")]
		[Address(RVA = "0x18EEED0", Offset = "0x18EEED0", VA = "0x18EEED0")]
		[DebuggerHidden]
		public _003CPreloadTasks_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004ABF")]
		[Address(RVA = "0x18F0A58", Offset = "0x18F0A58", VA = "0x18F0A58", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004AC2")]
		[Address(RVA = "0x18F0DB4", Offset = "0x18F0DB4", VA = "0x18F0DB4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004AC3")]
		[Address(RVA = "0x18F0E2C", Offset = "0x18F0E2C", VA = "0x18F0E2C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AD8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820190", Offset = "0x820190")]
	private sealed class _003CSaveInTransition_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000AD9")]
		private sealed class _003CSaveInTransition_003Ec__AnonStorey2
		{
			[Token(Token = "0x40035CF")]
			[FieldOffset(Offset = "0x10")]
			internal bool saveDone;

			[Token(Token = "0x6004ACB")]
			[Address(RVA = "0x18F116C", Offset = "0x18F116C", VA = "0x18F116C")]
			public _003CSaveInTransition_003Ec__AnonStorey2()
			{
			}

			[Token(Token = "0x6004ACC")]
			[Address(RVA = "0x18F1274", Offset = "0x18F1274", VA = "0x18F1274")]
			internal void _003C_003Em__0(bool success, RequestErrorCode errorCode)
			{
			}
		}

		[Token(Token = "0x40035C9")]
		[FieldOffset(Offset = "0x10")]
		internal string scene;

		[Token(Token = "0x40035CA")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40035CB")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40035CC")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x40035CD")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x40035CE")]
		[FieldOffset(Offset = "0x28")]
		private _003CSaveInTransition_003Ec__AnonStorey2 _0024locvar0;

		[Token(Token = "0x17000961")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004AC6")]
			[Address(RVA = "0x18F1174", Offset = "0x18F1174", VA = "0x18F1174", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000962")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004AC7")]
			[Address(RVA = "0x18F117C", Offset = "0x18F117C", VA = "0x18F117C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004AC4")]
		[Address(RVA = "0x18EEF44", Offset = "0x18EEF44", VA = "0x18EEF44")]
		[DebuggerHidden]
		public _003CSaveInTransition_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004AC5")]
		[Address(RVA = "0x18F0E90", Offset = "0x18F0E90", VA = "0x18F0E90", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004AC8")]
		[Address(RVA = "0x18F1184", Offset = "0x18F1184", VA = "0x18F1184", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004AC9")]
		[Address(RVA = "0x18F1198", Offset = "0x18F1198", VA = "0x18F1198", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004ACA")]
		[Address(RVA = "0x18F11FC", Offset = "0x18F11FC", VA = "0x18F11FC")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x4000718")]
	[FieldOffset(Offset = "0x38")]
	private SimpleRoutine _tutorialRoutine;

	[Token(Token = "0x4000719")]
	[FieldOffset(Offset = "0x40")]
	private Transition _noneTransition;

	[Token(Token = "0x400071A")]
	[FieldOffset(Offset = "0x58")]
	private bool _loggedInOrOut;

	[Token(Token = "0x400071B")]
	[FieldOffset(Offset = "0x60")]
	private string _sceneId;

	[Token(Token = "0x400071C")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8200F0", Offset = "0x8200F0")]
	private static UnityAction _003C_003Ef__am_0024cache0;

	[Token(Token = "0x60007BC")]
	[Address(RVA = "0x18EE354", Offset = "0x18EE354", VA = "0x18EE354")]
	public FSM_LobbyState()
	{
	}

	[Token(Token = "0x60007BD")]
	[Address(RVA = "0x18EE3D0", Offset = "0x18EE3D0", VA = "0x18EE3D0", Slot = "5")]
	public override void OnEnter(object[] aArgs)
	{
	}

	[Token(Token = "0x60007BE")]
	[Address(RVA = "0x18EEA08", Offset = "0x18EEA08", VA = "0x18EEA08")]
	[DebuggerHidden]
	private IEnumerator PreloadTasks(string sceneId)
	{
		return null;
	}

	[Token(Token = "0x60007BF")]
	[Address(RVA = "0x18EEED8", Offset = "0x18EEED8", VA = "0x18EEED8")]
	[DebuggerHidden]
	private IEnumerator SaveInTransition(string scene)
	{
		return null;
	}

	[Token(Token = "0x60007C0")]
	[Address(RVA = "0x18EEF4C", Offset = "0x18EEF4C", VA = "0x18EEF4C", Slot = "6")]
	public override void OnExit()
	{
	}

	[Token(Token = "0x60007C1")]
	[Address(RVA = "0x18EF2E4", Offset = "0x18EF2E4", VA = "0x18EF2E4")]
	private void OnApplicationPause(bool pause)
	{
	}

	[Token(Token = "0x60007C2")]
	[Address(RVA = "0x18EF2E8", Offset = "0x18EF2E8", VA = "0x18EF2E8")]
	private void OnApplicationFocus(bool focus)
	{
	}

	[Token(Token = "0x60007C3")]
	[Address(RVA = "0x18EF2EC", Offset = "0x18EF2EC", VA = "0x18EF2EC", Slot = "7")]
	public override Transition EvaluateTransitions()
	{
		return default;
	}

	[Token(Token = "0x60007C4")]
	[Address(RVA = "0x18EF300", Offset = "0x18EF300", VA = "0x18EF300", Slot = "8")]
	public override void PerformStateActions(float aDeltaTime)
	{
	}

	[Token(Token = "0x60007C5")]
	[Address(RVA = "0x18EF3A4", Offset = "0x18EF3A4", VA = "0x18EF3A4")]
	private void LoadLobbyComplete(string sceneId)
	{
	}

	[Token(Token = "0x60007C6")]
	[Address(RVA = "0x18EFAB8", Offset = "0x18EFAB8", VA = "0x18EFAB8")]
	private void SetCameraTarget(string sceneId, NavigationSources navigationSource)
	{
	}

	[Token(Token = "0x60007C7")]
	[Address(RVA = "0x18F03DC", Offset = "0x18F03DC", VA = "0x18F03DC")]
	private bool IsCurrentWorldAfterPreviousOne(string currentWorldId, string previousWorldId)
	{
		return default;
	}

	[Token(Token = "0x60007C8")]
	[Address(RVA = "0x18F06CC", Offset = "0x18F06CC", VA = "0x18F06CC")]
	private void TransitionComplete()
	{
	}

	[Token(Token = "0x60007C9")]
	[Address(RVA = "0x18F0934", Offset = "0x18F0934", VA = "0x18F0934")]
	private void RateAppPopupCheck()
	{
	}

	[Token(Token = "0x60007CA")]
	[Address(RVA = "0x18EEA94", Offset = "0x18EEA94", VA = "0x18EEA94")]
	private bool ExpiredAppCheck()
	{
		return default;
	}

	[Token(Token = "0x60007CB")]
	[Address(RVA = "0x18F0A08", Offset = "0x18F0A08", VA = "0x18F0A08")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820120", Offset = "0x820120")]
	private static void _003CExpiredAppCheck_003Em__0()
	{
	}
}
