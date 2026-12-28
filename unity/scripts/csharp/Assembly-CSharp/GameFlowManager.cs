using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Analytics;
using Bhvr;
using Hsm;
using Il2CppDummyDll;

[Token(Token = "0x200017C")]
public class GameFlowManager : ManagerSingleton<GameFlowManager>
{
	[Token(Token = "0x200017D")]
	private struct LocationDetail
	{
		[Token(Token = "0x40006F8")]
		[FieldOffset(Offset = "0x0")]
		public string Previous;

		[Token(Token = "0x40006F9")]
		[FieldOffset(Offset = "0x8")]
		public string Current;

		[Token(Token = "0x40006FA")]
		[FieldOffset(Offset = "0x10")]
		public string Next;

		[Token(Token = "0x600078C")]
		[Address(RVA = "0x190190C", Offset = "0x190190C", VA = "0x190190C")]
		public void Progress()
		{
		}
	}

	[Token(Token = "0x200017E")]
	public enum DeeplinkType
	{
		[Token(Token = "0x40006FC")]
		None,
		[Token(Token = "0x40006FD")]
		World,
		[Token(Token = "0x40006FE")]
		Slot,
		[Token(Token = "0x40006FF")]
		ShopScreen,
		[Token(Token = "0x4000700")]
		LoyaltyScreen,
		[Token(Token = "0x4000701")]
		RedeemCode
	}

	[Token(Token = "0x200017F")]
	public class DeeplinkData
	{
		[Token(Token = "0x4000702")]
		[FieldOffset(Offset = "0x10")]
		public DeeplinkType LinkType;

		[Token(Token = "0x4000703")]
		[FieldOffset(Offset = "0x18")]
		public string LinkTarget;

		[Token(Token = "0x4000704")]
		[FieldOffset(Offset = "0x20")]
		public string campaignID;

		[Token(Token = "0x600078D")]
		[Address(RVA = "0x18FE1E8", Offset = "0x18FE1E8", VA = "0x18FE1E8")]
		public DeeplinkData()
		{
		}

		[Token(Token = "0x600078E")]
		[Address(RVA = "0x18FEED8", Offset = "0x18FEED8", VA = "0x18FEED8")]
		public DeeplinkData(DeeplinkType linkType, string linkTarget, string campaignID = "")
		{
		}

		[Token(Token = "0x600078F")]
		[Address(RVA = "0x18FE07C", Offset = "0x18FE07C", VA = "0x18FE07C")]
		public static DeeplinkData NoneDeeplink()
		{
			return null;
		}

		[Token(Token = "0x6000790")]
		[Address(RVA = "0x18EC854", Offset = "0x18EC854", VA = "0x18EC854")]
		public void ResetQueuedData()
		{
		}
	}

	[Token(Token = "0x2000AC2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FB20", Offset = "0x81FB20")]
	private sealed class _003CWaitForDeltaDNAAndSendDeeplinkEngagement_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003565")]
		[FieldOffset(Offset = "0x10")]
		internal Dictionary<string, object> parameters;

