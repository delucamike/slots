using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x200035E")]
public class MilestoneEventManager : ManagerSingleton<MilestoneEventManager>
{
	[Token(Token = "0x2000CBB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83588C", Offset = "0x83588C")]
	private sealed class _003CWaitAndShowRewardPopup_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F8E")]
		[FieldOffset(Offset = "0x10")]
		internal List<RewardsData.RewardDefinition> rewards;

		[Token(Token = "0x4003F8F")]
		[FieldOffset(Offset = "0x18")]
		internal MilestoneEventManager _0024this;

		[Token(Token = "0x4003F90")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003F91")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F92")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x4003F93")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000BE9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60053D0")]
			[Address(RVA = "0x18B02B4", Offset = "0x18B02B4", VA = "0x18B02B4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BEA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60053D1")]
			[Address(RVA = "0x18B02BC", Offset = "0x18B02BC", VA = "0x18B02BC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60053CE")]
		[Address(RVA = "0x18ABA00", Offset = "0x18ABA00", VA = "0x18ABA00")]
		[DebuggerHidden]
		public _003CWaitAndShowRewardPopup_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60053CF")]
		[Address(RVA = "0x18B0164", Offset = "0x18B0164", VA = "0x18B0164", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60053D2")]
		[Address(RVA = "0x18B02C4", Offset = "0x18B02C4", VA = "0x18B02C4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60053D3")]
		[Address(RVA = "0x18B02D8", Offset = "0x18B02D8", VA = "0x18B02D8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60053D4")]
		[Address(RVA = "0x18B033C", Offset = "0x18B033C", VA = "0x18B033C")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000CBD")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8358FC", Offset = "0x8358FC")]
	private sealed class _003CLoadSoundBank_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F97")]
		[FieldOffset(Offset = "0x10")]
		internal SoundBank _003CsoundBankInfos_003E__0;

		[Token(Token = "0x4003F98")]
		[FieldOffset(Offset = "0x18")]
		internal MilestoneEventManager _0024this;

		[Token(Token = "0x4003F99")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003F9A")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F9B")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000BEB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60053DA")]
			[Address(RVA = "0x18AEC98", Offset = "0x18AEC98", VA = "0x18AEC98", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BEC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60053DB")]
			[Address(RVA = "0x18AECA0", Offset = "0x18AECA0", VA = "0x18AECA0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60053D8")]
		[Address(RVA = "0x18ABFD0", Offset = "0x18ABFD0", VA = "0x18ABFD0")]
		[DebuggerHidden]
		public _003CLoadSoundBank_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60053D9")]
		[Address(RVA = "0x18AE6A0", Offset = "0x18AE6A0", VA = "0x18AE6A0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60053DC")]
		[Address(RVA = "0x18AECA8", Offset = "0x18AECA8", VA = "0x18AECA8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60053DD")]
		[Address(RVA = "0x18AECBC", Offset = "0x18AECBC", VA = "0x18AECBC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CBE")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83595C", Offset = "0x83595C")]
	private sealed class _003CShowMilestoneRewardSequence_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F9C")]
		[FieldOffset(Offset = "0x10")]
		internal Challenge challenge;

		[Token(Token = "0x4003F9D")]
		[FieldOffset(Offset = "0x18")]
		internal bool _003CcycleRewardPanelCreated_003E__0;

		[Token(Token = "0x4003F9E")]
		[FieldOffset(Offset = "0x20")]
		internal RewardsData.RewardDefinition _003CoriginalRewardDefinition_003E__1;

		[Token(Token = "0x4003F9F")]
		[FieldOffset(Offset = "0x28")]
		internal RewardsData.RewardDefinition _003CrewardEllenPointsOnly_003E__1;

		[Token(Token = "0x4003FA0")]
		[FieldOffset(Offset = "0x30")]
		internal ChallengeToaster _003Ctoaster_003E__1;

		[Token(Token = "0x4003FA1")]
		[FieldOffset(Offset = "0x38")]
		internal MilestoneEventManager _0024this;

		[Token(Token = "0x4003FA2")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4003FA3")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4003FA4")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x4003FA5")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000BED")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60053E0")]
			[Address(RVA = "0x18AFE68", Offset = "0x18AFE68", VA = "0x18AFE68", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BEE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60053E1")]
			[Address(RVA = "0x18AFE70", Offset = "0x18AFE70", VA = "0x18AFE70", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60053DE")]
		[Address(RVA = "0x18AC3E0", Offset = "0x18AC3E0", VA = "0x18AC3E0")]
		[DebuggerHidden]
		public _003CShowMilestoneRewardSequence_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60053DF")]
		[Address(RVA = "0x18AF848", Offset = "0x18AF848", VA = "0x18AF848", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60053E2")]
		[Address(RVA = "0x18AFE78", Offset = "0x18AFE78", VA = "0x18AFE78", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60053E3")]
		[Address(RVA = "0x18AFE8C", Offset = "0x18AFE8C", VA = "0x18AFE8C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60053E4")]
		[Address(RVA = "0x18AFEF0", Offset = "0x18AFEF0", VA = "0x18AFEF0")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000CBF")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8359BC", Offset = "0x8359BC")]
	private sealed class _003CShowGroupRewardSequence_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003FA6")]
		[FieldOffset(Offset = "0x10")]
		internal string rewardId;

		[Token(Token = "0x4003FA7")]
		[FieldOffset(Offset = "0x18")]
		internal RewardsData.RewardDefinition _003CrewardDef_003E__0;

		[Token(Token = "0x4003FA8")]
		[FieldOffset(Offset = "0x20")]
		internal long _003CbalanceBeforeReward_003E__0;

		[Token(Token = "0x4003FA9")]
		[FieldOffset(Offset = "0x28")]
		internal string groupId;

		[Token(Token = "0x4003FAA")]
		[FieldOffset(Offset = "0x30")]
		internal MilestoneGroup _003Cgroup_003E__0;

		[Token(Token = "0x4003FAB")]
		[FieldOffset(Offset = "0x38")]
		internal string _003CpickerId_003E__0;

		[Token(Token = "0x4003FAC")]
		[FieldOffset(Offset = "0x40")]
		internal PickerData.PickerDefinition _003CpickerDef_003E__0;

		[Token(Token = "0x4003FAD")]
		[FieldOffset(Offset = "0x48")]
		internal string[] _003CpicksId_003E__1;

		[Token(Token = "0x4003FAE")]
		[FieldOffset(Offset = "0x50")]
		internal List<PicksData.PicksDictionary> _003Cpicks_003E__1;

		[Token(Token = "0x4003FAF")]
		[FieldOffset(Offset = "0x58")]
		internal string[] _0024locvar0;

		[Token(Token = "0x4003FB0")]
		[FieldOffset(Offset = "0x60")]
		internal int _0024locvar1;

		[Token(Token = "0x4003FB1")]
		[FieldOffset(Offset = "0x68")]
		internal List<long> _003CrewardsPicked_003E__1;

		[Token(Token = "0x4003FB2")]
		[FieldOffset(Offset = "0x70")]
		internal long _003CrewardCredits_003E__1;

		[Token(Token = "0x4003FB3")]
		[FieldOffset(Offset = "0x78")]
		internal int _003CpicksCount_003E__1;

		[Token(Token = "0x4003FB4")]
		[FieldOffset(Offset = "0x80")]
		internal PicksData.PicksDictionary _003CcurrentPick_003E__2;

		[Token(Token = "0x4003FB5")]
		[FieldOffset(Offset = "0x88")]
		internal int completedCycles;

		[Token(Token = "0x4003FB6")]
		[FieldOffset(Offset = "0x90")]
		internal List<RewardsData.RewardDefinition> pickedRewards;

		[Token(Token = "0x4003FB7")]
		[FieldOffset(Offset = "0x98")]
		internal bool showSequence;

		[Token(Token = "0x4003FB8")]
		[FieldOffset(Offset = "0x9C")]
		internal int totalCycles;

		[Token(Token = "0x4003FB9")]
		[FieldOffset(Offset = "0xA0")]
		internal MilestoneEventManager _0024this;

		[Token(Token = "0x4003FBA")]
		[FieldOffset(Offset = "0xA8")]
		internal object _0024current;

		[Token(Token = "0x4003FBB")]
		[FieldOffset(Offset = "0xB0")]
		internal bool _0024disposing;

		[Token(Token = "0x4003FBC")]
		[FieldOffset(Offset = "0xB4")]
		internal int _0024PC;

		[Token(Token = "0x17000BEF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60053E7")]
			[Address(RVA = "0x18AF7C0", Offset = "0x18AF7C0", VA = "0x18AF7C0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BF0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60053E8")]
			[Address(RVA = "0x18AF7C8", Offset = "0x18AF7C8", VA = "0x18AF7C8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60053E5")]
		[Address(RVA = "0x18ADDB4", Offset = "0x18ADDB4", VA = "0x18ADDB4")]
		[DebuggerHidden]
		public _003CShowGroupRewardSequence_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x60053E6")]
		[Address(RVA = "0x18AEFD0", Offset = "0x18AEFD0", VA = "0x18AEFD0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60053E9")]
		[Address(RVA = "0x18AF7D0", Offset = "0x18AF7D0", VA = "0x18AF7D0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60053EA")]
		[Address(RVA = "0x18AF7E4", Offset = "0x18AF7E4", VA = "0x18AF7E4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CC1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835A2C", Offset = "0x835A2C")]
	private sealed class _003CShowCycleRewardSequence_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003FBE")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x4003FBF")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x4003FC0")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x17000BF1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60053EF")]
			[Address(RVA = "0x18AEF48", Offset = "0x18AEF48", VA = "0x18AEF48", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BF2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60053F0")]
			[Address(RVA = "0x18AEF50", Offset = "0x18AEF50", VA = "0x18AEF50", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60053ED")]
		[Address(RVA = "0x18AE510", Offset = "0x18AE510", VA = "0x18AE510")]
		[DebuggerHidden]
		public _003CShowCycleRewardSequence_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x60053EE")]
		[Address(RVA = "0x18AED20", Offset = "0x18AED20", VA = "0x18AED20", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60053F1")]
		[Address(RVA = "0x18AEF58", Offset = "0x18AEF58", VA = "0x18AEF58", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60053F2")]
		[Address(RVA = "0x18AEF6C", Offset = "0x18AEF6C", VA = "0x18AEF6C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40014A7")]
	[FieldOffset(Offset = "0x18")]
	public MilestoneEventSkinsData SkinsData;

	[Token(Token = "0x40014A8")]
	public const string kMilestoneChallengeCategory = "milestone";

	[Token(Token = "0x40014A9")]
	private const string _kMissedRewardTitle = "Popup_Event_Milestone_MissedReward_title";

	[Token(Token = "0x40014AA")]
	private const string _kMissedRewardDesc = "Popup_Event_Milestone_MissedReward_desc";

	[Token(Token = "0x40014AB")]
	private const string _kAudioSwitchGroup = "MilestoneEvent";

	[Token(Token = "0x40014AC")]
	private const int _kDelayBeforeApplyingEllenPoints = 3;

	[Token(Token = "0x40014AD")]
	[FieldOffset(Offset = "0x20")]
	private string _activeGroup;

	[Token(Token = "0x40014AE")]
	[FieldOffset(Offset = "0x28")]
	private DateTime _nextActionTime;

	[Token(Token = "0x40014AF")]
	[FieldOffset(Offset = "0x38")]
	private TimeSpan _timeIntoMilestone;

	[Token(Token = "0x40014B0")]
	[FieldOffset(Offset = "0x40")]
	private MilestoneEventData.MilestoneEventDefinition _milestoneDefinition;

	[Token(Token = "0x40014B1")]
	[FieldOffset(Offset = "0x48")]
	private MilestoneEventGroupsData _groupsDatabase;

	[Token(Token = "0x40014B2")]
	[FieldOffset(Offset = "0x50")]
	private MilestoneEventCycleData _cyclesDatabase;

	[Token(Token = "0x40014B3")]
	[FieldOffset(Offset = "0x58")]
	private PickerData _pickerDatabase;

	[Token(Token = "0x40014B4")]
	[FieldOffset(Offset = "0x60")]
	private PicksData _picksDatabase;

	[Token(Token = "0x40014B5")]
	[FieldOffset(Offset = "0x68")]
	private EventWeeklyPickPanel _pickerPanel;

	[Token(Token = "0x40014B6")]
	[FieldOffset(Offset = "0x70")]
	private SimpleRoutine _rewardRoutine;

	[Token(Token = "0x40014B7")]
	[FieldOffset(Offset = "0x0")]
	public static Debug.ToggleLogStyle MilestoneLog;

	[Token(Token = "0x40014B8")]
	[FieldOffset(Offset = "0x78")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835778", Offset = "0x835778")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x835778", Offset = "0x835778")]
	private Action<string> m_OnMilestoneChallengeInitialized;

	[Token(Token = "0x40014B9")]
	[FieldOffset(Offset = "0x80")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8357B4", Offset = "0x8357B4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8357B4", Offset = "0x8357B4")]
	private Action<string> m_OnMilestoneRewardAnimCompleted;

	[Token(Token = "0x40014BA")]
	[FieldOffset(Offset = "0x88")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8357F0", Offset = "0x8357F0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8357F0", Offset = "0x8357F0")]
	private Action m_OnMilestoneExpired;

	[Token(Token = "0x40014BB")]
	[FieldOffset(Offset = "0x90")]
	private bool _isExpired;

	[Token(Token = "0x40014BC")]
	[FieldOffset(Offset = "0x91")]
	private bool _isKilled;

	[Token(Token = "0x40014BD")]
	[FieldOffset(Offset = "0x98")]
	private SimpleRoutine _routine;

	[Token(Token = "0x40014BE")]
	[FieldOffset(Offset = "0xA0")]
	private SimpleRoutine _audioLoadingRoutine;

	[Token(Token = "0x40014BF")]
	[FieldOffset(Offset = "0xA8")]
	private SimpleRoutine _showRewardRoutine;

	[Token(Token = "0x40014C0")]
	[FieldOffset(Offset = "0xB0")]
	private SerializedMilestoneEvents _serializedMilestoneEvents;

	[Token(Token = "0x40014C1")]
	[FieldOffset(Offset = "0xB8")]
	private SoundBank _loadedSoundBank;

	[Token(Token = "0x40014C2")]
	[FieldOffset(Offset = "0xC0")]
	private string _milestoneToInit;

	[Token(Token = "0x40014C3")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83582C", Offset = "0x83582C")]
	private static Func<bool> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x1700023C")]
	private DateTime _milestoneStart
	{
		[Token(Token = "0x600157C")]
		[Address(RVA = "0x18A93A0", Offset = "0x18A93A0", VA = "0x18A93A0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700023D")]
	public string ActiveCycle
	{
		[Token(Token = "0x600157D")]
		[Address(RVA = "0x18A6B94", Offset = "0x18A6B94", VA = "0x18A6B94")]
		get
		{
			return null;
		}
		[Token(Token = "0x600157E")]
		[Address(RVA = "0x18A93CC", Offset = "0x18A93CC", VA = "0x18A93CC")]
		private set
		{
		}
	}

	[Token(Token = "0x1700023E")]
	public string ActiveGroup
	{
		[Token(Token = "0x600157F")]
		[Address(RVA = "0x18A9400", Offset = "0x18A9400", VA = "0x18A9400")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700023F")]
	public TimeSpan TimeToNextAction
	{
		[Token(Token = "0x6001580")]
		[Address(RVA = "0x18A7908", Offset = "0x18A7908", VA = "0x18A7908")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000240")]
	public MilestoneCycle CurrentCycle
	{
		[Token(Token = "0x6001581")]
		[Address(RVA = "0x18A9408", Offset = "0x18A9408", VA = "0x18A9408")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000241")]
	public bool HasMilestoneActive
	{
		[Token(Token = "0x6001582")]
		[Address(RVA = "0x18A94E8", Offset = "0x18A94E8", VA = "0x18A94E8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x14000099")]
	public event Action<string> OnMilestoneChallengeInitialized
	{
		[Token(Token = "0x6001583")]
		[Address(RVA = "0x18A95E0", Offset = "0x18A95E0", VA = "0x18A95E0")]
		add
		{
		}
		[Token(Token = "0x6001584")]
		[Address(RVA = "0x18A96C8", Offset = "0x18A96C8", VA = "0x18A96C8")]
		remove
		{
		}
	}

	[Token(Token = "0x1400009A")]
	public event Action<string> OnMilestoneRewardAnimCompleted
	{
		[Token(Token = "0x6001585")]
		[Address(RVA = "0x18A97B0", Offset = "0x18A97B0", VA = "0x18A97B0")]
		add
		{
		}
		[Token(Token = "0x6001586")]
		[Address(RVA = "0x18A9898", Offset = "0x18A9898", VA = "0x18A9898")]
		remove
		{
		}
	}

	[Token(Token = "0x1400009B")]
	public event Action OnMilestoneExpired
	{
		[Token(Token = "0x6001587")]
		[Address(RVA = "0x18A9980", Offset = "0x18A9980", VA = "0x18A9980")]
		add
		{
		}
		[Token(Token = "0x6001588")]
		[Address(RVA = "0x18A9A68", Offset = "0x18A9A68", VA = "0x18A9A68")]
		remove
		{
		}
	}

	[Token(Token = "0x600157B")]
	[Address(RVA = "0x18A9300", Offset = "0x18A9300", VA = "0x18A9300")]
	public MilestoneEventManager()
	{
	}

	[Token(Token = "0x6001589")]
	[Address(RVA = "0x18A9B50", Offset = "0x18A9B50", VA = "0x18A9B50")]
	public List<Challenge> GetMilestoneChallenges()
	{
		return null;
	}

	[Token(Token = "0x600158A")]
	[Address(RVA = "0x18A9BE0", Offset = "0x18A9BE0", VA = "0x18A9BE0", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x600158B")]
	[Address(RVA = "0x18A9C9C", Offset = "0x18A9C9C", VA = "0x18A9C9C", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x600158C")]
	[Address(RVA = "0x18A9E04", Offset = "0x18A9E04", VA = "0x18A9E04", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x600158D")]
	[Address(RVA = "0x18AA160", Offset = "0x18AA160", VA = "0x18AA160")]
	private void OnKillEvent(string eventID)
	{
	}

	[Token(Token = "0x600158E")]
	[Address(RVA = "0x18AA4DC", Offset = "0x18AA4DC", VA = "0x18AA4DC")]
	private void RetryInitialize()
	{
	}

	[Token(Token = "0x600158F")]
	[Address(RVA = "0x18AAA84", Offset = "0x18AAA84", VA = "0x18AAA84")]
	private void OnChangeUser()
	{
	}

	[Token(Token = "0x6001590")]
	[Address(RVA = "0x18AAAE0", Offset = "0x18AAAE0", VA = "0x18AAAE0")]
	public void SetMilestoneStartTime(DateTime startTime)
	{
	}

	[Token(Token = "0x6001591")]
	[Address(RVA = "0x18AA5B0", Offset = "0x18AA5B0", VA = "0x18AA5B0")]
	public void InitializeMilestone(string milestoneId)
	{
	}

	[Token(Token = "0x6001592")]
	[Address(RVA = "0x18AB2E8", Offset = "0x18AB2E8", VA = "0x18AB2E8")]
	private void ManageMilestoneExpiration(bool flushMilestone)
	{
	}

	[Token(Token = "0x6001593")]
	[Address(RVA = "0x18AB974", Offset = "0x18AB974", VA = "0x18AB974")]
	[DebuggerHidden]
	private IEnumerator WaitAndShowRewardPopup(List<RewardsData.RewardDefinition> rewards)
	{
		return null;
	}

	[Token(Token = "0x6001594")]
	[Address(RVA = "0x18ABA08", Offset = "0x18ABA08", VA = "0x18ABA08")]
	private void ShowRewardsPopup(List<RewardsData.RewardDefinition> rewards)
	{
	}

	[Token(Token = "0x6001595")]
	[Address(RVA = "0x18ABF40", Offset = "0x18ABF40", VA = "0x18ABF40")]
	public void ForceLoadSounbank()
	{
	}

	[Token(Token = "0x6001596")]
	[Address(RVA = "0x18AB5D0", Offset = "0x18AB5D0", VA = "0x18AB5D0")]
	[DebuggerHidden]
	private IEnumerator LoadSoundBank()
	{
		return null;
	}

	[Token(Token = "0x6001597")]
	[Address(RVA = "0x18AA0C8", Offset = "0x18AA0C8", VA = "0x18AA0C8")]
	public void UnloadSoundBank()
	{
	}

	[Token(Token = "0x6001598")]
	[Address(RVA = "0x18AB414", Offset = "0x18AB414", VA = "0x18AB414")]
	private void InitializeChallenges()
	{
	}

	[Token(Token = "0x6001599")]
	[Address(RVA = "0x18ABFD8", Offset = "0x18ABFD8", VA = "0x18ABFD8")]
	private void InitializeMilestoneChallenges(List<string> challengeIds)
	{
	}

	[Token(Token = "0x600159A")]
	[Address(RVA = "0x18AC234", Offset = "0x18AC234", VA = "0x18AC234")]
	private void OnMilestoneChallengeCompleted(Challenge challenge)
	{
	}

	[Token(Token = "0x600159B")]
	[Address(RVA = "0x18AC354", Offset = "0x18AC354", VA = "0x18AC354")]
	[DebuggerHidden]
	private IEnumerator ShowMilestoneRewardSequence(Challenge challenge)
	{
		return null;
	}

	[Token(Token = "0x600159C")]
	[Address(RVA = "0x18AC3E8", Offset = "0x18AC3E8", VA = "0x18AC3E8")]
	public void UnsubscribeToTracker()
	{
	}

	[Token(Token = "0x600159D")]
	[Address(RVA = "0x18AC494", Offset = "0x18AC494", VA = "0x18AC494")]
	public void OnSerializedMilestoneLoaded(string milestoneId)
	{
	}

	[Token(Token = "0x600159E")]
	[Address(RVA = "0x18AC548", Offset = "0x18AC548", VA = "0x18AC548")]
	public int GetGroupIndexInMilestone(string groupId)
	{
		return default;
	}

	[Token(Token = "0x600159F")]
	[Address(RVA = "0x18A75B0", Offset = "0x18A75B0", VA = "0x18A75B0")]
	public bool HasSeenCurrentCycle()
	{
		return default;
	}

	[Token(Token = "0x60015A0")]
	[Address(RVA = "0x18AC638", Offset = "0x18AC638", VA = "0x18AC638")]
	public bool HasSeenCurrentGroup()
	{
		return default;
	}

	[Token(Token = "0x60015A1")]
	[Address(RVA = "0x18AAB9C", Offset = "0x18AAB9C", VA = "0x18AAB9C")]
	private void InitManager()
	{
	}

	[Token(Token = "0x60015A2")]
	[Address(RVA = "0x18AAFE4", Offset = "0x18AAFE4", VA = "0x18AAFE4")]
	private bool EvaluateMilestone(bool awardGroupReward)
	{
		return default;
	}

	[Token(Token = "0x60015A3")]
	[Address(RVA = "0x18AC724", Offset = "0x18AC724", VA = "0x18AC724")]
	private void PopulateGroup(string[] cyclesId, ref TimeSpan accumulatedCyclesTime, MilestoneGroup group, ref bool foundCurrentCycle)
	{
	}

	[Token(Token = "0x60015A4")]
	[Address(RVA = "0x18AD528", Offset = "0x18AD528", VA = "0x18AD528")]
	private void OnCollectiblesCollected(CollectiblesData.CollectiblesDictionaryEntry collectible, int collectiblesQuantity)
	{
	}

	[Token(Token = "0x60015A5")]
	[Address(RVA = "0x18ACA8C", Offset = "0x18ACA8C", VA = "0x18ACA8C")]
	private void AttemptToGrantCycleReward()
	{
	}

	[Token(Token = "0x60015A6")]
	[Address(RVA = "0x18AD780", Offset = "0x18AD780", VA = "0x18AD780")]
	private void TryAwardCurrentGroupReward()
	{
	}

	[Token(Token = "0x60015A7")]
	[Address(RVA = "0x18AB63C", Offset = "0x18AB63C", VA = "0x18AB63C")]
	private List<RewardsData.RewardDefinition> AttemptToGrantGroupReward(bool showSequence = true)
	{
		return null;
	}

	[Token(Token = "0x60015A8")]
	[Address(RVA = "0x18AD78C", Offset = "0x18AD78C", VA = "0x18AD78C")]
	private List<RewardsData.RewardDefinition> AwardGroupReward(string groupId, bool showSequence)
	{
		return null;
	}

	[Token(Token = "0x60015A9")]
	[Address(RVA = "0x18ADCB0", Offset = "0x18ADCB0", VA = "0x18ADCB0")]
	[DebuggerHidden]
	private IEnumerator ShowGroupRewardSequence(string groupId, int totalCycles, int completedCycles, string rewardId, bool showSequence, List<RewardsData.RewardDefinition> pickedRewards)
	{
		return null;
	}

	[Token(Token = "0x60015AA")]
	[Address(RVA = "0x18ADDBC", Offset = "0x18ADDBC", VA = "0x18ADDBC")]
	private PicksData.PicksDictionary GetRandomPick(List<PicksData.PicksDictionary> picksData)
	{
		return null;
	}

	[Token(Token = "0x60015AB")]
	[Address(RVA = "0x18AD1FC", Offset = "0x18AD1FC", VA = "0x18AD1FC")]
	private void HandleCycleChallenge()
	{
	}

	[Token(Token = "0x60015AC")]
	[Address(RVA = "0x18ADFCC", Offset = "0x18ADFCC", VA = "0x18ADFCC")]
	public void UpdateMilestoneManager()
	{
	}

	[Token(Token = "0x60015AD")]
	[Address(RVA = "0x18AE25C", Offset = "0x18AE25C", VA = "0x18AE25C")]
	private bool CreateCycleRewardPanel(Challenge challenge)
	{
		return default;
	}

	[Token(Token = "0x60015AE")]
	[Address(RVA = "0x18AE4B4", Offset = "0x18AE4B4", VA = "0x18AE4B4")]
	[DebuggerHidden]
	private IEnumerator ShowCycleRewardSequence(Challenge challenge)
	{
		return null;
	}

	[Token(Token = "0x60015AF")]
	[Address(RVA = "0x18AC324", Offset = "0x18AC324", VA = "0x18AC324")]
	private void CompleteCurrentCycle()
	{
	}

	[Token(Token = "0x60015B0")]
	[Address(RVA = "0x18AE518", Offset = "0x18AE518", VA = "0x18AE518")]
	private void SetGiftAwardedToCurrentCycle()
	{
	}

	[Token(Token = "0x60015B1")]
	[Address(RVA = "0x18AE548", Offset = "0x18AE548", VA = "0x18AE548")]
	public void KillMilestoneEvent()
	{
	}
}
