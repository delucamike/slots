using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DDI.Utility;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000488")]
public class PiggyButtonController : MonoBehaviour
{
	[Token(Token = "0x2000489")]
	public enum PiggyButtonState
	{
		[Token(Token = "0x4001C1C")]
		None = -1,
		[Token(Token = "0x4001C1D")]
		Normal,
		[Token(Token = "0x4001C1E")]
		Cooldown,
		[Token(Token = "0x4001C1F")]
		Promote,
		[Token(Token = "0x4001C20")]
		Locked,
		[Token(Token = "0x4001C21")]
		AutoSpin
	}

	[Token(Token = "0x2000D70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83F1E0", Offset = "0x83F1E0")]
	private sealed class _003CPlayCollectAnim_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004343")]
		[FieldOffset(Offset = "0x10")]
		internal RewardsData.RewardDefinition _003CcollectReward_003E__1;

		[Token(Token = "0x4004344")]
		[FieldOffset(Offset = "0x18")]
		internal float _003CanimationTime_003E__1;

		[Token(Token = "0x4004345")]
		[FieldOffset(Offset = "0x20")]
		internal PiggyButtonController _0024this;

		[Token(Token = "0x4004346")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004347")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004348")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x4004349")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x400434A")]
		[FieldOffset(Offset = "0x8")]
		private static Func<bool> _003C_003Ef__am_0024cache1;

		[Token(Token = "0x17000CF3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005774")]
			[Address(RVA = "0x187A0C0", Offset = "0x187A0C0", VA = "0x187A0C0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CF4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005775")]
			[Address(RVA = "0x187A0C8", Offset = "0x187A0C8", VA = "0x187A0C8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005772")]
		[Address(RVA = "0x1878CE8", Offset = "0x1878CE8", VA = "0x1878CE8")]
		[DebuggerHidden]
		public _003CPlayCollectAnim_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005773")]
		[Address(RVA = "0x1879AC0", Offset = "0x1879AC0", VA = "0x1879AC0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005776")]
		[Address(RVA = "0x187A0D0", Offset = "0x187A0D0", VA = "0x187A0D0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005777")]
		[Address(RVA = "0x187A0E4", Offset = "0x187A0E4", VA = "0x187A0E4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005778")]
		[Address(RVA = "0x187A148", Offset = "0x187A148", VA = "0x187A148")]
		private static bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x6005779")]
		[Address(RVA = "0x187A1CC", Offset = "0x187A1CC", VA = "0x187A1CC")]
		private static bool _003C_003Em__1()
		{
			return default;
		}
	}

	[Token(Token = "0x2000D71")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83F240", Offset = "0x83F240")]
	private sealed class _003CPlayCoinAnim_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400434B")]
		[FieldOffset(Offset = "0x10")]
		internal long amountSpent;

		[Token(Token = "0x400434C")]
		[FieldOffset(Offset = "0x18")]
		internal long _003CcoinsGain_003E__1;

		[Token(Token = "0x400434D")]
		[FieldOffset(Offset = "0x20")]
		internal PiggyButtonController _0024this;

		[Token(Token = "0x400434E")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400434F")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004350")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000CF5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600577C")]
			[Address(RVA = "0x1879A38", Offset = "0x1879A38", VA = "0x1879A38", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CF6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600577D")]
			[Address(RVA = "0x1879A40", Offset = "0x1879A40", VA = "0x1879A40", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600577A")]
		[Address(RVA = "0x1879604", Offset = "0x1879604", VA = "0x1879604")]
		[DebuggerHidden]
		public _003CPlayCoinAnim_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600577B")]
		[Address(RVA = "0x187960C", Offset = "0x187960C", VA = "0x187960C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600577E")]
		[Address(RVA = "0x1879A48", Offset = "0x1879A48", VA = "0x1879A48", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600577F")]
		[Address(RVA = "0x1879A5C", Offset = "0x1879A5C", VA = "0x1879A5C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001C04")]
	private const int _kRoundToNearest = 1;

	[Token(Token = "0x4001C05")]
	private const float _kCoinCreditsDelay = 1f;

	[Token(Token = "0x4001C06")]
	private const string _kEmptyTextKey = "Piggy_Empty";

	[Token(Token = "0x4001C07")]
	private const string _kFillEmptyPiggy = "btn_piggy_cooldown";

	[Token(Token = "0x4001C08")]
	private const string _kRewardID = "Reward_Piggy_Collect";

	[Token(Token = "0x4001C09")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Button _mainButton;

	[Token(Token = "0x4001C0A")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83EF94", Offset = "0x83EF94")]
	[SerializeField]
	private Text _savingsText;

	[Token(Token = "0x4001C0B")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Text _cooldownText;

	[Token(Token = "0x4001C0C")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83EFF0", Offset = "0x83EFF0")]
	[SerializeField]
	private Animator _animator;

	[Token(Token = "0x4001C0D")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83F03C", Offset = "0x83F03C")]
	[SerializeField]
	private string[] _stateBooleans;

	[Token(Token = "0x4001C0E")]
	[FieldOffset(Offset = "0x40")]
	[ReadOnly]
	[SerializeField]
	private string _collectAnimStateName;

	[Token(Token = "0x4001C0F")]
	[FieldOffset(Offset = "0x48")]
	[ReadOnly]
	[SerializeField]
	private string _highlightStateName;

	[Token(Token = "0x4001C10")]
	[FieldOffset(Offset = "0x50")]
	[ReadOnly]
	[SerializeField]
	private string _onClickTrigger;

	[Token(Token = "0x4001C11")]
	[FieldOffset(Offset = "0x58")]
	[ReadOnly]
	[SerializeField]
	private string _insertCoinsTrigger;

	[Token(Token = "0x4001C12")]
	[FieldOffset(Offset = "0x60")]
	[ReadOnly]
	[SerializeField]
	private string _fullPiggyTrigger;

	[Token(Token = "0x4001C13")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private float _spinIncreaseAnimDuration;

	[Token(Token = "0x4001C14")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private MenuOpenAnalyticsUtility _menuOpenAnalytics;

	[Token(Token = "0x4001C15")]
	[FieldOffset(Offset = "0x78")]
	private PiggyButtonState _currentButtonState;

	[Token(Token = "0x4001C16")]
	[FieldOffset(Offset = "0x7C")]
	private bool _isPlayingCollectAnim;

	[Token(Token = "0x4001C17")]
	[FieldOffset(Offset = "0x80")]
	private GameFlowManager _gameFlowManager;

	[Token(Token = "0x4001C18")]
	[FieldOffset(Offset = "0x88")]
	private TimeSpan _timeRemain;

	[Token(Token = "0x4001C19")]
	[FieldOffset(Offset = "0x90")]
	private List<LobbySlotButton> _slotBtnList;

	[Token(Token = "0x4001C1A")]
	[FieldOffset(Offset = "0x98")]
	private List<ChangeSceneTransition> _sceneTransitionList;

	[Token(Token = "0x6001C95")]
	[Address(RVA = "0x1877F78", Offset = "0x1877F78", VA = "0x1877F78")]
	public PiggyButtonController()
	{
	}

	[Token(Token = "0x6001C96")]
	[Address(RVA = "0x1878054", Offset = "0x1878054", VA = "0x1878054")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001C97")]
	[Address(RVA = "0x1878680", Offset = "0x1878680", VA = "0x1878680")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001C98")]
	[Address(RVA = "0x1878734", Offset = "0x1878734", VA = "0x1878734")]
	private void Update()
	{
	}

	[Token(Token = "0x6001C99")]
	[Address(RVA = "0x187820C", Offset = "0x187820C", VA = "0x187820C")]
	private void CheckButtonState()
	{
	}

	[Token(Token = "0x6001C9A")]
	[Address(RVA = "0x1878738", Offset = "0x1878738", VA = "0x1878738")]
	private void SetButtonState(PiggyButtonState newState)
	{
	}

	[Token(Token = "0x6001C9B")]
	[Address(RVA = "0x1878874", Offset = "0x1878874", VA = "0x1878874")]
	private void ActivateCurrentStateAnimation()
	{
	}

	[Token(Token = "0x6001C9C")]
	[Address(RVA = "0x18785F4", Offset = "0x18785F4", VA = "0x18785F4")]
	private void UpdatePiggyBankSavings()
	{
	}

	[Token(Token = "0x6001C9D")]
	[Address(RVA = "0x1878934", Offset = "0x1878934", VA = "0x1878934")]
	private void UpdatePiggyBankSavings(long value)
	{
	}

	[Token(Token = "0x6001C9E")]
	[Address(RVA = "0x1878AFC", Offset = "0x1878AFC", VA = "0x1878AFC")]
	public void OnCollectClicked()
	{
	}

	[Token(Token = "0x6001C9F")]
	[Address(RVA = "0x1878C24", Offset = "0x1878C24", VA = "0x1878C24")]
	public void OnPromoteClicked()
	{
	}

	[Token(Token = "0x6001CA0")]
	[Address(RVA = "0x1878BB8", Offset = "0x1878BB8", VA = "0x1878BB8")]
	[DebuggerHidden]
	private IEnumerator PlayCollectAnim()
	{
		return null;
	}

	[Token(Token = "0x6001CA1")]
	[Address(RVA = "0x1878CF0", Offset = "0x1878CF0", VA = "0x1878CF0")]
	private void DisableLobbyInteraction()
	{
	}

	[Token(Token = "0x6001CA2")]
	[Address(RVA = "0x1878F44", Offset = "0x1878F44", VA = "0x1878F44")]
	private void EnableLobbyInteraction()
	{
	}

	[Token(Token = "0x6001CA3")]
	[Address(RVA = "0x1879198", Offset = "0x1879198", VA = "0x1879198")]
	private RewardsData.RewardDefinition CollectPiggyBankSavings()
	{
		return null;
	}

	[Token(Token = "0x6001CA4")]
	[Address(RVA = "0x187954C", Offset = "0x187954C", VA = "0x187954C")]
	private void OnCreditsSpentHandler(long amountSpent)
	{
	}

	[Token(Token = "0x6001CA5")]
	[Address(RVA = "0x1879578", Offset = "0x1879578", VA = "0x1879578")]
	[DebuggerHidden]
	private IEnumerator PlayCoinAnim(long amountSpent)
	{
		return null;
	}
}
