using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Hsm;
using Il2CppDummyDll;

[Token(Token = "0x2000184")]
public class FSM_InitialBetState : StateT<GameFlowManager, FSMStateData>
{
	[Token(Token = "0x2000AD5")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820030", Offset = "0x820030")]
	private sealed class _003CWaitForPopupsThenLaunchSequence_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40035B5")]
		[FieldOffset(Offset = "0x10")]
		internal MetaFeature _003CmetaFeature_003E__1;

		[Token(Token = "0x40035B6")]
		[FieldOffset(Offset = "0x18")]
		internal FSM_InitialBetState _0024this;

		[Token(Token = "0x40035B7")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40035B8")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40035B9")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x1700095B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004AB4")]
			[Address(RVA = "0x18EE2CC", Offset = "0x18EE2CC", VA = "0x18EE2CC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700095C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004AB5")]
			[Address(RVA = "0x18EE2D4", Offset = "0x18EE2D4", VA = "0x18EE2D4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004AB2")]
		[Address(RVA = "0x18EDAD4", Offset = "0x18EDAD4", VA = "0x18EDAD4")]
		[DebuggerHidden]
		public _003CWaitForPopupsThenLaunchSequence_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004AB3")]
		[Address(RVA = "0x18EDDE4", Offset = "0x18EDDE4", VA = "0x18EDDE4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004AB6")]
		[Address(RVA = "0x18EE2DC", Offset = "0x18EE2DC", VA = "0x18EE2DC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004AB7")]
		[Address(RVA = "0x18EE2F0", Offset = "0x18EE2F0", VA = "0x18EE2F0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AD6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820090", Offset = "0x820090")]
	private sealed class _003CLaunchIntroSequenceCoroutine_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40035BA")]
		[FieldOffset(Offset = "0x10")]
		internal MetaFeature _003CmetaFeature_003E__1;

		[Token(Token = "0x40035BB")]
		[FieldOffset(Offset = "0x18")]
		internal FSM_InitialBetState _0024this;

		[Token(Token = "0x40035BC")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40035BD")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40035BE")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x1700095D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004ABA")]
			[Address(RVA = "0x18EDD5C", Offset = "0x18EDD5C", VA = "0x18EDD5C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700095E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004ABB")]
			[Address(RVA = "0x18EDD64", Offset = "0x18EDD64", VA = "0x18EDD64", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004AB8")]
		[Address(RVA = "0x18EDADC", Offset = "0x18EDADC", VA = "0x18EDADC")]
		[DebuggerHidden]
		public _003CLaunchIntroSequenceCoroutine_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004AB9")]
		[Address(RVA = "0x18EDAE4", Offset = "0x18EDAE4", VA = "0x18EDAE4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004ABC")]
		[Address(RVA = "0x18EDD6C", Offset = "0x18EDD6C", VA = "0x18EDD6C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004ABD")]
		[Address(RVA = "0x18EDD80", Offset = "0x18EDD80", VA = "0x18EDD80", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000712")]
	[FieldOffset(Offset = "0x0")]
	public static Func<IEnumerator> WaitForSlotSpecificIntroSequence;

	[Token(Token = "0x4000713")]
	[FieldOffset(Offset = "0x38")]
	private SlotMachine _currentSlotMachine;

	[Token(Token = "0x4000714")]
	[FieldOffset(Offset = "0x40")]
	private FreeSpinBonus[] _freeSpinCtrls;

	[Token(Token = "0x4000715")]
	[FieldOffset(Offset = "0x48")]
	private bool _goToSpinningState;

	[Token(Token = "0x4000716")]
	[FieldOffset(Offset = "0x50")]
	private Transition _noneTransition;

	[Token(Token = "0x4000717")]
	[FieldOffset(Offset = "0x68")]
	private bool _hasSpentLastFreebieSpin;

	[Token(Token = "0x60007B4")]
	[Address(RVA = "0x18ED1AC", Offset = "0x18ED1AC", VA = "0x18ED1AC")]
	public FSM_InitialBetState()
	{
	}

	[Token(Token = "0x60007B5")]
	[Address(RVA = "0x18ED1FC", Offset = "0x18ED1FC", VA = "0x18ED1FC", Slot = "5")]
	public override void OnEnter(object[] aArgs)
	{
	}

	[Token(Token = "0x60007B6")]
	[Address(RVA = "0x18ED854", Offset = "0x18ED854", VA = "0x18ED854", Slot = "6")]
	public override void OnExit()
	{
	}

	[Token(Token = "0x60007B7")]
	[Address(RVA = "0x18ED928", Offset = "0x18ED928", VA = "0x18ED928", Slot = "7")]
	public override Transition EvaluateTransitions()
	{
		return default;
	}

	[Token(Token = "0x60007B8")]
	[Address(RVA = "0x18ED7D4", Offset = "0x18ED7D4", VA = "0x18ED7D4")]
	private void LaunchIntroSequence()
	{
	}

	[Token(Token = "0x60007B9")]
	[Address(RVA = "0x18ED768", Offset = "0x18ED768", VA = "0x18ED768")]
	[DebuggerHidden]
	private IEnumerator WaitForPopupsThenLaunchSequence()
	{
		return null;
	}

	[Token(Token = "0x60007BA")]
	[Address(RVA = "0x18EDA68", Offset = "0x18EDA68", VA = "0x18EDA68")]
	[DebuggerHidden]
	private IEnumerator LaunchIntroSequenceCoroutine()
	{
		return null;
	}

	[Token(Token = "0x60007BB")]
	[Address(RVA = "0x18ED504", Offset = "0x18ED504", VA = "0x18ED504")]
	private bool ExpiredAppCheck()
	{
		return default;
	}
}
