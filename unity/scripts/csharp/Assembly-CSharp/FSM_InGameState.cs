using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Hsm;
using Il2CppDummyDll;

[Token(Token = "0x2000183")]
public class FSM_InGameState : StateT<GameFlowManager, FSMStateData>
{
	[Token(Token = "0x2000AD4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FFB0", Offset = "0x81FFB0")]
	private sealed class _003CPreloadTasks_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40035B2")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x40035B3")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x40035B4")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x17000959")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004AAE")]
			[Address(RVA = "0x18ED124", Offset = "0x18ED124", VA = "0x18ED124", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700095A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004AAF")]
			[Address(RVA = "0x18ED12C", Offset = "0x18ED12C", VA = "0x18ED12C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004AAC")]
		[Address(RVA = "0x18ECB98", Offset = "0x18ECB98", VA = "0x18ECB98")]
		[DebuggerHidden]
		public _003CPreloadTasks_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004AAD")]
		[Address(RVA = "0x18ED0C4", Offset = "0x18ED0C4", VA = "0x18ED0C4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004AB0")]
		[Address(RVA = "0x18ED134", Offset = "0x18ED134", VA = "0x18ED134", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004AB1")]
		[Address(RVA = "0x18ED148", Offset = "0x18ED148", VA = "0x18ED148", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400070F")]
	[FieldOffset(Offset = "0x38")]
	private Transition _nextTransition;

	[Token(Token = "0x4000710")]
	[FieldOffset(Offset = "0x50")]
	private bool _isWaitingForResponse;

	[Token(Token = "0x4000711")]
	[FieldOffset(Offset = "0x51")]
	private bool _loggedInOrOut;

	[Token(Token = "0x60007AC")]
	[Address(RVA = "0x18EBC44", Offset = "0x18EBC44", VA = "0x18EBC44")]
	public FSM_InGameState()
	{
	}

	[Token(Token = "0x60007AD")]
	[Address(RVA = "0x18EBCC0", Offset = "0x18EBCC0", VA = "0x18EBCC0", Slot = "4")]
	public override void OnEnter()
	{
	}

	[Token(Token = "0x60007AE")]
	[Address(RVA = "0x18ECB3C", Offset = "0x18ECB3C", VA = "0x18ECB3C")]
	[DebuggerHidden]
	private IEnumerator PreloadTasks(string sceneId)
	{
		return null;
	}

	[Token(Token = "0x60007AF")]
	[Address(RVA = "0x18ECBA0", Offset = "0x18ECBA0", VA = "0x18ECBA0", Slot = "6")]
	public override void OnExit()
	{
	}

	[Token(Token = "0x60007B0")]
	[Address(RVA = "0x18ECD78", Offset = "0x18ECD78", VA = "0x18ECD78", Slot = "7")]
	public override Transition EvaluateTransitions()
	{
		return default;
	}

	[Token(Token = "0x60007B1")]
	[Address(RVA = "0x18ECDE0", Offset = "0x18ECDE0", VA = "0x18ECDE0")]
	private void OnGoToLobby(string sceneId)
	{
	}

	[Token(Token = "0x60007B2")]
	[Address(RVA = "0x18ECF80", Offset = "0x18ECF80", VA = "0x18ECF80")]
	private void OnGoToSlot(string sceneId)
	{
	}

	[Token(Token = "0x60007B3")]
	[Address(RVA = "0x18EC8D8", Offset = "0x18EC8D8", VA = "0x18EC8D8")]
	private bool ExpiredAppCheck()
	{
		return default;
	}
}
