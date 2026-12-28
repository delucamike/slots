using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Bhvr;
using DeltaDNA;
using Il2CppDummyDll;

[Token(Token = "0x20001AB")]
public class DeltaDNAManager : ManagerSingleton<DeltaDNAManager>
{
	[Token(Token = "0x20001AC")]
	public class DecisionPoints
	{
		[Token(Token = "0x4000802")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public static string sOnSlotEnter;

		[Token(Token = "0x4000803")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public static string sOnSlotEnter2;

		[Token(Token = "0x4000804")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public static string sOnShopEnter;

		[Token(Token = "0x4000805")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public static string sOnLobbyEnter;

		[Token(Token = "0x4000806")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public static string sOnLoadingScreen;

		[Token(Token = "0x4000807")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public static string sOnLevelUp;

		[Token(Token = "0x4000808")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public static string sOnShopExit;

		[Token(Token = "0x4000809")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public static string sOnMainMenu;

		[Token(Token = "0x400080A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public static string sOnCheckNewSpecialEvents;

		[Token(Token = "0x400080B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public static string sOnCheckNewCommunityEvents;

		[Token(Token = "0x400080C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		public static string sOnCheckSales;

		[Token(Token = "0x400080D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		public static string sOnAdCheck;

		[Token(Token = "0x400080E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		public static string sOnCrossPromoAdCheck;

		[Token(Token = "0x400080F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		public static string sOnMilestoneEventSales;

		[Token(Token = "0x4000810")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		public static string sOnCheckMilestoneEvent;

		[Token(Token = "0x4000811")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
		public static string sOnCheckTournamentRankUpdated;

		[Token(Token = "0x4000812")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
		public static string sOnCheckFreeGift;

		[Token(Token = "0x4000813")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
		public static string sOnLockedSlotClick;

		[Token(Token = "0x4000814")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
		public static string sOnMainMenu2;

		[Token(Token = "0x4000815")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
		public static string sOnAppIdle;

		[Token(Token = "0x4000816")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
		public static string sOnAppFocus;

		[Token(Token = "0x4000817")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
		public static string sOnLowBalance;

		[Token(Token = "0x4000818")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
		public static string sDeeplink;

		[Token(Token = "0x600094A")]
		[Address(RVA = "0x92AC78", Offset = "0x92AC78", VA = "0x92AC78")]
		public DecisionPoints()
		{
		}
	}

	[Token(Token = "0x40007F5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static Debug.ToggleLogStyle DeltaDNALog;

	[Token(Token = "0x40007F6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public bool ForceGameGeneratedUserId;

	[Token(Token = "0x40007F7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private string _connectedId;

	[Token(Token = "0x40007F8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8214F4", Offset = "0x8214F4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8214F4", Offset = "0x8214F4")]
	private Action m_OnDeltaDNAInitialized;

	[Token(Token = "0x40007F9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	public string ResourceDatabaseVersion;

	[Token(Token = "0x40007FA")]
	public const string kDDNAParameters = "parameters";

	[Token(Token = "0x40007FC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private List<IDeltaDNAListener> _listeners;

	[Token(Token = "0x40007FD")]
	private const string _kDeeplinkURLParameter = "deeplinkUrl";

	[Token(Token = "0x40007FE")]
	private const float _kSendEventsRate = 60f;

	[Token(Token = "0x40007FF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private float _elapsedTime;

	[Token(Token = "0x4000800")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private List<IDeltaDNAListener> _listenersToAdd;

	[Token(Token = "0x4000801")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private List<IDeltaDNAListener> _listenersToRemove;

	[Token(Token = "0x170000E2")]
	[field: Token(Token = "0x40007FB")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821530", Offset = "0x821530")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x821530", Offset = "0x821530")]
	public bool Initialized
	{
		[Token(Token = "0x6000936")]
		[Address(RVA = "0x929DC0", Offset = "0x929DC0", VA = "0x929DC0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82156C", Offset = "0x82156C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000937")]
		[Address(RVA = "0x929DC8", Offset = "0x929DC8", VA = "0x929DC8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82157C", Offset = "0x82157C")]
		private set
		{
		}
	}

	[Token(Token = "0x170000E3")]
	public bool StartedAndInitialized
	{
		[Token(Token = "0x6000938")]
		[Address(RVA = "0x929DD4", Offset = "0x929DD4", VA = "0x929DD4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000E4")]
	public List<IDeltaDNAListener> Listeners
	{
		[Token(Token = "0x6000939")]
		[Address(RVA = "0x928628", Offset = "0x928628", VA = "0x928628")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000E5")]
	private bool _isPlayerAlreadyConnected
	{
		[Token(Token = "0x600093A")]
		[Address(RVA = "0x929EE4", Offset = "0x929EE4", VA = "0x929EE4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000E6")]
	public List<IDeltaDNAListener> ListenersToRemove
	{
		[Token(Token = "0x6000945")]
		[Address(RVA = "0x928630", Offset = "0x928630", VA = "0x928630")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x14000062")]
	public event Action OnDeltaDNAInitialized
	{
		[Token(Token = "0x600092E")]
		[Address(RVA = "0x928AF8", Offset = "0x928AF8", VA = "0x928AF8")]
		add
		{
		}
		[Token(Token = "0x600092F")]
		[Address(RVA = "0x928BE0", Offset = "0x928BE0", VA = "0x928BE0")]
		remove
		{
		}
	}

	[Token(Token = "0x600092D")]
	[Address(RVA = "0x9289F0", Offset = "0x9289F0", VA = "0x9289F0")]
	public DeltaDNAManager()
	{
	}

	[Token(Token = "0x6000930")]
	[Address(RVA = "0x928CC8", Offset = "0x928CC8", VA = "0x928CC8", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000931")]
	[Address(RVA = "0x928DD8", Offset = "0x928DD8", VA = "0x928DD8", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6000932")]
	[Address(RVA = "0x928E84", Offset = "0x928E84", VA = "0x928E84")]
	private void ConnectToDeltaDNA()
	{
	}

	[Token(Token = "0x6000933")]
	[Address(RVA = "0x92944C", Offset = "0x92944C", VA = "0x92944C")]
	public void ToggleAndroidPushNotifitcations()
	{
	}

	[Token(Token = "0x6000934")]
	[Address(RVA = "0x929880", Offset = "0x929880", VA = "0x929880")]
	private void StartedWithPushNotifications(string param)
	{
	}

	[Token(Token = "0x6000935")]
	[Address(RVA = "0x929A7C", Offset = "0x929A7C", VA = "0x929A7C")]
	public void RespondToEngagment(Engagement response)
	{
	}

	[Token(Token = "0x600093B")]
	[Address(RVA = "0x9291BC", Offset = "0x9291BC", VA = "0x9291BC")]
	private void GameSpecificPreConnect()
	{
	}

	[Token(Token = "0x600093C")]
	[Address(RVA = "0x9295A4", Offset = "0x9295A4", VA = "0x9295A4")]
	private void GameSpecificPostConnect()
	{
	}

	[Token(Token = "0x600093D")]
	[Address(RVA = "0x92A000", Offset = "0x92A000", VA = "0x92A000", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x600093E")]
	[Address(RVA = "0x92A050", Offset = "0x92A050", VA = "0x92A050")]
	private void Update()
	{
	}

	[Token(Token = "0x600093F")]
	[Address(RVA = "0x91E788", Offset = "0x91E788", VA = "0x91E788")]
	public void Upload()
	{
	}

	[Token(Token = "0x6000940")]
	[Address(RVA = "0x92A2A0", Offset = "0x92A2A0", VA = "0x92A2A0")]
	public void RefreshConnectedUser()
	{
	}

	[Token(Token = "0x6000941")]
	[Address(RVA = "0x92A480", Offset = "0x92A480", VA = "0x92A480")]
	private void OnEngagementAction(ImageMessage.EventArgs args)
	{
	}

	[Token(Token = "0x6000942")]
	[Address(RVA = "0x929BB4", Offset = "0x929BB4", VA = "0x929BB4")]
	private void ManageMessageResponse(Engagement response)
	{
	}

	[Token(Token = "0x6000943")]
	[Address(RVA = "0x92A4AC", Offset = "0x92A4AC", VA = "0x92A4AC")]
	public void OnEngagementRequestFailed(Exception e)
	{
	}

	[Token(Token = "0x6000944")]
	[Address(RVA = "0x92A65C", Offset = "0x92A65C", VA = "0x92A65C")]
	public void AddListener(IDeltaDNAListener listener)
	{
	}

	[Token(Token = "0x6000946")]
	[Address(RVA = "0x92A74C", Offset = "0x92A74C", VA = "0x92A74C")]
	public void RemoveListener(IDeltaDNAListener listener)
	{
	}

	[Token(Token = "0x6000947")]
	[Address(RVA = "0x92A838", Offset = "0x92A838", VA = "0x92A838")]
	public void RequestEngagement(string decisionPoint, [Optional] Dictionary<string, object> parameters)
	{
	}

	[Token(Token = "0x6000948")]
	[Address(RVA = "0x929884", Offset = "0x929884", VA = "0x929884")]
	private void ManagePushNotification(string param)
	{
	}
}
