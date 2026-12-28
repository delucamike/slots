using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000223")]
public class DoubleDownFeatureHandler : MultipleWinHandlerBase
{
	[Token(Token = "0x2000B40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x827358", Offset = "0x827358")]
	private sealed class _003CDisplayMultipleWinPanel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037A6")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x40037A7")]
		[FieldOffset(Offset = "0x18")]
		internal DoubleDownFeatureHandler _0024this;

		[Token(Token = "0x40037A8")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40037A9")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40037AA")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009E7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CB0")]
			[Address(RVA = "0x92E8D8", Offset = "0x92E8D8", VA = "0x92E8D8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009E8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CB1")]
			[Address(RVA = "0x92E8E0", Offset = "0x92E8E0", VA = "0x92E8E0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CAE")]
		[Address(RVA = "0x92E638", Offset = "0x92E638", VA = "0x92E638")]
		[DebuggerHidden]
		public _003CDisplayMultipleWinPanel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004CAF")]
		[Address(RVA = "0x92E6D4", Offset = "0x92E6D4", VA = "0x92E6D4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CB2")]
		[Address(RVA = "0x92E8E8", Offset = "0x92E8E8", VA = "0x92E8E8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CB3")]
		[Address(RVA = "0x92E8FC", Offset = "0x92E8FC", VA = "0x92E8FC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B41")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8273B8", Offset = "0x8273B8")]
	private sealed class _003CWaitForDisplayPayout_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037AB")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x40037AC")]
		[FieldOffset(Offset = "0x18")]
		internal long _003CtotalWin_003E__0;

		[Token(Token = "0x40037AD")]
		[FieldOffset(Offset = "0x20")]
		internal long _003CdoubleWinAmount_003E__0;

		[Token(Token = "0x40037AE")]
		[FieldOffset(Offset = "0x28")]
		internal long _003CcurrentAmount_003E__0;

		[Token(Token = "0x40037AF")]
		[FieldOffset(Offset = "0x30")]
		internal float _003CdeltaAmount_003E__0;

		[Token(Token = "0x40037B0")]
		[FieldOffset(Offset = "0x34")]
		internal float _003Ctimer_003E__0;

		[Token(Token = "0x40037B1")]
		[FieldOffset(Offset = "0x38")]
		internal bool _003CisBigWinAnimTriggered_003E__0;

		[Token(Token = "0x40037B2")]
		[FieldOffset(Offset = "0x40")]
		internal DoubleDownFeatureHandler _0024this;

		[Token(Token = "0x40037B3")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x40037B4")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x40037B5")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x170009E9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CB6")]
			[Address(RVA = "0x92EFDC", Offset = "0x92EFDC", VA = "0x92EFDC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009EA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CB7")]
			[Address(RVA = "0x92EFE4", Offset = "0x92EFE4", VA = "0x92EFE4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CB4")]
		[Address(RVA = "0x92E6CC", Offset = "0x92E6CC", VA = "0x92E6CC")]
		[DebuggerHidden]
		public _003CWaitForDisplayPayout_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004CB5")]
		[Address(RVA = "0x92E960", Offset = "0x92E960", VA = "0x92E960", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CB8")]
		[Address(RVA = "0x92EFEC", Offset = "0x92EFEC", VA = "0x92EFEC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CB9")]
		[Address(RVA = "0x92F000", Offset = "0x92F000", VA = "0x92F000", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000C08")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private string _bigWinAnimTrigger;

	[Token(Token = "0x4000C09")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private float _bigWinAnimDelay;

	[Token(Token = "0x4000C0A")]
	[FieldOffset(Offset = "0x80")]
	private DoublePayoutPanel _doubleWinPanel;

	[Token(Token = "0x4000C0B")]
	[FieldOffset(Offset = "0x88")]
	private Animator _doubleWinPanelAnimator;

	[Token(Token = "0x4000C0C")]
	private const int kDefaultLargestWinThrehold = 10;

	[Token(Token = "0x4000C0D")]
	private const int kDefaultSmallestWinThrehold = 5;

	[Token(Token = "0x6000DA4")]
	[Address(RVA = "0x92E49C", Offset = "0x92E49C", VA = "0x92E49C")]
	public DoubleDownFeatureHandler()
	{
	}

	[Token(Token = "0x6000DA5")]
	[Address(RVA = "0x92E4FC", Offset = "0x92E4FC", VA = "0x92E4FC", Slot = "7")]
	protected override void OnAwake()
	{
	}

	[Token(Token = "0x6000DA6")]
	[Address(RVA = "0x92E59C", Offset = "0x92E59C", VA = "0x92E59C", Slot = "9")]
	protected override int GetLargestWinThrehold()
	{
		return default;
	}

	[Token(Token = "0x6000DA7")]
	[Address(RVA = "0x92E5A4", Offset = "0x92E5A4", VA = "0x92E5A4", Slot = "10")]
	protected override int GetSmallestWinThrehold()
	{
		return default;
	}

	[Token(Token = "0x6000DA8")]
	[Address(RVA = "0x92E5AC", Offset = "0x92E5AC", VA = "0x92E5AC", Slot = "8")]
	[DebuggerHidden]
	protected override IEnumerator DisplayMultipleWinPanel(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000DA9")]
	[Address(RVA = "0x92E640", Offset = "0x92E640", VA = "0x92E640")]
	[DebuggerHidden]
	private IEnumerator WaitForDisplayPayout(SpinOutcome spinResult)
	{
		return null;
	}
}