		[Token(Token = "0x4003566")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003567")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003568")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000945")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A5D")]
			[Address(RVA = "0x19016A0", Offset = "0x19016A0", VA = "0x19016A0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000946")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A5E")]
			[Address(RVA = "0x19016A8", Offset = "0x19016A8", VA = "0x19016A8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A5B")]
		[Address(RVA = "0x18FEF84", Offset = "0x18FEF84", VA = "0x18FEF84")]
		[DebuggerHidden]
		public _003CWaitForDeltaDNAAndSendDeeplinkEngagement_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004A5C")]
		[Address(RVA = "0x190154C", Offset = "0x190154C", VA = "0x190154C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A5F")]
		[Address(RVA = "0x19016B0", Offset = "0x19016B0", VA = "0x19016B0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A60")]
		[Address(RVA = "0x19016C4", Offset = "0x19016C4", VA = "0x19016C4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AC6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FBB0", Offset = "0x81FBB0")]
	private sealed class _003CWaitForGameToBeReady_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003572")]
		[FieldOffset(Offset = "0x10")]
		internal GameFlowManager _0024this;

		[Token(Token = "0x4003573")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003574")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003575")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000947")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A69")]
			[Address(RVA = "0x19017BC", Offset = "0x19017BC", VA = "0x19017BC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000948")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A6A")]
			[Address(RVA = "0x19017C4", Offset = "0x19017C4", VA = "0x19017C4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A67")]
		[Address(RVA = "0x1900F8C", Offset = "0x1900F8C", VA = "0x1900F8C")]
		[DebuggerHidden]
		public _003CWaitForGameToBeReady_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004A68")]
		[Address(RVA = "0x1901728", Offset = "0x1901728", VA = "0x1901728", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A6B")]
		[Address(RVA = "0x19017CC", Offset = "0x19017CC", VA = "0x19017CC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A6C")]
		[Address(RVA = "0x19017E0", Offset = "0x19017E0", VA = "0x19017E0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AC7")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FC10", Offset = "0x81FC10")]
	private sealed class _003CShowNoConnectionPopup_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003576")]
		[FieldOffset(Offset = "0x10")]
		internal LocalizationManager _003Clocalization_003E__0;

		[Token(Token = "0x4003577")]
		[FieldOffset(Offset = "0x18")]
		internal MessageBoxPanel _003CmessagePanel_003E__0;

		[Token(Token = "0x4003578")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003579")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400357A")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x400357B")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000949")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A6F")]
			[Address(RVA = "0x190141C", Offset = "0x190141C", VA = "0x190141C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700094A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A70")]
			[Address(RVA = "0x1901424", Offset = "0x1901424", VA = "0x1901424", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A6D")]
		[Address(RVA = "0x1900FF0", Offset = "0x1900FF0", VA = "0x1900FF0")]
		[DebuggerHidden]
		public _003CShowNoConnectionPopup_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004A6E")]
		[Address(RVA = "0x1901088", Offset = "0x1901088", VA = "0x1901088", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A71")]
		[Address(RVA = "0x190142C", Offset = "0x190142C", VA = "0x190142C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A72")]
		[Address(RVA = "0x1901440", Offset = "0x1901440", VA = "0x1901440", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004A73")]
		[Address(RVA = "0x19014A4", Offset = "0x19014A4", VA = "0x19014A4")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x40006C1")]
	[FieldOffset(Offset = "0x18")]
	public string FirstLobbyId;

	[Token(Token = "0x40006C2")]
	[FieldOffset(Offset = "0x20")]
	public TutorialSceneSelection TutorialSceneSelection;

	[Token(Token = "0x40006C3")]
	public const string DefaultSceneId = "LoadingScene";

	[Token(Token = "0x40006C4")]
	public const string _kRewardID = "Reward_Redeemed_Code";

	[Token(Token = "0x40006C5")]
	[FieldOffset(Offset = "0x28")]
	public float TutorialIdleTime;

	[Token(Token = "0x40006C6")]
	[FieldOffset(Offset = "0x30")]
	public Action<string, IEnumerator> LoadSceneAction;

	[Token(Token = "0x40006C7")]
	[FieldOffset(Offset = "0x38")]
	private DateTime UNIX_YEAR_0;

	[Token(Token = "0x40006C8")]
	private const string _kNoConnectionHeaderId = "Popup_Error_NoConnection_title";

	[Token(Token = "0x40006C9")]
	private const string _kNoConnectionDescriptionId = "Popup_Error_NoConnection_desc";

	[Token(Token = "0x40006CA")]
	private const string _kBtnOk = "btn_ok";

	[Token(Token = "0x40006CB")]
	[FieldOffset(Offset = "0x48")]
	public string WelcomeAudio;

	[Token(Token = "0x40006CC")]
	[FieldOffset(Offset = "0x50")]
	public SceneTransition FirstTransition;

	[Token(Token = "0x40006CD")]
	[FieldOffset(Offset = "0x58")]
	public SceneTransition FirstTransitionExpiredApp;

	[Token(Token = "0x40006CE")]
	[FieldOffset(Offset = "0x60")]
	protected StateMachine _flowStateMachine;

	[Token(Token = "0x40006CF")]
	[FieldOffset(Offset = "0x68")]
	public Action<string> OnSpinStart;

	[Token(Token = "0x40006D0")]
	[FieldOffset(Offset = "0x70")]
	public Action<string> OnSpinEnd;

	[Token(Token = "0x40006D1")]
	[FieldOffset(Offset = "0x78")]
	public Action OnComplimentarySpinStarted;

	[Token(Token = "0x40006D2")]
	[FieldOffset(Offset = "0x80")]
	public Action OnComplimentarySpinEnded;

	[Token(Token = "0x40006D3")]
	[FieldOffset(Offset = "0x88")]
	public Action<SlotMachine> OnSlotMachineLoaded;

	[Token(Token = "0x40006D4")]
	[FieldOffset(Offset = "0x90")]
	public Action OnApplicationQuitCallback;

	[Token(Token = "0x40006D5")]
	[FieldOffset(Offset = "0x98")]
	public Action<bool> OnApplicationPauseCallback;

	[Token(Token = "0x40006D6")]
	[FieldOffset(Offset = "0xA0")]
	public Action<bool> OnApplicationFocusCallback;

	[Token(Token = "0x40006D7")]
	[FieldOffset(Offset = "0xA8")]
	private LocationDetail _world;

	[Token(Token = "0x40006D8")]
	[FieldOffset(Offset = "0xC0")]
	private LocationDetail _slot;

	[Token(Token = "0x40006D9")]
	[FieldOffset(Offset = "0xD8")]
	private bool _inSpin;

	[Token(Token = "0x40006DB")]
	[FieldOffset(Offset = "0xE0")]
	private DeeplinkData _queuedDeeplink;

	[Token(Token = "0x40006DC")]
	private const string _kTypeKey = "type";

	[Token(Token = "0x40006DD")]
	private const string _kTargetKey = "target";

	[Token(Token = "0x40006DE")]
	private const string _kCampaignID = "cID";

	[Token(Token = "0x40006DF")]
	private const string _kPromotionID = "promoID";

	[Token(Token = "0x40006E0")]
	private const string _kChannel = "channel";

	[Token(Token = "0x40006E1")]
	private const string _kWorldTypeID = "world";

	[Token(Token = "0x40006E2")]
	private const string _kSlotTypeID = "slot";

	[Token(Token = "0x40006E3")]
	private const string _kShopTypeID = "shop";

	[Token(Token = "0x40006E4")]
	private const string _kLoyaltyTypeID = "loyalty";

	[Token(Token = "0x40006E5")]
	private const string _kRedeemCodeTypeID = "code";

	[Token(Token = "0x40006E6")]
	private const string _kCoinsCodeID = "coins";

	[Token(Token = "0x40006E7")]
	private const string _kLoyaltyPointsCodeID = "loyalty";

	[Token(Token = "0x40006E8")]
	private const string _kEllenPointsCodeID = "ellen_points";

	[Token(Token = "0x40006E9")]
	private const string _kEventCodeID = "event";

	[Token(Token = "0x40006EA")]
	private const string _kEventDuration = "eventDuration";

	[Token(Token = "0x40006EB")]
	private const string _kEventStart = "eventStart";

	[Token(Token = "0x40006EC")]
	private const string _kEventEnd = "eventEnd";

	[Token(Token = "0x40006ED")]
	private const string _kEventIsUTC = "eventIsUTC";

	[Token(Token = "0x40006EE")]
	private const string _kFreebiesCodeID = "freebies";

	[Token(Token = "0x40006EF")]
	private const string _kRewardButtonID = "btn_thanks";

	[Token(Token = "0x40006F0")]
	private const string _kRewardTitleID = "Reward_Deeplink_title";

	[Token(Token = "0x40006F1")]
	private const string _kRewardCreditsDescID = "Reward_Deeplink_Credits_desc";

	[Token(Token = "0x40006F2")]
	private const string _kRewardEllenPointsDescID = "Reward_Deeplink_EllenPoints_desc";

	[Token(Token = "0x40006F3")]
	private const string _kRewardLoyaltyDescID = "Reward_Deeplink_Loyalty_desc";

	[Token(Token = "0x40006F4")]
	private const string _kRewardFreebiesDescID = "Reward_Deeplink_Freebies_Spins_desc";

	[Token(Token = "0x40006F5")]
	private const string _kRewardFreebiesMetafeatureDescID = "Reward_Deeplink_Freebies_Metafeature_desc";

	[Token(Token = "0x40006F6")]
	[FieldOffset(Offset = "0xE8")]
	private ChangeSceneEvent _currentSceneChangeAnalytics;

	[Token(Token = "0x170000C4")]
	public string VideoPath
	{
		[Token(Token = "0x6000754")]
		[Address(RVA = "0x18F7B84", Offset = "0x18F7B84", VA = "0x18F7B84")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000C5")]
	public SlotMachine CurrentSlotMachine
	{
		[Token(Token = "0x6000755")]
		[Address(RVA = "0x18FE014", Offset = "0x18FE014", VA = "0x18FE014")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000C6")]
	[field: Token(Token = "0x40006DA")]
	[field: FieldOffset(Offset = "0xD9")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FA28", Offset = "0x81FA28")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81FA28", Offset = "0x81FA28")]
	public bool InLoginOrLogout
	{
		[Token(Token = "0x6000756")]
		[Address(RVA = "0x18EC5D0", Offset = "0x18EC5D0", VA = "0x18EC5D0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FAA0", Offset = "0x81FAA0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000757")]
		[Address(RVA = "0x18EC5D8", Offset = "0x18EC5D8", VA = "0x18EC5D8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FAB0", Offset = "0x81FAB0")]
		set
		{
		}
	}

	[Token(Token = "0x170000C7")]
	public DeeplinkData QueuedDeeplink
	{
		[Token(Token = "0x6000758")]
		[Address(RVA = "0x18EC790", Offset = "0x18EC790", VA = "0x18EC790")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000759")]
		[Address(RVA = "0x18FE0D4", Offset = "0x18FE0D4", VA = "0x18FE0D4")]
		private set
		{
		}
	}

	[Token(Token = "0x170000C8")]
	public bool HasQueuedScene
	{
		[Token(Token = "0x600075A")]
		[Address(RVA = "0x18EC674", Offset = "0x18EC674", VA = "0x18EC674")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000C9")]
	[field: Token(Token = "0x40006F7")]
	[field: FieldOffset(Offset = "0xF0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FA64", Offset = "0x81FA64")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81FA64", Offset = "0x81FA64")]
	public KochavaAnalyticsAdapter KochavaAdapter
	{
		[Token(Token = "0x600075B")]
		[Address(RVA = "0x18FE0DC", Offset = "0x18FE0DC", VA = "0x18FE0DC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FAC0", Offset = "0x81FAC0")]
		get
		{
			return null;
		}
		[Token(Token = "0x600075C")]
		[Address(RVA = "0x18FE0E4", Offset = "0x18FE0E4", VA = "0x18FE0E4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81FAD0", Offset = "0x81FAD0")]
		private set
		{
		}
	}

	[Token(Token = "0x170000CA")]
	public bool InAutoSpin
	{
		[Token(Token = "0x600076E")]
		[Address(RVA = "0x1900564", Offset = "0x1900564", VA = "0x1900564")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000CB")]
	public string PreviousSceneId
	{
		[Token(Token = "0x6000771")]
		[Address(RVA = "0x18F034C", Offset = "0x18F034C", VA = "0x18F034C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000CC")]
	public string CurrentSceneId
	{
		[Token(Token = "0x6000772")]
		[Address(RVA = "0x18EC5E4", Offset = "0x18EC5E4", VA = "0x18EC5E4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000CD")]
	public string NextSceneId
	{
		[Token(Token = "0x6000773")]
		[Address(RVA = "0x1900750", Offset = "0x1900750", VA = "0x1900750")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000CE")]
	public bool IsInSpinSequence
	{
		[Token(Token = "0x600077D")]
		[Address(RVA = "0x18EE1F0", Offset = "0x18EE1F0", VA = "0x18EE1F0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000753")]
	[Address(RVA = "0x18FDF18", Offset = "0x18FDF18", VA = "0x18FDF18")]
	public GameFlowManager()
	{
	}

	[Token(Token = "0x600075D")]
	[Address(RVA = "0x18FE0EC", Offset = "0x18FE0EC", VA = "0x18FE0EC", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x600075E")]
	[Address(RVA = "0x18FE278", Offset = "0x18FE278", VA = "0x18FE278", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x600075F")]
	[Address(RVA = "0x18FE438", Offset = "0x18FE438", VA = "0x18FE438", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000760")]
	[Address(RVA = "0x18FE5E8", Offset = "0x18FE5E8", VA = "0x18FE5E8")]
	private void CheckDeeplinks()
	{
	}

	[Token(Token = "0x6000761")]
	[Address(RVA = "0x18FEAF8", Offset = "0x18FEAF8", VA = "0x18FEAF8")]
	private void OnApplicationPause(bool pause)
	{
	}

	[Token(Token = "0x6000762")]
	[Address(RVA = "0x18FEBB4", Offset = "0x18FEBB4", VA = "0x18FEBB4")]
	private void OnApplicationFocus(bool focus)
	{
	}

	[Token(Token = "0x6000763")]
	[Address(RVA = "0x18FEC3C", Offset = "0x18FEC3C", VA = "0x18FEC3C", Slot = "6")]
	[GameObjectUtils.IgnoreWebGLWarning]
	protected override void OnApplicationQuit()
	{
	}

	[Token(Token = "0x6000764")]
	[Address(RVA = "0x18FECEC", Offset = "0x18FECEC", VA = "0x18FECEC")]
	private void Update()
	{
	}

	[Token(Token = "0x6000765")]
	[Address(RVA = "0x18FE614", Offset = "0x18FE614", VA = "0x18FE614")]
	private string GetLaunchingUrl(bool consumeUrl = false)
	{
		return null;
	}

	[Token(Token = "0x6000766")]
	[Address(RVA = "0x18FE6DC", Offset = "0x18FE6DC", VA = "0x18FE6DC")]
	public void ParseDeeplink(string deeplinkURL)
	{
	}

	[Token(Token = "0x6000767")]
	[Address(RVA = "0x18FEF18", Offset = "0x18FEF18", VA = "0x18FEF18")]
	[DebuggerHidden]
	private IEnumerator WaitForDeltaDNAAndSendDeeplinkEngagement(Dictionary<string, object> parameters)
	{
		return null;
	}

	[Token(Token = "0x6000768")]
	[Address(RVA = "0x18EFE28", Offset = "0x18EFE28", VA = "0x18EFE28")]
	public void HandleQueuedDeeplink()
	{
	}

	[Token(Token = "0x6000769")]
	[Address(RVA = "0x18FED34", Offset = "0x18FED34", VA = "0x18FED34")]
	private DeeplinkType GetDeeplinkType(string typeID)
	{
		return default;
	}

	[Token(Token = "0x600076A")]
	[Address(RVA = "0x18FF00C", Offset = "0x18FF00C", VA = "0x18FF00C")]
	private void OnRedeemedCodeHandler(bool success, Dictionary<string, object> content, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x600076B")]
	[Address(RVA = "0x1900438", Offset = "0x1900438", VA = "0x1900438")]
	private void ApplyGrantedReward(RewardsData.RewardDefinition reward, MessageBoxPanel panel)
	{
	}

	[Token(Token = "0x600076C")]
	[Address(RVA = "0x18F6120", Offset = "0x18F6120", VA = "0x18F6120")]
	public void HandleSpinStart()
	{
	}

	[Token(Token = "0x600076D")]
	[Address(RVA = "0x18F6218", Offset = "0x18F6218", VA = "0x18F6218")]
	public void HandleSpinEnd()
	{
	}

	[Token(Token = "0x600076F")]
	[Address(RVA = "0x1900618", Offset = "0x1900618", VA = "0x1900618")]
	public bool InActiveSlot()
	{
		return default;
	}

	[Token(Token = "0x6000770")]
	[Address(RVA = "0x1900658", Offset = "0x1900658", VA = "0x1900658")]
	public bool InSpinningSlot()
	{
		return default;
	}

	[Token(Token = "0x6000774")]
	[Address(RVA = "0x18F8448", Offset = "0x18F8448", VA = "0x18F8448")]
	public bool IsInLobby()
	{
		return default;
	}

	[Token(Token = "0x6000775")]
	[Address(RVA = "0x1900690", Offset = "0x1900690", VA = "0x1900690")]
	public bool IsInSlot()
	{
		return default;
	}

	[Token(Token = "0x6000776")]
	[Address(RVA = "0x19007E0", Offset = "0x19007E0", VA = "0x19007E0")]
	public bool IsCurrentWorld(string worldLobbyId)
	{
		return default;
	}

	[Token(Token = "0x6000777")]
	[Address(RVA = "0x1900860", Offset = "0x1900860", VA = "0x1900860")]
	public bool IsCurrentLobby(string worldLobbyId)
	{
		return default;
	}

	[Token(Token = "0x6000778")]
	[Address(RVA = "0x190092C", Offset = "0x190092C", VA = "0x190092C")]
	public bool IsCurrentSlot(string slotId)
	{
		return default;
	}

	[Token(Token = "0x6000779")]
	[Address(RVA = "0x19009AC", Offset = "0x19009AC", VA = "0x19009AC")]
	public bool IsInTransition()
	{
		return default;
	}

	[Token(Token = "0x600077A")]
	[Address(RVA = "0x1900AB8", Offset = "0x1900AB8", VA = "0x1900AB8")]
	public bool IsGameIdle()
	{
		return default;
	}

	[Token(Token = "0x600077B")]
	[Address(RVA = "0x1900B5C", Offset = "0x1900B5C", VA = "0x1900B5C")]
	public bool IsGameIdleOrSpinning()
	{
		return default;
	}

	[Token(Token = "0x600077C")]
	[Address(RVA = "0x1900BF0", Offset = "0x1900BF0", VA = "0x1900BF0")]
	public string GetCurrentSlotId()
	{
		return null;
	}

	[Token(Token = "0x600077E")]
	[Address(RVA = "0x18F236C", Offset = "0x18F236C", VA = "0x18F236C")]
	public void EnteringSlot(string slotId)
	{
	}

	[Token(Token = "0x600077F")]
	[Address(RVA = "0x18EE988", Offset = "0x18EE988", VA = "0x18EE988")]
	public void EnteringLobby(string lobbyId)
	{
	}

	[Token(Token = "0x6000780")]
	[Address(RVA = "0x18EF97C", Offset = "0x18EF97C", VA = "0x18EF97C")]
	public void EnteredScene()
	{
	}

	[Token(Token = "0x6000781")]
	[Address(RVA = "0x1900CA0", Offset = "0x1900CA0", VA = "0x1900CA0")]
	public void Back()
	{
	}

	[Token(Token = "0x6000782")]
	[Address(RVA = "0x1900DDC", Offset = "0x1900DDC", VA = "0x1900DDC")]
	public void ForceCDNUpdateReboot()
	{
	}

	[Token(Token = "0x6000783")]
	[Address(RVA = "0x1900E70", Offset = "0x1900E70", VA = "0x1900E70")]
	public void ForceSoftReboot()
	{
	}

	[Token(Token = "0x6000784")]
	[Address(RVA = "0x1900F04", Offset = "0x1900F04", VA = "0x1900F04")]
	public void BackToWorldOnSaveLoaded()
	{
	}

	[Token(Token = "0x6000785")]
	[Address(RVA = "0x1900F14", Offset = "0x1900F14", VA = "0x1900F14")]
	private void OnLoginLogout()
	{
	}

	[Token(Token = "0x6000786")]
	public bool IsInState<T>() where T : StateT<GameFlowManager, FSMStateData>
	{
		return default;
	}

	[Token(Token = "0x6000787")]
	[Address(RVA = "0x18EA71C", Offset = "0x18EA71C", VA = "0x18EA71C")]
	public void ShutdownStateMachine()
	{
	}

	[Token(Token = "0x6000788")]
	[Address(RVA = "0x18FEF8C", Offset = "0x18FEF8C", VA = "0x18FEF8C")]
	public void SetSceneTransitionSource(NavigationSources source)
	{
	}

	[Token(Token = "0x6000789")]
	[Address(RVA = "0x18EF964", Offset = "0x18EF964", VA = "0x18EF964")]
	public NavigationSources GetSceneTransitionSource()
	{
		return default;
	}

	[Token(Token = "0x600078A")]
	[Address(RVA = "0x1900F20", Offset = "0x1900F20", VA = "0x1900F20")]
	[DebuggerHidden]
	public IEnumerator WaitForGameToBeReady()
	{
		return null;
	}

	[Token(Token = "0x600078B")]
	[Address(RVA = "0x1900F94", Offset = "0x1900F94", VA = "0x1900F94")]
	[DebuggerHidden]
	public IEnumerator ShowNoConnectionPopup()
	{
		return null;
	}
}
