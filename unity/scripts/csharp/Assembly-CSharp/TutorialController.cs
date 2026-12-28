using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Token(Token = "0x20004C4")]
public class TutorialController : MonoBehaviour
{
	[Token(Token = "0x2000D94")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840E64", Offset = "0x840E64")]
	private sealed class _003CLaunchTutorialSequenceInLobby_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400440B")]
		[FieldOffset(Offset = "0x10")]
		internal TutorialController _0024this;

		[Token(Token = "0x400440C")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400440D")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400440E")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000D21")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600581D")]
			[Address(RVA = "0x8D818C", Offset = "0x8D818C", VA = "0x8D818C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D22")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600581E")]
			[Address(RVA = "0x8D8194", Offset = "0x8D8194", VA = "0x8D8194", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600581B")]
		[Address(RVA = "0x8D7244", Offset = "0x8D7244", VA = "0x8D7244")]
		[DebuggerHidden]
		public _003CLaunchTutorialSequenceInLobby_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600581C")]
		[Address(RVA = "0x8D7E1C", Offset = "0x8D7E1C", VA = "0x8D7E1C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600581F")]
		[Address(RVA = "0x8D819C", Offset = "0x8D819C", VA = "0x8D819C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005820")]
		[Address(RVA = "0x8D81B0", Offset = "0x8D81B0", VA = "0x8D81B0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D95")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840EC4", Offset = "0x840EC4")]
	private sealed class _003CDelayedSlotUnlock_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400440F")]
		[FieldOffset(Offset = "0x10")]
		internal TutorialOverlayPanel _003Cpanel_003E__0;

		[Token(Token = "0x4004410")]
		[FieldOffset(Offset = "0x18")]
		internal ScrollRect _003Cscroll_003E__0;

		[Token(Token = "0x4004411")]
		[FieldOffset(Offset = "0x20")]
		internal TutorialPanel _003C_tutorialPanel_003E__0;

		[Token(Token = "0x4004412")]
		[FieldOffset(Offset = "0x28")]
		internal TutorialController _0024this;

		[Token(Token = "0x4004413")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004414")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4004415")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000D23")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005823")]
			[Address(RVA = "0x8D7D94", Offset = "0x8D7D94", VA = "0x8D7D94", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D24")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005824")]
			[Address(RVA = "0x8D7D9C", Offset = "0x8D7D9C", VA = "0x8D7D9C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005821")]
		[Address(RVA = "0x8D743C", Offset = "0x8D743C", VA = "0x8D743C")]
		[DebuggerHidden]
		public _003CDelayedSlotUnlock_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005822")]
		[Address(RVA = "0x8D7774", Offset = "0x8D7774", VA = "0x8D7774", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005825")]
		[Address(RVA = "0x8D7DA4", Offset = "0x8D7DA4", VA = "0x8D7DA4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005826")]
		[Address(RVA = "0x8D7DB8", Offset = "0x8D7DB8", VA = "0x8D7DB8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001D27")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private LobbySlotButton _slotUnlock;

	[Token(Token = "0x4001D28")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private SoftAutoScroll _autoScroll;

	[Token(Token = "0x4001D29")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject _vfxSlotUnlock;

	[Token(Token = "0x4001D2A")]
	[FieldOffset(Offset = "0x30")]
	private TutorialTip _tip;

	[Token(Token = "0x4001D2B")]
	[FieldOffset(Offset = "0x38")]
	private bool _shouldShowTutorialTips;

	[Token(Token = "0x4001D2C")]
	[FieldOffset(Offset = "0x40")]
	private EventSystem _currentEventSystem;

	[Token(Token = "0x6001DC8")]
	[Address(RVA = "0x8D6E7C", Offset = "0x8D6E7C", VA = "0x8D6E7C")]
	public TutorialController()
	{
	}

	[Token(Token = "0x6001DC9")]
	[Address(RVA = "0x8D6E84", Offset = "0x8D6E84", VA = "0x8D6E84")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001DCA")]
	[Address(RVA = "0x8D6FAC", Offset = "0x8D6FAC", VA = "0x8D6FAC")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001DCB")]
	[Address(RVA = "0x8D71D8", Offset = "0x8D71D8", VA = "0x8D71D8")]
	[DebuggerHidden]
	public IEnumerator LaunchTutorialSequenceInLobby()
	{
		return null;
	}

	[Token(Token = "0x6001DCC")]
	[Address(RVA = "0x8D724C", Offset = "0x8D724C", VA = "0x8D724C")]
	private void UnlockAndShowTipOnFirstSlot()
	{
	}

	[Token(Token = "0x6001DCD")]
	[Address(RVA = "0x8D73C0", Offset = "0x8D73C0", VA = "0x8D73C0")]
	[DebuggerHidden]
	private IEnumerator DelayedSlotUnlock()
	{
		return null;
	}

	[Token(Token = "0x6001DCE")]
	[Address(RVA = "0x8D7444", Offset = "0x8D7444", VA = "0x8D7444")]
	private void OnIntroCompleted()
	{
	}

	[Token(Token = "0x6001DCF")]
	[Address(RVA = "0x8D7590", Offset = "0x8D7590", VA = "0x8D7590")]
	private void RefreshTips()
	{
	}
}
