using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200033A")]
public class WildReelsAnimationHandler : MonoBehaviour, IVirtualStopsHandler, ISpinHandler
{
	[Token(Token = "0x2000C8F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833B00", Offset = "0x833B00")]
	private sealed class _003CHandleVirtualStops_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003E99")]
		[FieldOffset(Offset = "0x10")]
		internal SpinController _003CspinController_003E__0;

		[Token(Token = "0x4003E9A")]
		[FieldOffset(Offset = "0x18")]
		internal SlotMachine _003CslotMachine_003E__0;

		[Token(Token = "0x4003E9B")]
		[FieldOffset(Offset = "0x20")]
		internal PickPaytableSection _003CwildReelsPickerSection_003E__0;

		[Token(Token = "0x4003E9C")]
		[FieldOffset(Offset = "0x28")]
		internal Pick _003Cpick_003E__0;

		[Token(Token = "0x4003E9D")]
		[FieldOffset(Offset = "0x30")]
		internal bool _003CisAutoPlay_003E__0;

		[Token(Token = "0x4003E9E")]
		[FieldOffset(Offset = "0x31")]
		internal bool _003ChasDisplayedFirstWildReel_003E__0;

		[Token(Token = "0x4003E9F")]
		[FieldOffset(Offset = "0x32")]
		internal bool _003ChasMoreThanOneWildReel_003E__0;

		[Token(Token = "0x4003EA0")]
		[FieldOffset(Offset = "0x34")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x4003EA1")]
		[FieldOffset(Offset = "0x38")]
		internal WildReelsAnimationHandler _0024this;

		[Token(Token = "0x4003EA2")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4003EA3")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4003EA4")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000BA7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052F0")]
			[Address(RVA = "0x9E56BC", Offset = "0x9E56BC", VA = "0x9E56BC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BA8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052F1")]
			[Address(RVA = "0x9E56C4", Offset = "0x9E56C4", VA = "0x9E56C4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052EE")]
		[Address(RVA = "0x9E4B20", Offset = "0x9E4B20", VA = "0x9E4B20")]
		[DebuggerHidden]
		public _003CHandleVirtualStops_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60052EF")]
		[Address(RVA = "0x9E4B30", Offset = "0x9E4B30", VA = "0x9E4B30", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052F2")]
		[Address(RVA = "0x9E56CC", Offset = "0x9E56CC", VA = "0x9E56CC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052F3")]
		[Address(RVA = "0x9E56E0", Offset = "0x9E56E0", VA = "0x9E56E0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001357")]
	[FieldOffset(Offset = "0x18")]
	public float MinimumSpinTime;

	[Token(Token = "0x4001358")]
	[FieldOffset(Offset = "0x1C")]
	public float DelayBetweenReelsWhenTwoWildReels;

	[Token(Token = "0x400135A")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _wildReelsPickerSectionName;

	[Token(Token = "0x400135B")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private GameObject _reel1LockedWilds;

	[Token(Token = "0x400135C")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private GameObject _reel2LockedWilds;

	[Token(Token = "0x400135D")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private GameObject _reel3LockedWilds;

	[Token(Token = "0x400135E")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Animator _anticipationAnimator;

	[Token(Token = "0x400135F")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Animator _secondAnticipationAnimator;

	[Token(Token = "0x4001360")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[ReadOnly]
	private string _reel1AnimTriggerName;

	[Token(Token = "0x4001361")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[ReadOnly]
	private string _reel2AnimTriggerName;

	[Token(Token = "0x4001362")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[ReadOnly]
	private string _reel3AnimTriggerName;

	[Token(Token = "0x4001363")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	[ReadOnly]
	private string _reel1AnimStateName;

	[Token(Token = "0x4001364")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	[ReadOnly]
	private string _reel2AnimStateName;

	[Token(Token = "0x4001365")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	[ReadOnly]
	private string _reel3AnimStateName;

	[Token(Token = "0x4001366")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	[ReadOnly]
	private string _reel1Name;

	[Token(Token = "0x4001367")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	[ReadOnly]
	private string _reel2Name;

	[Token(Token = "0x4001368")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	[ReadOnly]
	private string _reel3Name;

	[Token(Token = "0x17000232")]
	[field: Token(Token = "0x4001359")]
	[field: FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83383C", Offset = "0x83383C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83383C", Offset = "0x83383C")]
	public string[] PickedReelNames
	{
		[Token(Token = "0x600145F")]
		[Address(RVA = "0x9E4AA4", Offset = "0x9E4AA4", VA = "0x9E4AA4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833AD0", Offset = "0x833AD0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001460")]
		[Address(RVA = "0x9E4AAC", Offset = "0x9E4AAC", VA = "0x9E4AAC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833AE0", Offset = "0x833AE0")]
		private set
		{
		}
	}

	[Token(Token = "0x600145E")]
	[Address(RVA = "0x9E49C0", Offset = "0x9E49C0", VA = "0x9E49C0")]
	public WildReelsAnimationHandler()
	{
	}

	[Token(Token = "0x6001461")]
	[Address(RVA = "0x9E4AB4", Offset = "0x9E4AB4", VA = "0x9E4AB4", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleVirtualStops(List<int> stops)
	{
		return null;
	}

	[Token(Token = "0x6001462")]
	[Address(RVA = "0x9E4B28", Offset = "0x9E4B28", VA = "0x9E4B28", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
