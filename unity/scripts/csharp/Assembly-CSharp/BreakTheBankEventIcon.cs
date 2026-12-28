using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000353")]
public class BreakTheBankEventIcon : SpecialEventIcon
{
	[Token(Token = "0x2000CB6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835130", Offset = "0x835130")]
	private sealed class _003CWaitForAnimatorThenShowBetWidget_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F6E")]
		[FieldOffset(Offset = "0x10")]
		internal BreakTheBankEventIcon _0024this;

		[Token(Token = "0x4003F6F")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003F70")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F71")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000BE1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60053B5")]
			[Address(RVA = "0xA5B670", Offset = "0xA5B670", VA = "0xA5B670", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BE2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60053B6")]
			[Address(RVA = "0xA5B678", Offset = "0xA5B678", VA = "0xA5B678", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60053B3")]
		[Address(RVA = "0xA5B4D8", Offset = "0xA5B4D8", VA = "0xA5B4D8")]
		[DebuggerHidden]
		public _003CWaitForAnimatorThenShowBetWidget_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60053B4")]
		[Address(RVA = "0xA5B4E0", Offset = "0xA5B4E0", VA = "0xA5B4E0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60053B7")]
		[Address(RVA = "0xA5B680", Offset = "0xA5B680", VA = "0xA5B680", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60053B8")]
		[Address(RVA = "0xA5B694", Offset = "0xA5B694", VA = "0xA5B694", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60053B9")]
		[Address(RVA = "0xA5B6F8", Offset = "0xA5B6F8", VA = "0xA5B6F8")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x4001440")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _showBreakTheBankAnimTrigger;

	[Token(Token = "0x4001441")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _hideBreakTheBankAnimTrigger;

	[Token(Token = "0x4001442")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Animator _animator;

	[Token(Token = "0x4001443")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private GameObject _breakTheBankGroup;

	[Token(Token = "0x4001444")]
	private const string _kTimesUpLocalizationKey = "Label_TimesUp";

	[Token(Token = "0x4001445")]
	private const string _kBigWinEffectTarget = "BigWin";

	[Token(Token = "0x4001446")]
	[FieldOffset(Offset = "0x60")]
	private SimpleRoutine _showWidgetRoutine;

	[Token(Token = "0x4001447")]
	[FieldOffset(Offset = "0x68")]
	private string _eventId;

	[Token(Token = "0x600152D")]
	[Address(RVA = "0x1972B10", Offset = "0x1972B10", VA = "0x1972B10")]
	public BreakTheBankEventIcon()
	{
	}

	[Token(Token = "0x600152E")]
	[Address(RVA = "0x1972B78", Offset = "0x1972B78", VA = "0x1972B78", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x600152F")]
	[Address(RVA = "0x1972D1C", Offset = "0x1972D1C", VA = "0x1972D1C", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001530")]
	[Address(RVA = "0x1972EC0", Offset = "0x1972EC0", VA = "0x1972EC0")]
	private void OnUserLoaded()
	{
	}

	[Token(Token = "0x6001531")]
	[Address(RVA = "0x1972FE0", Offset = "0x1972FE0", VA = "0x1972FE0", Slot = "8")]
	protected override void ShowFeedback(string eventId)
	{
	}

	[Token(Token = "0x6001532")]
	[Address(RVA = "0x197322C", Offset = "0x197322C", VA = "0x197322C", Slot = "9")]
	protected override void RemoveFeedback()
	{
	}

	[Token(Token = "0x6001533")]
	[Address(RVA = "0x1972FE8", Offset = "0x1972FE8", VA = "0x1972FE8")]
	private void ShowBigWinBetWidget()
	{
	}

	[Token(Token = "0x6001534")]
	[Address(RVA = "0x1973358", Offset = "0x1973358", VA = "0x1973358")]
	[DebuggerHidden]
	private IEnumerator WaitForAnimatorThenShowBetWidget()
	{
		return null;
	}

	[Token(Token = "0x6001535")]
	[Address(RVA = "0x1973230", Offset = "0x1973230", VA = "0x1973230")]
	private void ExpireBigWinBetWidget()
	{
	}

	[Token(Token = "0x6001536")]
	[Address(RVA = "0x19733C4", Offset = "0x19733C4", VA = "0x19733C4")]
	private SerializedSpecialEventsData.StackedSpecialEventEffect GetBigWinEffect(SpecialEvent specialEvent)
	{
		return null;
	}
}
