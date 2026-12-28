using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000436")]
public class LevelUpPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x2000437")]
	public class LevelUpDefinition : PlayerFeedbackManager.PlayerFeedbackDefinition
	{
		[Token(Token = "0x4001952")]
		[FieldOffset(Offset = "0x10")]
		public int Level;

		[Token(Token = "0x4001953")]
		[FieldOffset(Offset = "0x18")]
		public RewardsData.RewardDefinition LevelUpReward;

		[Token(Token = "0x6001A39")]
		[Address(RVA = "0x910134", Offset = "0x910134", VA = "0x910134")]
		public LevelUpDefinition(int level, RewardsData.RewardDefinition levelUpReward)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000438")]
	public class Reward
	{
		[Token(Token = "0x2000439")]
		public enum Type
		{
			[Token(Token = "0x4001958")]
			Credits,
			[Token(Token = "0x4001959")]
			LoyaltyPoints,
			[Token(Token = "0x400195A")]
			FanBonusPoints,
			[Token(Token = "0x400195B")]
			MaxBetIncrease,
			[Token(Token = "0x400195C")]
			ReturnBonusIncrease,
			[Token(Token = "0x400195D")]
			IAPMultiplier
		}

		[Token(Token = "0x4001954")]
		[FieldOffset(Offset = "0x10")]
		public Type RewardType;

		[Token(Token = "0x4001955")]
		[FieldOffset(Offset = "0x18")]
		public GameObject ParentObject;

		[Token(Token = "0x4001956")]
		[FieldOffset(Offset = "0x20")]
		public Text Value;

		[Token(Token = "0x6001A3A")]
		[Address(RVA = "0x910170", Offset = "0x910170", VA = "0x910170")]
		public Reward()
		{
		}
	}

	[Token(Token = "0x2000D24")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B370", Offset = "0x83B370")]
	private sealed class _003CWaitAndClose_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041AF")]
		[FieldOffset(Offset = "0x10")]
		internal float time;

		[Token(Token = "0x40041B0")]
		[FieldOffset(Offset = "0x18")]
		internal LevelUpPopupPanel _0024this;

		[Token(Token = "0x40041B1")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40041B2")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40041B3")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C73")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055CC")]
			[Address(RVA = "0x9100AC", Offset = "0x9100AC", VA = "0x9100AC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C74")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055CD")]
			[Address(RVA = "0x9100B4", Offset = "0x9100B4", VA = "0x9100B4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60055CA")]
		[Address(RVA = "0x90FD50", Offset = "0x90FD50", VA = "0x90FD50")]
		[DebuggerHidden]
		public _003CWaitAndClose_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60055CB")]
		[Address(RVA = "0x90FF5C", Offset = "0x90FF5C", VA = "0x90FF5C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055CE")]
		[Address(RVA = "0x9100BC", Offset = "0x9100BC", VA = "0x9100BC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055CF")]
		[Address(RVA = "0x9100D0", Offset = "0x9100D0", VA = "0x9100D0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001949")]
	[FieldOffset(Offset = "0xC4")]
	[SerializeField]
	private float _dismissTime;

	[Token(Token = "0x400194A")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private Text _levelText;

	[Token(Token = "0x400194B")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private Reward[] _rewards;

	[Token(Token = "0x400194C")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private CreditsUpdateVfxData _creditsVfxData;

	[Token(Token = "0x400194D")]
	[FieldOffset(Offset = "0xF8")]
	private int _level;

	[Token(Token = "0x400194E")]
	[FieldOffset(Offset = "0x100")]
	private XPProgressionData.LevelingDefinition _previousLevelDef;

	[Token(Token = "0x400194F")]
	[FieldOffset(Offset = "0x150")]
	private bool _hasCreditsReward;

	[Token(Token = "0x4001950")]
	[FieldOffset(Offset = "0x158")]
	private SimpleRoutine _dismissRoutine;

	[Token(Token = "0x4001951")]
	[FieldOffset(Offset = "0x160")]
	private RewardsData.RewardDefinition _levelUpReward;

	[Token(Token = "0x6001A2D")]
	[Address(RVA = "0x90F34C", Offset = "0x90F34C", VA = "0x90F34C")]
	public LevelUpPopupPanel()
	{
	}

	[Token(Token = "0x6001A2E")]
	[Address(RVA = "0x90F354", Offset = "0x90F354", VA = "0x90F354", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001A2F")]
	[Address(RVA = "0x90F478", Offset = "0x90F478", VA = "0x90F478", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x6001A30")]
	[Address(RVA = "0x90F4F0", Offset = "0x90F4F0", VA = "0x90F4F0", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition def)
	{
	}

	[Token(Token = "0x6001A31")]
	[Address(RVA = "0x90F780", Offset = "0x90F780", VA = "0x90F780")]
	private void PopulateInstantRewards(XPProgressionData.LevelingDefinition levelDef)
	{
	}

	[Token(Token = "0x6001A32")]
	[Address(RVA = "0x90F864", Offset = "0x90F864", VA = "0x90F864")]
	private void PopulateUpgrades(XPProgressionData.LevelingDefinition levelDef)
	{
	}

	[Token(Token = "0x6001A33")]
	[Address(RVA = "0x90FB54", Offset = "0x90FB54", VA = "0x90FB54")]
	private void ShowReward(Reward.Type type, string value)
	{
	}

	[Token(Token = "0x6001A34")]
	[Address(RVA = "0x90FC48", Offset = "0x90FC48", VA = "0x90FC48")]
	private void HideReward(Reward.Type type)
	{
	}

	[Token(Token = "0x6001A35")]
	[Address(RVA = "0x90F3EC", Offset = "0x90F3EC", VA = "0x90F3EC")]
	[DebuggerHidden]
	private IEnumerator WaitAndClose(float time)
	{
		return null;
	}

	[Token(Token = "0x6001A36")]
	[Address(RVA = "0x90FC88", Offset = "0x90FC88", VA = "0x90FC88")]
	private Reward GetRewardByType(Reward.Type type)
	{
		return null;
	}

	[Token(Token = "0x6001A37")]
	[Address(RVA = "0x90FD60", Offset = "0x90FD60", VA = "0x90FD60", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001A38")]
	[Address(RVA = "0x90FD90", Offset = "0x90FD90", VA = "0x90FD90")]
	public void OnContinueButtonClicked()
	{
	}
}
