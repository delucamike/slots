using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200033B")]
public class WildReelsBonus : BonusGame
{
	[Token(Token = "0x2000C90")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833CF4", Offset = "0x833CF4")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003EA5")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003EA6")]
		[FieldOffset(Offset = "0x18")]
		internal WildReelsBonus _0024this;

		[Token(Token = "0x4003EA7")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003EA8")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003EA9")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000BA9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052F6")]
			[Address(RVA = "0x9E68D8", Offset = "0x9E68D8", VA = "0x9E68D8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BAA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052F7")]
			[Address(RVA = "0x9E68E0", Offset = "0x9E68E0", VA = "0x9E68E0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052F4")]
		[Address(RVA = "0x9E5858", Offset = "0x9E5858", VA = "0x9E5858")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60052F5")]
		[Address(RVA = "0x9E64D0", Offset = "0x9E64D0", VA = "0x9E64D0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052F8")]
		[Address(RVA = "0x9E68E8", Offset = "0x9E68E8", VA = "0x9E68E8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052F9")]
		[Address(RVA = "0x9E68EC", Offset = "0x9E68EC", VA = "0x9E68EC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C91")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833D54", Offset = "0x833D54")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003EAA")]
		[FieldOffset(Offset = "0x10")]
		internal SlotHUDPanel _003CslotHUD_003E__0;

		[Token(Token = "0x4003EAB")]
		[FieldOffset(Offset = "0x18")]
		internal SpinButton _003CspinButton_003E__0;

		[Token(Token = "0x4003EAC")]
		[FieldOffset(Offset = "0x20")]
		internal SubSymbolHandler _003CsubSymbolHandler_003E__0;

		[Token(Token = "0x4003EAD")]
		[FieldOffset(Offset = "0x28")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003EAE")]
		[FieldOffset(Offset = "0x30")]
		internal ExtraSpinOutcome _003CextraSpin_003E__0;

		[Token(Token = "0x4003EAF")]
		[FieldOffset(Offset = "0x38")]
		internal SpinOutcome _003CextraSpinResults_003E__0;

		[Token(Token = "0x4003EB0")]
		[FieldOffset(Offset = "0x40")]
		internal WildReelsBonus _0024this;

		[Token(Token = "0x4003EB1")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x4003EB2")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x4003EB3")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000BAB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60052FC")]
			[Address(RVA = "0x9E6448", Offset = "0x9E6448", VA = "0x9E6448", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BAC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60052FD")]
			[Address(RVA = "0x9E6450", Offset = "0x9E6450", VA = "0x9E6450", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60052FA")]
		[Address(RVA = "0x9E58EC", Offset = "0x9E58EC", VA = "0x9E58EC")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60052FB")]
		[Address(RVA = "0x9E6018", Offset = "0x9E6018", VA = "0x9E6018", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60052FE")]
		[Address(RVA = "0x9E6458", Offset = "0x9E6458", VA = "0x9E6458", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60052FF")]
		[Address(RVA = "0x9E646C", Offset = "0x9E646C", VA = "0x9E646C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C92")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x833DB4", Offset = "0x833DB4")]
	private sealed class _003CDelayedRemoveWildCards_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003EB4")]
		[FieldOffset(Offset = "0x10")]
		internal WildReelsBonus _0024this;

		[Token(Token = "0x4003EB5")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003EB6")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003EB7")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000BAD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005302")]
			[Address(RVA = "0x9E5F90", Offset = "0x9E5F90", VA = "0x9E5F90", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BAE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005303")]
			[Address(RVA = "0x9E5F98", Offset = "0x9E5F98", VA = "0x9E5F98", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005300")]
		[Address(RVA = "0x9E5CA4", Offset = "0x9E5CA4", VA = "0x9E5CA4")]
		[DebuggerHidden]
		public _003CDelayedRemoveWildCards_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005301")]
		[Address(RVA = "0x9E5CAC", Offset = "0x9E5CAC", VA = "0x9E5CAC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005304")]
		[Address(RVA = "0x9E5FA0", Offset = "0x9E5FA0", VA = "0x9E5FA0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005305")]
		[Address(RVA = "0x9E5FB4", Offset = "0x9E5FB4", VA = "0x9E5FB4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001369")]
	[FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x833B60", Offset = "0x833B60")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x833B60", Offset = "0x833B60")]
	[SerializeField]
	private Animator _rootAnimator;

	[Token(Token = "0x400136A")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private string _wildReelsAnimationStateName;

	[Token(Token = "0x400136B")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private Animator _anticipationAnimator;

	[Token(Token = "0x400136C")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private Animator _secondAnticipationAnimator;

	[Token(Token = "0x400136D")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	[ReadOnly]
	private string _reel1AnimTriggerName;

	[Token(Token = "0x400136E")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	[ReadOnly]
	private string _reel2AnimTriggerName;

	[Token(Token = "0x400136F")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	[ReadOnly]
	private string _reel3AnimTriggerName;

	[Token(Token = "0x4001370")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private GameObject _reel1LockedWilds;

	[Token(Token = "0x4001371")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private GameObject _reel2LockedWilds;

	[Token(Token = "0x4001372")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private GameObject _reel3LockedWilds;

	[Token(Token = "0x4001373")]
	[FieldOffset(Offset = "0xE0")]
	private bool _isBigWinControllerEnabled;

	[Token(Token = "0x4001374")]
	[FieldOffset(Offset = "0xE1")]
	private bool _isAutoplay;

	[Token(Token = "0x4001375")]
	[FieldOffset(Offset = "0xE8")]
	private BigWinController _bigWinController;

	[Token(Token = "0x4001376")]
	[FieldOffset(Offset = "0xF0")]
	private WildReelsWildSymbolsControllerHandler _wildReelsSymbolsControllerHandler;

	[Token(Token = "0x4001377")]
	[FieldOffset(Offset = "0xF8")]
	private WildReelsAnimationHandler _wildReelsAnimationHandler;

	[Token(Token = "0x4001378")]
	[FieldOffset(Offset = "0x100")]
	private SpinController _spinController;

	[Token(Token = "0x6001463")]
	[Address(RVA = "0x9E5744", Offset = "0x9E5744", VA = "0x9E5744")]
	public WildReelsBonus()
	{
	}

	[Token(Token = "0x6001464")]
	[Address(RVA = "0x9E57CC", Offset = "0x9E57CC", VA = "0x9E57CC", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001465")]
	[Address(RVA = "0x9E5860", Offset = "0x9E5860", VA = "0x9E5860", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001466")]
	[Address(RVA = "0x9E58F4", Offset = "0x9E58F4", VA = "0x9E58F4", Slot = "6")]
	protected override void CleanUp(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x6001467")]
	[Address(RVA = "0x9E5C38", Offset = "0x9E5C38", VA = "0x9E5C38")]
	[DebuggerHidden]
	private IEnumerator DelayedRemoveWildCards()
	{
		return null;
	}
}
