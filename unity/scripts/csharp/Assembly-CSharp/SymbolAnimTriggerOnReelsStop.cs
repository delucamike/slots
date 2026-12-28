using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000315")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x8312CC", Offset = "0x8312CC")]
public class SymbolAnimTriggerOnReelsStop : MonoBehaviour, IEnterSectionHandler, IStartSpinHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000C43")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831380", Offset = "0x831380")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D73")]
		[FieldOffset(Offset = "0x10")]
		internal SymbolAnimTriggerOnReelsStop _0024this;

		[Token(Token = "0x4003D74")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003D75")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D76")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B4F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005194")]
			[Address(RVA = "0xA489F4", Offset = "0xA489F4", VA = "0xA489F4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B50")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005195")]
			[Address(RVA = "0xA489FC", Offset = "0xA489FC", VA = "0xA489FC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005192")]
		[Address(RVA = "0xA48430", Offset = "0xA48430", VA = "0xA48430")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005193")]
		[Address(RVA = "0xA489B8", Offset = "0xA489B8", VA = "0xA489B8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005196")]
		[Address(RVA = "0xA48A04", Offset = "0xA48A04", VA = "0xA48A04", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005197")]
		[Address(RVA = "0xA48A08", Offset = "0xA48A08", VA = "0xA48A08", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C44")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8313E0", Offset = "0x8313E0")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D77")]
		[FieldOffset(Offset = "0x10")]
		internal SymbolAnimTriggerOnReelsStop _0024this;

		[Token(Token = "0x4003D78")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003D79")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D7A")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B51")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600519A")]
			[Address(RVA = "0xA48B3C", Offset = "0xA48B3C", VA = "0xA48B3C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B52")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600519B")]
			[Address(RVA = "0xA48B44", Offset = "0xA48B44", VA = "0xA48B44", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005198")]
		[Address(RVA = "0xA484A4", Offset = "0xA484A4", VA = "0xA484A4")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005199")]
		[Address(RVA = "0xA48A6C", Offset = "0xA48A6C", VA = "0xA48A6C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600519C")]
		[Address(RVA = "0xA48B4C", Offset = "0xA48B4C", VA = "0xA48B4C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600519D")]
		[Address(RVA = "0xA48B60", Offset = "0xA48B60", VA = "0xA48B60", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001210")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _onReelStopAnimTriggerName;

	[Token(Token = "0x4001211")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _onReelStopAnimStateName;

	[Token(Token = "0x4001212")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private float _delayAfterSpinStop;

	[Token(Token = "0x4001213")]
	[FieldOffset(Offset = "0x30")]
	private Reel[] _reels;

	[Token(Token = "0x4001214")]
	[FieldOffset(Offset = "0x38")]
	private bool _hasJustEnteredSection;

	[Token(Token = "0x4001215")]
	[FieldOffset(Offset = "0x40")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x600130F")]
	[Address(RVA = "0xA47F44", Offset = "0xA47F44", VA = "0xA47F44")]
	public SymbolAnimTriggerOnReelsStop()
	{
	}

	[Token(Token = "0x6001310")]
	[Address(RVA = "0xA47F54", Offset = "0xA47F54", VA = "0xA47F54")]
	private void Start()
	{
	}

	[Token(Token = "0x6001311")]
	[Address(RVA = "0xA481A4", Offset = "0xA481A4", VA = "0xA481A4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001312")]
	[Address(RVA = "0xA483B8", Offset = "0xA483B8", VA = "0xA483B8", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6001313")]
	[Address(RVA = "0xA483C4", Offset = "0xA483C4", VA = "0xA483C4", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001314")]
	[Address(RVA = "0xA48438", Offset = "0xA48438", VA = "0xA48438", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001315")]
	[Address(RVA = "0xA484AC", Offset = "0xA484AC", VA = "0xA484AC")]
	public void OnCellSwapOutHandler(CellController cellController)
	{
	}

	[Token(Token = "0x6001316")]
	[Address(RVA = "0xA48608", Offset = "0xA48608", VA = "0xA48608")]
	public void OnCellSwapInHandler(CellController cellController)
	{
	}

	[Token(Token = "0x6001317")]
	[Address(RVA = "0xA4876C", Offset = "0xA4876C", VA = "0xA4876C")]
	private void OnReelStop(int reelId)
	{
	}

	[Token(Token = "0x6001318")]
	[Address(RVA = "0xA489B0", Offset = "0xA489B0", VA = "0xA489B0", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
