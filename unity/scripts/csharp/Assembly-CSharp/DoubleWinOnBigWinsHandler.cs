using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000224")]
public class DoubleWinOnBigWinsHandler : MultipleWinHandlerBase
{
	[Token(Token = "0x2000B42")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x827448", Offset = "0x827448")]
	private sealed class _003CDisplayMultipleWinPanel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037B6")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x40037B7")]
		[FieldOffset(Offset = "0x18")]
		internal DoubleWinOnBigWinsHandler _0024this;

		[Token(Token = "0x40037B8")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40037B9")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40037BA")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009EB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CBC")]
			[Address(RVA = "0x92F6F8", Offset = "0x92F6F8", VA = "0x92F6F8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009EC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CBD")]
			[Address(RVA = "0x92F700", Offset = "0x92F700", VA = "0x92F700", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CBA")]
		[Address(RVA = "0x92F458", Offset = "0x92F458", VA = "0x92F458")]
		[DebuggerHidden]
		public _003CDisplayMultipleWinPanel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004CBB")]
		[Address(RVA = "0x92F4F4", Offset = "0x92F4F4", VA = "0x92F4F4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CBE")]
		[Address(RVA = "0x92F708", Offset = "0x92F708", VA = "0x92F708", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CBF")]
		[Address(RVA = "0x92F71C", Offset = "0x92F71C", VA = "0x92F71C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B43")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8274A8", Offset = "0x8274A8")]
	private sealed class _003CWaitForIdleAndRollupCounter_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037BB")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x40037BC")]
		[FieldOffset(Offset = "0x18")]
		internal long _003CtotalWin_003E__0;

		[Token(Token = "0x40037BD")]
		[FieldOffset(Offset = "0x20")]
		internal long _003CdoubleWinAmount_003E__0;

		[Token(Token = "0x40037BE")]
		[FieldOffset(Offset = "0x28")]
		internal long _003CcurrentAmount_003E__0;

		[Token(Token = "0x40037BF")]
		[FieldOffset(Offset = "0x30")]
		internal float _003CdeltaAmount_003E__0;

		[Token(Token = "0x40037C0")]
		[FieldOffset(Offset = "0x34")]
		internal float _003Ctimer_003E__0;

		[Token(Token = "0x40037C1")]
		[FieldOffset(Offset = "0x38")]
		internal DoubleWinOnBigWinsHandler _0024this;

		[Token(Token = "0x40037C2")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x40037C3")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x40037C4")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x170009ED")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CC2")]
			[Address(RVA = "0x92FF50", Offset = "0x92FF50", VA = "0x92FF50", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009EE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CC3")]
			[Address(RVA = "0x92FF58", Offset = "0x92FF58", VA = "0x92FF58", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CC0")]
		[Address(RVA = "0x92F4EC", Offset = "0x92F4EC", VA = "0x92F4EC")]
		[DebuggerHidden]
		public _003CWaitForIdleAndRollupCounter_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004CC1")]
		[Address(RVA = "0x92F780", Offset = "0x92F780", VA = "0x92F780", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CC4")]
		[Address(RVA = "0x92FF60", Offset = "0x92FF60", VA = "0x92FF60", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CC5")]
		[Address(RVA = "0x92FF74", Offset = "0x92FF74", VA = "0x92FF74", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000C0E")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private string _doubleWinMinimumMultiplierValue;

	[Token(Token = "0x4000C0F")]
	[FieldOffset(Offset = "0x78")]
	private EncorePerformancePanel _doubleWinPanel;

	[Token(Token = "0x4000C10")]
	[FieldOffset(Offset = "0x80")]
	private Animator _doubleWinPanelAnimator;

	[Token(Token = "0x6000DAA")]
	[Address(RVA = "0x92F074", Offset = "0x92F074", VA = "0x92F074")]
	public DoubleWinOnBigWinsHandler()
	{
	}

	[Token(Token = "0x6000DAB")]
	[Address(RVA = "0x92F0CC", Offset = "0x92F0CC", VA = "0x92F0CC", Slot = "7")]
	protected override void OnAwake()
	{
	}

	[Token(Token = "0x6000DAC")]
	[Address(RVA = "0x92F2DC", Offset = "0x92F2DC", VA = "0x92F2DC", Slot = "9")]
	protected override int GetLargestWinThrehold()
	{
		return default;
	}

	[Token(Token = "0x6000DAD")]
	[Address(RVA = "0x92F2E4", Offset = "0x92F2E4", VA = "0x92F2E4", Slot = "10")]
	protected override int GetSmallestWinThrehold()
	{
		return default;
	}

	[Token(Token = "0x6000DAE")]
	[Address(RVA = "0x92F3CC", Offset = "0x92F3CC", VA = "0x92F3CC", Slot = "8")]
	[DebuggerHidden]
	protected override IEnumerator DisplayMultipleWinPanel(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000DAF")]
	[Address(RVA = "0x92F460", Offset = "0x92F460", VA = "0x92F460")]
	[DebuggerHidden]
	private IEnumerator WaitForIdleAndRollupCounter(SpinOutcome spinResult)
	{
		return null;
	}
}
