using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200014F")]
public class EllenTubeLobbySlotButton : MonoBehaviour
{
	[Token(Token = "0x2000AA6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81EBB4", Offset = "0x81EBB4")]
	private sealed class _003CWaitAndDeleteToolTip_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40034E0")]
		[FieldOffset(Offset = "0x10")]
		internal Animator _003Canimator_003E__0;

		[Token(Token = "0x40034E1")]
		[FieldOffset(Offset = "0x18")]
		internal string AnimStateName;

		[Token(Token = "0x40034E2")]
		[FieldOffset(Offset = "0x20")]
		internal EllenTubeLobbySlotButton _0024this;

		[Token(Token = "0x40034E3")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40034E4")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40034E5")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000931")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60049F9")]
			[Address(RVA = "0x9384D4", Offset = "0x9384D4", VA = "0x9384D4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000932")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60049FA")]
			[Address(RVA = "0x9384DC", Offset = "0x9384DC", VA = "0x9384DC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60049F7")]
		[Address(RVA = "0x9383A8", Offset = "0x9383A8", VA = "0x9383A8")]
		[DebuggerHidden]
		public _003CWaitAndDeleteToolTip_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60049F8")]
		[Address(RVA = "0x9383B0", Offset = "0x9383B0", VA = "0x9383B0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60049FB")]
		[Address(RVA = "0x9384E4", Offset = "0x9384E4", VA = "0x9384E4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60049FC")]
		[Address(RVA = "0x9384F8", Offset = "0x9384F8", VA = "0x9384F8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40005D7")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _insufficientPointsToolTip;

	[Token(Token = "0x40005D8")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Animator _lobbySlotAnimator;

	[Token(Token = "0x40005D9")]
	private const string _kOpenEllenPointsToolTipTrigger = "OpenIt";

	[Token(Token = "0x40005DA")]
	private const string _kOutOfOrderAnimatorStateName = "OutOfOrder";

	[Token(Token = "0x40005DB")]
	private const string _kCloseStateName = "Close";

	[Token(Token = "0x6000689")]
	[Address(RVA = "0x9381BC", Offset = "0x9381BC", VA = "0x9381BC")]
	public EllenTubeLobbySlotButton()
	{
	}

	[Token(Token = "0x600068A")]
	[Address(RVA = "0x9381C4", Offset = "0x9381C4", VA = "0x9381C4")]
	public void ShowEllenPointsToolTip()
	{
	}

	[Token(Token = "0x600068B")]
	[Address(RVA = "0x9382BC", Offset = "0x9382BC", VA = "0x9382BC")]
	public void CloseToolTip()
	{
	}

	[Token(Token = "0x600068C")]
	[Address(RVA = "0x93831C", Offset = "0x93831C", VA = "0x93831C")]
	[DebuggerHidden]
	private IEnumerator WaitAndDeleteToolTip(string AnimStateName)
	{
		return null;
	}
}
