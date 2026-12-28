using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200041F")]
public class EventDailyRewardPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x2000420")]
	public class EventCycleRewardDefinition : PlayerFeedbackManager.PlayerFeedbackDefinition
	{
		[Token(Token = "0x40018B0")]
		[FieldOffset(Offset = "0x10")]
		public List<long> RewardFractions;

		[Token(Token = "0x40018B1")]
		[FieldOffset(Offset = "0x18")]
		public long TotalReward;

		[Token(Token = "0x6001999")]
		[Address(RVA = "0x93DFA4", Offset = "0x93DFA4", VA = "0x93DFA4")]
		public EventCycleRewardDefinition(List<long> rewardFractions, long totalReward)
		{
		}
	}

	[Token(Token = "0x2000D0C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A468", Offset = "0x83A468")]
	private sealed class _003CLaunchRewardSequence_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004150")]
		[FieldOffset(Offset = "0x10")]
		internal EventDailyRewardPanel _0024this;

		[Token(Token = "0x4004151")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004152")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004153")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C53")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600555B")]
			[Address(RVA = "0x93DF1C", Offset = "0x93DF1C", VA = "0x93DF1C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C54")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600555C")]
			[Address(RVA = "0x93DF24", Offset = "0x93DF24", VA = "0x93DF24", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005559")]
		[Address(RVA = "0x93D704", Offset = "0x93D704", VA = "0x93D704")]
		[DebuggerHidden]
		public _003CLaunchRewardSequence_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600555A")]
		[Address(RVA = "0x93DDC4", Offset = "0x93DDC4", VA = "0x93DDC4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600555D")]
		[Address(RVA = "0x93DF2C", Offset = "0x93DF2C", VA = "0x93DF2C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600555E")]
		[Address(RVA = "0x93DF40", Offset = "0x93DF40", VA = "0x93DF40", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D0D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A4C8", Offset = "0x83A4C8")]
	private sealed class _003CLaunchExplosionOfGifts_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004154")]
		[FieldOffset(Offset = "0x10")]
		internal EventDailyRewardPanel _0024this;

		[Token(Token = "0x4004155")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004156")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004157")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C55")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005561")]
			[Address(RVA = "0x93DD3C", Offset = "0x93DD3C", VA = "0x93DD3C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C56")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005562")]
			[Address(RVA = "0x93DD44", Offset = "0x93DD44", VA = "0x93DD44", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600555F")]
		[Address(RVA = "0x93D780", Offset = "0x93D780", VA = "0x93D780")]
		[DebuggerHidden]
		public _003CLaunchExplosionOfGifts_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005560")]
		[Address(RVA = "0x93DAC4", Offset = "0x93DAC4", VA = "0x93DAC4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005563")]
		[Address(RVA = "0x93DD4C", Offset = "0x93DD4C", VA = "0x93DD4C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005564")]
		[Address(RVA = "0x93DD60", Offset = "0x93DD60", VA = "0x93DD60", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D0E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A528", Offset = "0x83A528")]
	private sealed class _003CCloseAndDeletePanel_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004158")]
		[FieldOffset(Offset = "0x10")]
		internal EventDailyRewardPanel _0024this;

		[Token(Token = "0x4004159")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400415A")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400415B")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C57")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005567")]
			[Address(RVA = "0x93DA3C", Offset = "0x93DA3C", VA = "0x93DA3C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C58")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005568")]
			[Address(RVA = "0x93DA44", Offset = "0x93DA44", VA = "0x93DA44", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005565")]
		[Address(RVA = "0x93D7FC", Offset = "0x93D7FC", VA = "0x93D7FC")]
		[DebuggerHidden]
		public _003CCloseAndDeletePanel_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005566")]
		[Address(RVA = "0x93D804", Offset = "0x93D804", VA = "0x93D804", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005569")]
		[Address(RVA = "0x93DA4C", Offset = "0x93DA4C", VA = "0x93DA4C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600556A")]
		[Address(RVA = "0x93DA60", Offset = "0x93DA60", VA = "0x93DA60", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40018A3")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private Text[] _rewardFractions;

	[Token(Token = "0x40018A4")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private Text _rewardTotal;

	[Token(Token = "0x40018A5")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private CreditsUpdateVfxData _creditsVfxData;

	[Token(Token = "0x40018A6")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private string _openGiftTriggerName;

	[Token(Token = "0x40018A7")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private string _outTriggerName;

	[Token(Token = "0x40018A8")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private string _openGiftStateName;

	[Token(Token = "0x40018A9")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private string _outStateName;

	[Token(Token = "0x40018AA")]
	[FieldOffset(Offset = "0x118")]
	private bool _waitForGiftOpening;

	[Token(Token = "0x40018AB")]
	[FieldOffset(Offset = "0x119")]
	private bool _waitForContinue;

	[Token(Token = "0x40018AC")]
	[FieldOffset(Offset = "0x120")]
	private Animator _animator;

	[Token(Token = "0x40018AD")]
	[FieldOffset(Offset = "0x128")]
	private SimpleRoutine _routine;

	[Token(Token = "0x40018AE")]
	[FieldOffset(Offset = "0x130")]
	private KeyboardMapping _keyboardMapping;

	[Token(Token = "0x40018AF")]
	[FieldOffset(Offset = "0x138")]
	private KeyboardManager.Action _continueAction;

	[Token(Token = "0x600198F")]
	[Address(RVA = "0x93D1E4", Offset = "0x93D1E4", VA = "0x93D1E4")]
	public EventDailyRewardPanel()
	{
	}

	[Token(Token = "0x6001990")]
	[Address(RVA = "0x93D26C", Offset = "0x93D26C", VA = "0x93D26C", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001991")]
	[Address(RVA = "0x93D360", Offset = "0x93D360", VA = "0x93D360", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001992")]
	[Address(RVA = "0x93D41C", Offset = "0x93D41C", VA = "0x93D41C", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001993")]
	[Address(RVA = "0x93D424", Offset = "0x93D424", VA = "0x93D424", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition popupInfo)
	{
	}

	[Token(Token = "0x6001994")]
	[Address(RVA = "0x93D698", Offset = "0x93D698", VA = "0x93D698")]
	[DebuggerHidden]
	public IEnumerator LaunchRewardSequence()
	{
		return null;
	}

	[Token(Token = "0x6001995")]
	[Address(RVA = "0x93D70C", Offset = "0x93D70C", VA = "0x93D70C")]
	public void OnGiftClicked()
	{
	}

	[Token(Token = "0x6001996")]
	[Address(RVA = "0x93D714", Offset = "0x93D714", VA = "0x93D714")]
	[DebuggerHidden]
	private IEnumerator LaunchExplosionOfGifts()
	{
		return null;
	}

	[Token(Token = "0x6001997")]
	[Address(RVA = "0x93D788", Offset = "0x93D788", VA = "0x93D788")]
	public void OnContinueClicked()
	{
	}

	[Token(Token = "0x6001998")]
	[Address(RVA = "0x93D790", Offset = "0x93D790", VA = "0x93D790")]
	[DebuggerHidden]
	private IEnumerator CloseAndDeletePanel()
	{
		return null;
	}
}
