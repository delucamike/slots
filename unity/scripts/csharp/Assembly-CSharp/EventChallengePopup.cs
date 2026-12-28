using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Token(Token = "0x200041D")]
public abstract class EventChallengePopup<T> : BaseTemplatePanel, IPlayerFeedbackPanel where T : EventChallengePopup<T>
{
	[Token(Token = "0x2000D06")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A008", Offset = "0x83A008")]
	private sealed class _003CWaitAndPopulate_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004121")]
		[FieldOffset(Offset = "0x0")]
		internal SpecialEventsEffectsData.SpecialEffectsDictionaryValue.Dictionary _003CspecialEventsData_003E__0;

		[Token(Token = "0x4004122")]
		[FieldOffset(Offset = "0x0")]
		internal SpecialEventsData _003CspecialEventsDB_003E__0;

		[Token(Token = "0x4004123")]
		[FieldOffset(Offset = "0x0")]
		internal List<string>.Enumerator _0024locvar0;

		[Token(Token = "0x4004124")]
		[FieldOffset(Offset = "0x0")]
		internal RewardsData.RewardDefinition _003CchallengeReward_003E__1;

		[Token(Token = "0x4004125")]
		[FieldOffset(Offset = "0x0")]
		internal SpecialEvent _003CspecialEvent_003E__2;

		[Token(Token = "0x4004126")]
		[FieldOffset(Offset = "0x0")]
		internal EventChallengePopup<T> _0024this;

		[Token(Token = "0x4004127")]
		[FieldOffset(Offset = "0x0")]
		internal object _0024current;

		[Token(Token = "0x4004128")]
		[FieldOffset(Offset = "0x0")]
		internal bool _0024disposing;

		[Token(Token = "0x4004129")]
		[FieldOffset(Offset = "0x0")]
		internal int _0024PC;

		[Token(Token = "0x17000C47")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005537")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C48")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005538")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005535")]
		[DebuggerHidden]
		public _003CWaitAndPopulate_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005536")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005539")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600553A")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D07")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A068", Offset = "0x83A068")]
	private sealed class _003CWaitAndDeletePanel_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400412A")]
		[FieldOffset(Offset = "0x0")]
		internal EventChallengePopup<T> _0024this;

		[Token(Token = "0x400412B")]
		[FieldOffset(Offset = "0x0")]
		internal object _0024current;

		[Token(Token = "0x400412C")]
		[FieldOffset(Offset = "0x0")]
		internal bool _0024disposing;

		[Token(Token = "0x400412D")]
		[FieldOffset(Offset = "0x0")]
		internal int _0024PC;

		[Token(Token = "0x17000C49")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600553D")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C4A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600553E")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600553B")]
		[DebuggerHidden]
		public _003CWaitAndDeletePanel_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600553C")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600553F")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005540")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001878")]
	[FieldOffset(Offset = "0x0")]
	public EventChallengeController ChallengeList;

	[Token(Token = "0x4001879")]
	[FieldOffset(Offset = "0x0")]
	public Text TimeLeftDisplay;

	[Token(Token = "0x400187A")]
	[FieldOffset(Offset = "0x0")]
	public Text EffectTimerLeftDisplay;

	[Token(Token = "0x400187B")]
	[FieldOffset(Offset = "0x0")]
	public Color EffectTimerColorNormal;

	[Token(Token = "0x400187C")]
	[FieldOffset(Offset = "0x0")]
	public Color EffectTimerColorAlert;

	[Token(Token = "0x400187D")]
	[FieldOffset(Offset = "0x0")]
	public string EffectEndedDescriptionLoc;

	[Token(Token = "0x400187E")]
	[FieldOffset(Offset = "0x0")]
	public string ChallengeDescriptionLoc;

	[Token(Token = "0x400187F")]
	[FieldOffset(Offset = "0x0")]
	public Text ChallengeDescriptionTextBox;

	[Token(Token = "0x4001880")]
	[FieldOffset(Offset = "0x0")]
	public Button CloseButton;

	[Token(Token = "0x4001881")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	private string _endStateName;

	[Token(Token = "0x4001882")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	private string _timesUpLocalizationKey;

	[Token(Token = "0x4001883")]
	[FieldOffset(Offset = "0x0")]
	protected SpecialEvent.SpecialEventPopupDefinition _info;

	[Token(Token = "0x4001884")]
	[FieldOffset(Offset = "0x0")]
	protected List<Challenge> _challenges;

	[Token(Token = "0x4001885")]
	private const int _kNumberOfTimesTimerFlashesPerSecond = 4;

	[Token(Token = "0x4001886")]
	[FieldOffset(Offset = "0x0")]
	private DateTime _effectEndTime;

	[Token(Token = "0x4001887")]
	[FieldOffset(Offset = "0x0")]
	private TimeSpan _effectAlertTime;

	[Token(Token = "0x4001888")]
	[FieldOffset(Offset = "0x0")]
	private TimeSpan _effectAlertTimePreviousSecond;

	[Token(Token = "0x4001889")]
	[FieldOffset(Offset = "0x0")]
	private float _elapsedTime;

	[Token(Token = "0x400188A")]
	[FieldOffset(Offset = "0x0")]
	private TimeSpan _timespan;

	[Token(Token = "0x400188B")]
	[FieldOffset(Offset = "0x0")]
	private float _delayTimerUpdate;

	[Token(Token = "0x400188C")]
	[FieldOffset(Offset = "0x0")]
	private TimeSpan _effectTimespan;

	[Token(Token = "0x400188D")]
	[FieldOffset(Offset = "0x0")]
	private DateTime _currentTime;

	[Token(Token = "0x400188E")]
	[FieldOffset(Offset = "0x0")]
	private bool _shouldUpdateTimer;

	[Token(Token = "0x400188F")]
	[FieldOffset(Offset = "0x0")]
	private Action _onDismiss;

	[Token(Token = "0x600196F")]
	protected EventChallengePopup()
	{
	}

	[Token(Token = "0x6001970")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001971")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001972")]
	private SerializedSpecialEventsData.StackedSpecialEventEffect GetActiveEffectFromPreviousEvent(SpecialEvent currentEvent)
	{
		return null;
	}

	[Token(Token = "0x6001973")]
	private SerializedSpecialEventsData.StackedSpecialEventEffect GetActiveEffectWithPreviousEffects(List<string> effects)
	{
		return null;
	}

	[Token(Token = "0x6001974")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}

	[Token(Token = "0x6001975")]
	[DebuggerHidden]
	private IEnumerator WaitAndPopulate()
	{
		return null;
	}

	[Token(Token = "0x6001976")]
	protected abstract void OnPopulate();

	[Token(Token = "0x6001977")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001978")]
	private void Update()
	{
	}

	[Token(Token = "0x6001979")]
	private void OnSpecialEventExpired(SpecialEvent specialEvent)
	{
	}

	[Token(Token = "0x600197A")]
	public void Close()
	{
	}

	[Token(Token = "0x600197B")]
	[DebuggerHidden]
	private IEnumerator WaitAndDeletePanel()
	{
		return null;
	}

	[Token(Token = "0x600197C")]
	private void DeletePanel(Scene oldScn, Scene newScene)
	{
	}

	[Token(Token = "0x600197D")]
	private void DeletePanel(ChallengeLine challenge)
	{
	}
}
