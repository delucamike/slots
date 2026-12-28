using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Analytics;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x2000202")]
public class UserState
{
	[Token(Token = "0x2000B1E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8259D8", Offset = "0x8259D8")]
	private sealed class _003CWaitForGameToBeReadyAndShowPopup_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40036F8")]
		[FieldOffset(Offset = "0x10")]
		internal string popupId;

		[Token(Token = "0x40036F9")]
		[FieldOffset(Offset = "0x18")]
		internal PopupData.PopupDefinition _003CpopupDef_003E__0;

		[Token(Token = "0x40036FA")]
		[FieldOffset(Offset = "0x58")]
		internal object _0024current;

		[Token(Token = "0x40036FB")]
		[FieldOffset(Offset = "0x60")]
		internal bool _0024disposing;

		[Token(Token = "0x40036FC")]
		[FieldOffset(Offset = "0x64")]
		internal int _0024PC;

		[Token(Token = "0x40036FD")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x40036FE")]
		[FieldOffset(Offset = "0x8")]
		private static Func<bool> _003C_003Ef__am_0024cache1;

		[Token(Token = "0x170009AF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004BF8")]
			[Address(RVA = "0x9CFDD0", Offset = "0x9CFDD0", VA = "0x9CFDD0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009B0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004BF9")]
			[Address(RVA = "0x9CFDD8", Offset = "0x9CFDD8", VA = "0x9CFDD8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004BF6")]
		[Address(RVA = "0x9CFA34", Offset = "0x9CFA34", VA = "0x9CFA34")]
		[DebuggerHidden]
		public _003CWaitForGameToBeReadyAndShowPopup_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004BF7")]
		[Address(RVA = "0x9CFA3C", Offset = "0x9CFA3C", VA = "0x9CFA3C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004BFA")]
		[Address(RVA = "0x9CFDE0", Offset = "0x9CFDE0", VA = "0x9CFDE0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004BFB")]
		[Address(RVA = "0x9CFDF4", Offset = "0x9CFDF4", VA = "0x9CFDF4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004BFC")]
		[Address(RVA = "0x9CFE58", Offset = "0x9CFE58", VA = "0x9CFE58")]
		private static bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x6004BFD")]
		[Address(RVA = "0x9CFED0", Offset = "0x9CFED0", VA = "0x9CFED0")]
		private static bool _003C_003Em__1()
		{
			return default;
		}
	}

	[Token(Token = "0x4000AFC")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825448", Offset = "0x825448")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825448", Offset = "0x825448")]
	private Action m_OnLoaded;

	[Token(Token = "0x4000AFD")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825484", Offset = "0x825484")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825484", Offset = "0x825484")]
	private Action<List<string>> m_OnSlotUnlocked;

	[Token(Token = "0x4000AFE")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8254C0", Offset = "0x8254C0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8254C0", Offset = "0x8254C0")]
	private Action<int> m_OnLevelUpdate;

	[Token(Token = "0x4000AFF")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8254FC", Offset = "0x8254FC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8254FC", Offset = "0x8254FC")]
	private Action<int> m_OnLevelVisualUpdate;

	[Token(Token = "0x4000B00")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825538", Offset = "0x825538")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825538", Offset = "0x825538")]
	private Action<long> m_OnXpUpdate;

	[Token(Token = "0x4000B01")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825574", Offset = "0x825574")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825574", Offset = "0x825574")]
	private Action<long> m_OnBalanceUpdate;

	[Token(Token = "0x4000B02")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8255B0", Offset = "0x8255B0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8255B0", Offset = "0x8255B0")]
	private Action<long> m_OnLoyaltyPointsUpdate;

	[Token(Token = "0x4000B03")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8255EC", Offset = "0x8255EC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8255EC", Offset = "0x8255EC")]
	private Action<int> m_OnLoyaltyLevelUpdate;

	[Token(Token = "0x4000B04")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825628", Offset = "0x825628")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825628", Offset = "0x825628")]
	private Action<long> m_OnEllenPointsUpdate;

	[Token(Token = "0x4000B05")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825664", Offset = "0x825664")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825664", Offset = "0x825664")]
	private Action<string> m_OnEllenPointsSlotUnlocked;

	[Token(Token = "0x4000B06")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8256A0", Offset = "0x8256A0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8256A0", Offset = "0x8256A0")]
	private Action<long> m_OnHighRollerUpdate;

	[Token(Token = "0x4000B07")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8256DC", Offset = "0x8256DC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8256DC", Offset = "0x8256DC")]
	private Action<long> m_OnCreditsWon;

	[Token(Token = "0x4000B08")]
	[FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825718", Offset = "0x825718")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825718", Offset = "0x825718")]
	private Action<long> m_OnCreditsSpent;

	[Token(Token = "0x4000B09")]
	[FieldOffset(Offset = "0x78")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825754", Offset = "0x825754")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825754", Offset = "0x825754")]
	private Action<int> m_OnReturnBonusStreakUpdate;

	[Token(Token = "0x4000B0A")]
	[FieldOffset(Offset = "0x80")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825790", Offset = "0x825790")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825790", Offset = "0x825790")]
	private Action<bool> m_OnMusicStatusUpdate;

	[Token(Token = "0x4000B0B")]
	[FieldOffset(Offset = "0x88")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8257CC", Offset = "0x8257CC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8257CC", Offset = "0x8257CC")]
	private Action<bool> m_OnSfxStatusUpdate;

	[Token(Token = "0x4000B0C")]
	[FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825808", Offset = "0x825808")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825808", Offset = "0x825808")]
	private Action<bool> m_OnNotifyMeStatusUpdate;

	[Token(Token = "0x4000B0D")]
	[FieldOffset(Offset = "0x98")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825844", Offset = "0x825844")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825844", Offset = "0x825844")]
	private Action<int> m_OnQualityLevelUpdate;

	[Token(Token = "0x4000B0E")]
	[FieldOffset(Offset = "0xA0")]
	public Action<bool> OnTutorialStatusUpdate;

	[Token(Token = "0x4000B0F")]
	[FieldOffset(Offset = "0xA8")]
	public Action<bool> OnFacebookConnectionStatusUpdate;

	[Token(Token = "0x4000B10")]
	[FieldOffset(Offset = "0xB0")]
	public List<string> UnlockedSlots;

	[Token(Token = "0x4000B11")]
	[FieldOffset(Offset = "0xB8")]
	public List<string> RecentlyUnlockedSlots;

	[Token(Token = "0x4000B12")]
	[FieldOffset(Offset = "0xC0")]
	public List<string> PermanentUnlockedSlots;

	[Token(Token = "0x4000B13")]
	[FieldOffset(Offset = "0xC8")]
	public List<string> UnavailableSlots;

	[Token(Token = "0x4000B14")]
	[FieldOffset(Offset = "0xD0")]
	private SlotDatabase _slotDatabase;

	[Token(Token = "0x4000B15")]
	[FieldOffset(Offset = "0xD8")]
	private List<string> _unlockNowPopupShownForSlots;

	[Token(Token = "0x4000B16")]
	[FieldOffset(Offset = "0xE0")]
	private bool _levelLoaded;

	[Token(Token = "0x4000B17")]
	[FieldOffset(Offset = "0xE1")]
	private bool _loyaltyLoaded;

	[Token(Token = "0x4000B18")]
	[FieldOffset(Offset = "0xE2")]
	private bool _applyingRewards;

	[Token(Token = "0x4000B19")]
	[FieldOffset(Offset = "0xE8")]
	private BaseRewardEvent _currentRewardEvent;

	[Token(Token = "0x4000B1A")]
	[FieldOffset(Offset = "0x0")]
	private static UserState _instance;

	[Token(Token = "0x4000B1B")]
	[FieldOffset(Offset = "0xF0")]
	private XPProgressionData _cachedProgressionDB;

	[Token(Token = "0x4000B1C")]
	[FieldOffset(Offset = "0xF8")]
	private LoyaltyData _cachedLoyaltyDB;

	[Token(Token = "0x4000B1D")]
	[FieldOffset(Offset = "0x100")]
	private long _maxXp;

	[Token(Token = "0x4000B1E")]
	[FieldOffset(Offset = "0x108")]
	private int _currentLoyaltyLevel;

	[Token(Token = "0x4000B1F")]
	private const int _kUnreachableLevel = -1;

	[Token(Token = "0x4000B20")]
	private const string _kCollectionAnalyticsSuffix = "_Collection";

	[Token(Token = "0x4000B21")]
	private const string _kEllenTubeWorldName = "EllenTubeWorld";

	[Token(Token = "0x4000B22")]
	private const string _kEllenPointsFirstSlotId = "Slot_PW1_S1";

	[Token(Token = "0x4000B23")]
	private const string _kEllenPointsWorldUnlockPopupName = "Popup_Tutorial_EllenPoints_Welcome_2";

	[Token(Token = "0x4000B24")]
	private const string _kEllenPointsSlotUnlockPopupName = "Popup_Tutorial_EllenPoints_ReadyUnlock";

	[Token(Token = "0x4000B25")]
	private const string _kEllenPointsMaxPopupName = "Popup_Tutorial_EllenPoints_Max";

	[Token(Token = "0x4000B26")]
	[FieldOffset(Offset = "0x10C")]
	private bool _hasShownMaxReachedPopup;

	[Token(Token = "0x4000B27")]
	[FieldOffset(Offset = "0x10D")]
	private bool _hasStartedGameWithEnoughPoints;

	[Token(Token = "0x4000B28")]
	[FieldOffset(Offset = "0x110")]
	private Dictionary<string, Tuple<bool, SerializedParent>> _loadedSlotSaveDataObjects;

	[Token(Token = "0x4000B29")]
	[FieldOffset(Offset = "0x118")]
	private SimpleRoutine _showPopupCoroutine;

	[Token(Token = "0x4000B2A")]
	[FieldOffset(Offset = "0x120")]
	public Action<int> OnUserTournamentRankChanged;

	[Token(Token = "0x4000B2D")]
	[FieldOffset(Offset = "0x130")]
	private DateTime _currentLocalTime;

	[Token(Token = "0x4000B2E")]
	[FieldOffset(Offset = "0x140")]
	private Modifiers _modifiers;

	[Token(Token = "0x4000B2F")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8258F8", Offset = "0x8258F8")]
	private static Func<KeyValuePair<string, SlotDatabase.SlotData>, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4000B30")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825908", Offset = "0x825908")]
	private static Predicate<LoyaltyData.LoyaltyInfo> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x4000B31")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825918", Offset = "0x825918")]
	private static Predicate<LoyaltyData.LoyaltyInfo> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x4000B32")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825928", Offset = "0x825928")]
	private static Func<KeyValuePair<string, SlotDatabase.SlotData>, bool> _003C_003Ef__am_0024cache3;

	[Token(Token = "0x17000170")]
	private SlotDatabase SlotDatabase
	{
		[Token(Token = "0x6000C7B")]
		[Address(RVA = "0x8EF13C", Offset = "0x8EF13C", VA = "0x8EF13C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000171")]
	public BaseRewardEvent RewardEventAnalytics
	{
		[Token(Token = "0x6000C7C")]
		[Address(RVA = "0x8EF23C", Offset = "0x8EF23C", VA = "0x8EF23C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000C7D")]
		[Address(RVA = "0x8EF244", Offset = "0x8EF244", VA = "0x8EF244")]
		set
		{
		}
	}

	[Token(Token = "0x17000172")]
	public static UserState Instance
	{
		[Token(Token = "0x6000C7E")]
		[Address(RVA = "0x8CE2BC", Offset = "0x8CE2BC", VA = "0x8CE2BC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000173")]
	public static bool Exists
	{
		[Token(Token = "0x6000C7F")]
		[Address(RVA = "0x8CE588", Offset = "0x8CE588", VA = "0x8CE588")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000174")]
	public static bool IsUserLoaded
	{
		[Token(Token = "0x6000C80")]
		[Address(RVA = "0x8EF24C", Offset = "0x8EF24C", VA = "0x8EF24C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000175")]
	public bool MusicStatus
	{
		[Token(Token = "0x6000C81")]
		[Address(RVA = "0x8EF3F4", Offset = "0x8EF3F4", VA = "0x8EF3F4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C82")]
		[Address(RVA = "0x8EF458", Offset = "0x8EF458", VA = "0x8EF458")]
		set
		{
		}
	}

	[Token(Token = "0x17000176")]
	public bool SfxStatus
	{
		[Token(Token = "0x6000C83")]
		[Address(RVA = "0x8EF544", Offset = "0x8EF544", VA = "0x8EF544")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C84")]
		[Address(RVA = "0x8EF5A8", Offset = "0x8EF5A8", VA = "0x8EF5A8")]
		set
		{
		}
	}

	[Token(Token = "0x17000177")]
	public bool NotificationsEnabled
	{
		[Token(Token = "0x6000C85")]
		[Address(RVA = "0x8EF694", Offset = "0x8EF694", VA = "0x8EF694")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C86")]
		[Address(RVA = "0x8EF6F8", Offset = "0x8EF6F8", VA = "0x8EF6F8")]
		set
		{
		}
	}

	[Token(Token = "0x17000178")]
	public int QualityLevel
	{
		[Token(Token = "0x6000C87")]
		[Address(RVA = "0x8EF7DC", Offset = "0x8EF7DC", VA = "0x8EF7DC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C88")]
		[Address(RVA = "0x8EF840", Offset = "0x8EF840", VA = "0x8EF840")]
		set
		{
		}
	}

	[Token(Token = "0x17000179")]
	public bool HasSeenTutorialVideo
	{
		[Token(Token = "0x6000C89")]
		[Address(RVA = "0x8EF92C", Offset = "0x8EF92C", VA = "0x8EF92C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C8A")]
		[Address(RVA = "0x8EF9B0", Offset = "0x8EF9B0", VA = "0x8EF9B0")]
		set
		{
		}
	}

	[Token(Token = "0x1700017A")]
	public bool IsFTUEIntroSequenceCompleted
	{
		[Token(Token = "0x6000C8B")]
		[Address(RVA = "0x8D76A0", Offset = "0x8D76A0", VA = "0x8D76A0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C8C")]
		[Address(RVA = "0x8EFA94", Offset = "0x8EFA94", VA = "0x8EFA94")]
		set
		{
		}
	}

	[Token(Token = "0x1700017B")]
	public string KeyFTUESceneSelection
	{
		[Token(Token = "0x6000C8D")]
		[Address(RVA = "0x8EFB00", Offset = "0x8EFB00", VA = "0x8EFB00")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000C8E")]
		[Address(RVA = "0x8EFB64", Offset = "0x8EFB64", VA = "0x8EFB64")]
		set
		{
		}
	}

	[Token(Token = "0x1700017C")]
	[field: Token(Token = "0x4000B2B")]
	[field: FieldOffset(Offset = "0x128")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825880", Offset = "0x825880")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825880", Offset = "0x825880")]
	public bool TutorialCompleted
	{
		[Token(Token = "0x6000C8F")]
		[Address(RVA = "0x8D6FA4", Offset = "0x8D6FA4", VA = "0x8D6FA4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825938", Offset = "0x825938")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C90")]
		[Address(RVA = "0x8EFBD0", Offset = "0x8EFBD0", VA = "0x8EFBD0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825948", Offset = "0x825948")]
		set
		{
		}
	}

	[Token(Token = "0x1700017D")]
	public bool CanRateApp
	{
		[Token(Token = "0x6000C91")]
		[Address(RVA = "0x8EFBDC", Offset = "0x8EFBDC", VA = "0x8EFBDC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700017E")]
	public bool CanLikeApp
	{
		[Token(Token = "0x6000C92")]
		[Address(RVA = "0x8EFCC0", Offset = "0x8EFCC0", VA = "0x8EFCC0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700017F")]
	[field: Token(Token = "0x4000B2C")]
	[field: FieldOffset(Offset = "0x129")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8258BC", Offset = "0x8258BC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8258BC", Offset = "0x8258BC")]
	public bool FirstTimeLaunch
	{
		[Token(Token = "0x6000C93")]
		[Address(RVA = "0x8EFCB8", Offset = "0x8EFCB8", VA = "0x8EFCB8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825958", Offset = "0x825958")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C94")]
		[Address(RVA = "0x8EFCC8", Offset = "0x8EFCC8", VA = "0x8EFCC8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825968", Offset = "0x825968")]
		set
		{
		}
	}

	[Token(Token = "0x17000180")]
	public bool HasPlayedPooperPicker
	{
		[Token(Token = "0x6000C95")]
		[Address(RVA = "0x8EFCD4", Offset = "0x8EFCD4", VA = "0x8EFCD4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C96")]
		[Address(RVA = "0x8EFD38", Offset = "0x8EFD38", VA = "0x8EFD38")]
		set
		{
		}
	}

	[Token(Token = "0x17000181")]
	public bool FacebookConnected
	{
		[Token(Token = "0x6000C97")]
		[Address(RVA = "0x8EFDA4", Offset = "0x8EFDA4", VA = "0x8EFDA4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C98")]
		[Address(RVA = "0x8EFE08", Offset = "0x8EFE08", VA = "0x8EFE08")]
		set
		{
		}
	}

	[Token(Token = "0x17000182")]
	public long Balance
	{
		[Token(Token = "0x6000C99")]
		[Address(RVA = "0x8D8A60", Offset = "0x8D8A60", VA = "0x8D8A60")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000183")]
	public long EllenPoints
	{
		[Token(Token = "0x6000C9A")]
		[Address(RVA = "0x8DA970", Offset = "0x8DA970", VA = "0x8DA970")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C9B")]
		[Address(RVA = "0x8EFF38", Offset = "0x8EFF38", VA = "0x8EFF38")]
		set
		{
		}
	}

	[Token(Token = "0x17000184")]
	public int Level
	{
		[Token(Token = "0x6000C9C")]
		[Address(RVA = "0x8DB37C", Offset = "0x8DB37C", VA = "0x8DB37C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000185")]
	public long Xp
	{
		[Token(Token = "0x6000C9D")]
		[Address(RVA = "0x8E7384", Offset = "0x8E7384", VA = "0x8E7384")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000186")]
	public int LoyaltyLevel
	{
		[Token(Token = "0x6000C9E")]
		[Address(RVA = "0x8DBC9C", Offset = "0x8DBC9C", VA = "0x8DBC9C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000187")]
	public long LoyaltyPoints
	{
		[Token(Token = "0x6000C9F")]
		[Address(RVA = "0x8F0424", Offset = "0x8F0424", VA = "0x8F0424")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000188")]
	public int TournamentsRank
	{
		[Token(Token = "0x6000CA0")]
		[Address(RVA = "0x8F0488", Offset = "0x8F0488", VA = "0x8F0488")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000CA1")]
		[Address(RVA = "0x8F04EC", Offset = "0x8F04EC", VA = "0x8F04EC")]
		set
		{
		}
	}

	[Token(Token = "0x17000189")]
	public long LoyaltyReturnBonusPoints
	{
		[Token(Token = "0x6000CA2")]
		[Address(RVA = "0x8F05B8", Offset = "0x8F05B8", VA = "0x8F05B8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700018A")]
	public long LastActivityTimestamp
	{
		[Token(Token = "0x6000CA3")]
		[Address(RVA = "0x8F06C0", Offset = "0x8F06C0", VA = "0x8F06C0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000CA4")]
		[Address(RVA = "0x8F0724", Offset = "0x8F0724", VA = "0x8F0724")]
		set
		{
		}
	}

	[Token(Token = "0x1700018B")]
	public int ReturnBonusStreak
	{
		[Token(Token = "0x6000CA5")]
		[Address(RVA = "0x8F0790", Offset = "0x8F0790", VA = "0x8F0790")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000CA6")]
		[Address(RVA = "0x8F07F4", Offset = "0x8F07F4", VA = "0x8F07F4")]
		set
		{
		}
	}

	[Token(Token = "0x1700018C")]
	public Modifiers Modifier
	{
		[Token(Token = "0x6000CAA")]
		[Address(RVA = "0x8F0C84", Offset = "0x8F0C84", VA = "0x8F0C84")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000CAB")]
		[Address(RVA = "0x8F0C8C", Offset = "0x8F0C8C", VA = "0x8F0C8C")]
		set
		{
		}
	}

	[Token(Token = "0x14000067")]
	public event Action OnLoaded
	{
		[Token(Token = "0x6000C57")]
		[Address(RVA = "0x8CE338", Offset = "0x8CE338", VA = "0x8CE338")]
		add
		{
		}
		[Token(Token = "0x6000C58")]
		[Address(RVA = "0x8D70F0", Offset = "0x8D70F0", VA = "0x8D70F0")]
		remove
		{
		}
	}

	[Token(Token = "0x14000068")]
	public event Action<List<string>> OnSlotUnlocked
	{
		[Token(Token = "0x6000C59")]
		[Address(RVA = "0x8EDD4C", Offset = "0x8EDD4C", VA = "0x8EDD4C")]
		add
		{
		}
		[Token(Token = "0x6000C5A")]
		[Address(RVA = "0x8EDE34", Offset = "0x8EDE34", VA = "0x8EDE34")]
		remove
		{
		}
	}

	[Token(Token = "0x14000069")]
	public event Action<int> OnLevelUpdate
	{
		[Token(Token = "0x6000C5B")]
		[Address(RVA = "0x8E74D0", Offset = "0x8E74D0", VA = "0x8E74D0")]
		add
		{
		}
		[Token(Token = "0x6000C5C")]
		[Address(RVA = "0x8E7AD0", Offset = "0x8E7AD0", VA = "0x8E7AD0")]
		remove
		{
		}
	}

	[Token(Token = "0x1400006A")]
	public event Action<int> OnLevelVisualUpdate
	{
		[Token(Token = "0x6000C5D")]
		[Address(RVA = "0x8DB190", Offset = "0x8DB190", VA = "0x8DB190")]
		add
		{
		}
		[Token(Token = "0x6000C5E")]
		[Address(RVA = "0x8DB58C", Offset = "0x8DB58C", VA = "0x8DB58C")]
		remove
		{
		}
	}

	[Token(Token = "0x1400006B")]
	public event Action<long> OnXpUpdate
	{
		[Token(Token = "0x6000C5F")]
		[Address(RVA = "0x8E73E8", Offset = "0x8E73E8", VA = "0x8E73E8")]
		add
		{
		}
		[Token(Token = "0x6000C60")]
		[Address(RVA = "0x8E79E8", Offset = "0x8E79E8", VA = "0x8E79E8")]
		remove
		{
		}
	}

	[Token(Token = "0x1400006C")]
	public event Action<long> OnBalanceUpdate
	{
		[Token(Token = "0x6000C61")]
		[Address(RVA = "0x8DA194", Offset = "0x8DA194", VA = "0x8DA194")]
		add
		{
		}
		[Token(Token = "0x6000C62")]
		[Address(RVA = "0x8DA318", Offset = "0x8DA318", VA = "0x8DA318")]
		remove
		{
		}
	}

	[Token(Token = "0x1400006D")]
	public event Action<long> OnLoyaltyPointsUpdate
	{
		[Token(Token = "0x6000C63")]
		[Address(RVA = "0x8EDF1C", Offset = "0x8EDF1C", VA = "0x8EDF1C")]
		add
		{
		}
		[Token(Token = "0x6000C64")]
		[Address(RVA = "0x8EE004", Offset = "0x8EE004", VA = "0x8EE004")]
		remove
		{
		}
	}

	[Token(Token = "0x1400006E")]
	public event Action<int> OnLoyaltyLevelUpdate
	{
		[Token(Token = "0x6000C65")]
		[Address(RVA = "0x8DBA18", Offset = "0x8DBA18", VA = "0x8DBA18")]
		add
		{
		}
		[Token(Token = "0x6000C66")]
		[Address(RVA = "0x8DBBB4", Offset = "0x8DBBB4", VA = "0x8DBBB4")]
		remove
		{
		}
	}

	[Token(Token = "0x1400006F")]
	public event Action<long> OnEllenPointsUpdate
	{
		[Token(Token = "0x6000C67")]
		[Address(RVA = "0x8DABF0", Offset = "0x8DABF0", VA = "0x8DABF0")]
		add
		{
		}
		[Token(Token = "0x6000C68")]
		[Address(RVA = "0x8DADC4", Offset = "0x8DADC4", VA = "0x8DADC4")]
		remove
		{
		}
	}

	[Token(Token = "0x14000070")]
	public event Action<string> OnEllenPointsSlotUnlocked
	{
		[Token(Token = "0x6000C69")]
		[Address(RVA = "0x8EE0EC", Offset = "0x8EE0EC", VA = "0x8EE0EC")]
		add
		{
		}
		[Token(Token = "0x6000C6A")]
		[Address(RVA = "0x8EE1D4", Offset = "0x8EE1D4", VA = "0x8EE1D4")]
		remove
		{
		}
	}

	[Token(Token = "0x14000071")]
	public event Action<long> OnHighRollerUpdate
	{
		[Token(Token = "0x6000C6B")]
		[Address(RVA = "0x8EE2BC", Offset = "0x8EE2BC", VA = "0x8EE2BC")]
		add
		{
		}
		[Token(Token = "0x6000C6C")]
		[Address(RVA = "0x8EE3A4", Offset = "0x8EE3A4", VA = "0x8EE3A4")]
		remove
		{
		}
	}

	[Token(Token = "0x14000072")]
	public event Action<long> OnCreditsWon
	{
		[Token(Token = "0x6000C6D")]
		[Address(RVA = "0x8EE48C", Offset = "0x8EE48C", VA = "0x8EE48C")]
		add
		{
		}
		[Token(Token = "0x6000C6E")]
		[Address(RVA = "0x8EE574", Offset = "0x8EE574", VA = "0x8EE574")]
		remove
		{
		}
	}

	[Token(Token = "0x14000073")]
	public event Action<long> OnCreditsSpent
	{
		[Token(Token = "0x6000C6F")]
		[Address(RVA = "0x8EE65C", Offset = "0x8EE65C", VA = "0x8EE65C")]
		add
		{
		}
		[Token(Token = "0x6000C70")]
		[Address(RVA = "0x8EE744", Offset = "0x8EE744", VA = "0x8EE744")]
		remove
		{
		}
	}

	[Token(Token = "0x14000074")]
	public event Action<int> OnReturnBonusStreakUpdate
	{
		[Token(Token = "0x6000C71")]
		[Address(RVA = "0x8EE82C", Offset = "0x8EE82C", VA = "0x8EE82C")]
		add
		{
		}
		[Token(Token = "0x6000C72")]
		[Address(RVA = "0x8EE914", Offset = "0x8EE914", VA = "0x8EE914")]
		remove
		{
		}
	}

	[Token(Token = "0x14000075")]
	public event Action<bool> OnMusicStatusUpdate
	{
		[Token(Token = "0x6000C73")]
		[Address(RVA = "0x8EE9FC", Offset = "0x8EE9FC", VA = "0x8EE9FC")]
		add
		{
		}
		[Token(Token = "0x6000C74")]
		[Address(RVA = "0x8EEAE4", Offset = "0x8EEAE4", VA = "0x8EEAE4")]
		remove
		{
		}
	}

	[Token(Token = "0x14000076")]
	public event Action<bool> OnSfxStatusUpdate
	{
		[Token(Token = "0x6000C75")]
		[Address(RVA = "0x8EEBCC", Offset = "0x8EEBCC", VA = "0x8EEBCC")]
		add
		{
		}
		[Token(Token = "0x6000C76")]
		[Address(RVA = "0x8EECB4", Offset = "0x8EECB4", VA = "0x8EECB4")]
		remove
		{
		}
	}

	[Token(Token = "0x14000077")]
	public event Action<bool> OnNotifyMeStatusUpdate
	{
		[Token(Token = "0x6000C77")]
		[Address(RVA = "0x8EED9C", Offset = "0x8EED9C", VA = "0x8EED9C")]
		add
		{
		}
		[Token(Token = "0x6000C78")]
		[Address(RVA = "0x8EEE84", Offset = "0x8EEE84", VA = "0x8EEE84")]
		remove
		{
		}
	}

	[Token(Token = "0x14000078")]
	public event Action<int> OnQualityLevelUpdate
	{
		[Token(Token = "0x6000C79")]
		[Address(RVA = "0x8EEF6C", Offset = "0x8EEF6C", VA = "0x8EEF6C")]
		add
		{
		}
		[Token(Token = "0x6000C7A")]
		[Address(RVA = "0x8EF054", Offset = "0x8EF054", VA = "0x8EF054")]
		remove
		{
		}
	}

	[Token(Token = "0x6000C56")]
	[Address(RVA = "0x8EDC20", Offset = "0x8EDC20", VA = "0x8EDC20")]
	private UserState()
	{
	}

	[Token(Token = "0x6000CA7")]
	[Address(RVA = "0x8F08AC", Offset = "0x8F08AC", VA = "0x8F08AC")]
	public DateTime GetNextCollectTimeStamp()
	{
		return default;
	}

	[Token(Token = "0x6000CA8")]
	[Address(RVA = "0x8F0A04", Offset = "0x8F0A04", VA = "0x8F0A04")]
	public void SetNextCollectTimeStamp()
	{
	}

	[Token(Token = "0x6000CA9")]
	[Address(RVA = "0x8F0BA8", Offset = "0x8F0BA8", VA = "0x8F0BA8")]
	public bool CanCollectReturnBonus()
	{
		return default;
	}

	[Token(Token = "0x6000CAC")]
	[Address(RVA = "0x8F01C8", Offset = "0x8F01C8", VA = "0x8F01C8")]
	private void CheckForUnlockNowSlotsWithEllenPoints()
	{
	}

	[Token(Token = "0x6000CAD")]
	[Address(RVA = "0x8E8084", Offset = "0x8E8084", VA = "0x8E8084")]
	public long GetXpToLevel(int level)
	{
		return default;
	}

	[Token(Token = "0x6000CAE")]
	[Address(RVA = "0x8F0D38", Offset = "0x8F0D38", VA = "0x8F0D38")]
	private void ComputeLevelFromXp()
	{
	}

	[Token(Token = "0x6000CAF")]
	[Address(RVA = "0x8F1504", Offset = "0x8F1504", VA = "0x8F1504")]
	private void CheckForUnlockedSlots(bool skipSlotUnlockPopup = false)
	{
	}

	[Token(Token = "0x6000CB0")]
	[Address(RVA = "0x8F1A40", Offset = "0x8F1A40", VA = "0x8F1A40")]
	private void CheckForUnlockedWorlds(bool skipUnlockPopup = false)
	{
	}

	[Token(Token = "0x6000CB1")]
	[Address(RVA = "0x8EA8EC", Offset = "0x8EA8EC", VA = "0x8EA8EC")]
	public void UnlockSlotWithEllenPoints(long ellenPointsRequired, LobbySlotButton buttonToUnlock, string slotId)
	{
	}

	[Token(Token = "0x6000CB2")]
	[Address(RVA = "0x8F1C50", Offset = "0x8F1C50", VA = "0x8F1C50")]
	public bool IsSlotUnavailable(string slotId)
	{
		return default;
	}

	[Token(Token = "0x6000CB3")]
	[Address(RVA = "0x8F1CBC", Offset = "0x8F1CBC", VA = "0x8F1CBC")]
	private void ComputeLoyaltyLevel()
	{
	}

	[Token(Token = "0x6000CB4")]
	[Address(RVA = "0x8F216C", Offset = "0x8F216C", VA = "0x8F216C")]
	public void Load()
	{
	}

	[Token(Token = "0x6000CB5")]
	[Address(RVA = "0x8F29F0", Offset = "0x8F29F0", VA = "0x8F29F0")]
	public void SpendCredits(long amountSpent)
	{
	}

	[Token(Token = "0x6000CB6")]
	[Address(RVA = "0x8F2BBC", Offset = "0x8F2BBC", VA = "0x8F2BBC")]
	private void GainXP(long creditsAmountSpent)
	{
	}

	[Token(Token = "0x6000CB7")]
	[Address(RVA = "0x8F2F90", Offset = "0x8F2F90", VA = "0x8F2F90")]
	public void AddCredits(long amountWon)
	{
	}

	[Token(Token = "0x6000CB8")]
	[Address(RVA = "0x8F30B0", Offset = "0x8F30B0", VA = "0x8F30B0")]
	public void WinCredits(long amountWon)
	{
	}

	[Token(Token = "0x6000CB9")]
	[Address(RVA = "0x8F2F94", Offset = "0x8F2F94", VA = "0x8F2F94")]
	private void IncrementCredits(long amountToIncrement)
	{
	}

	[Token(Token = "0x6000CBA")]
	[Address(RVA = "0x8F3138", Offset = "0x8F3138", VA = "0x8F3138")]
	public void BuyCredits(long creditsBought)
	{
	}

	[Token(Token = "0x6000CBB")]
	[Address(RVA = "0x8F2E24", Offset = "0x8F2E24", VA = "0x8F2E24")]
	private void UpdateHighestBalance()
	{
	}

	[Token(Token = "0x6000CBC")]
	[Address(RVA = "0x8F1B64", Offset = "0x8F1B64", VA = "0x8F1B64")]
	public void SpendEllenPoints(long ellenPointsToSpend)
	{
	}

	[Token(Token = "0x6000CBD")]
	[Address(RVA = "0x8F33CC", Offset = "0x8F33CC", VA = "0x8F33CC")]
	public void AddLoyaltyPoints(long amountGained)
	{
	}

	[Token(Token = "0x6000CBE")]
	[Address(RVA = "0x8F24A8", Offset = "0x8F24A8", VA = "0x8F24A8")]
	private void PopulateUnlockedSlots()
	{
	}

	[Token(Token = "0x6000CBF")]
	[Address(RVA = "0x8F0C94", Offset = "0x8F0C94", VA = "0x8F0C94")]
	private void ShowPopup(string popupId)
	{
	}

	[Token(Token = "0x6000CC0")]
	[Address(RVA = "0x8F34E8", Offset = "0x8F34E8", VA = "0x8F34E8")]
	[DebuggerHidden]
	private IEnumerator WaitForGameToBeReadyAndShowPopup(string popupId)
	{
		return null;
	}

	[Token(Token = "0x6000CC1")]
	[Address(RVA = "0x8F0164", Offset = "0x8F0164", VA = "0x8F0164")]
	public void ShowEllenPointsMaxReachedPopup()
	{
	}

	[Token(Token = "0x6000CC2")]
	[Address(RVA = "0x8F1394", Offset = "0x8F1394", VA = "0x8F1394")]
	public RewardsData.RewardDefinition GetRewardDefinition(string rewardID)
	{
		return null;
	}

	[Token(Token = "0x6000CC3")]
	[Address(RVA = "0x8F134C", Offset = "0x8F134C", VA = "0x8F134C")]
	public string GetLevelRewardID(int level)
	{
		return null;
	}

	[Token(Token = "0x6000CC4")]
	[Address(RVA = "0x8F2124", Offset = "0x8F2124", VA = "0x8F2124")]
	public string GetLoyaltyRewardID(int tier)
	{
		return null;
	}

	[Token(Token = "0x6000CC5")]
	[Address(RVA = "0x8F3554", Offset = "0x8F3554", VA = "0x8F3554")]
	public string GetDailyLoyaltyRewardID()
	{
		return null;
	}

	[Token(Token = "0x6000CC6")]
	[Address(RVA = "0x8F359C", Offset = "0x8F359C", VA = "0x8F359C")]
	public RewardsData.RewardDefinition GetFriendGiftReward(string GiftContentID)
	{
		return null;
	}

	[Token(Token = "0x6000CC7")]
	[Address(RVA = "0x8F14C4", Offset = "0x8F14C4", VA = "0x8F14C4")]
	public void GrantReward(string rewardID, bool applyReward = true)
	{
	}

	[Token(Token = "0x6000CC8")]
	[Address(RVA = "0x8F36DC", Offset = "0x8F36DC", VA = "0x8F36DC")]
	public void GrantReward(string rewardID, RewardsData.RewardDefinition rewardDefinition, bool applyReward = true)
	{
	}

	[Token(Token = "0x6000CC9")]
	[Address(RVA = "0x8F3B18", Offset = "0x8F3B18", VA = "0x8F3B18")]
	public void ApplyGrantedReward(string rewardID)
	{
	}

	[Token(Token = "0x6000CCA")]
	[Address(RVA = "0x8D0D54", Offset = "0x8D0D54", VA = "0x8D0D54")]
	public bool ApplyGrantedReward(RewardsData.RewardDefinition rewardDefinition)
	{
		return default;
	}

	[Token(Token = "0x6000CCB")]
	[Address(RVA = "0x8F3B40", Offset = "0x8F3B40", VA = "0x8F3B40")]
	public void ApplyAllGrantedRewards()
	{
	}

	[Token(Token = "0x6000CCC")]
	[Address(RVA = "0x8F3848", Offset = "0x8F3848", VA = "0x8F3848")]
	private void ApplyReward(RewardsData.RewardDefinition rewardDefinition)
	{
	}

	[Token(Token = "0x6000CCD")]
	[Address(RVA = "0x8F3E78", Offset = "0x8F3E78", VA = "0x8F3E78")]
	public XPProgressionData.LevelingDefinition GetLevelDefinition(int level = 0)
	{
		return default;
	}

	[Token(Token = "0x6000CCE")]
	[Address(RVA = "0x8F3ED4", Offset = "0x8F3ED4", VA = "0x8F3ED4")]
	public bool UseSpinFromFreebieTicket(string freebieTicketId, long amountSpent, bool applyGains = true)
	{
		return default;
	}

	[Token(Token = "0x6000CCF")]
	[Address(RVA = "0x8F4080", Offset = "0x8F4080", VA = "0x8F4080")]
	public bool CanUserUseAFreebieSpinTicket()
	{
		return default;
	}

	[Token(Token = "0x6000CD0")]
	[Address(RVA = "0x8F4220", Offset = "0x8F4220", VA = "0x8F4220")]
	public void PopulateSlotData()
	{
	}

	[Token(Token = "0x6000CD1")]
	private SerializedParent PopulateLocalSaveDataObject<T>(string objectId, bool synched) where T : SerializedParent, new()
	{
		return null;
	}

	[Token(Token = "0x6000CD2")]
	public SerializedParent GetSlotSaveObject<T>(string objectId, bool synched = false) where T : SerializedParent, new()
	{
		return null;
	}

	[Token(Token = "0x6000CD3")]
	[Address(RVA = "0x8F4310", Offset = "0x8F4310", VA = "0x8F4310")]
	public bool DisposeSlotSaveObject(string objectId)
	{
		return default;
	}

	[Token(Token = "0x6000CD4")]
	[Address(RVA = "0x8F4628", Offset = "0x8F4628", VA = "0x8F4628")]
	public void SaveAllSlotSaveData(bool synched)
	{
	}

	[Token(Token = "0x6000CD5")]
	[Address(RVA = "0x8F493C", Offset = "0x8F493C", VA = "0x8F493C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825988", Offset = "0x825988")]
	private static bool _003CCheckForUnlockNowSlotsWithEllenPoints_003Em__0(KeyValuePair<string, SlotDatabase.SlotData> slot)
	{
		return default;
	}

	[Token(Token = "0x6000CD6")]
	[Address(RVA = "0x8F49DC", Offset = "0x8F49DC", VA = "0x8F49DC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825998", Offset = "0x825998")]
	private bool _003CComputeLevelFromXp_003Em__1(XPProgressionData.LevelingDefinition x)
	{
		return default;
	}

	[Token(Token = "0x6000CD7")]
	[Address(RVA = "0x8F4A04", Offset = "0x8F4A04", VA = "0x8F4A04")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8259A8", Offset = "0x8259A8")]
	private static bool _003CComputeLoyaltyLevel_003Em__2(LoyaltyData.LoyaltyInfo x)
	{
		return default;
	}

	[Token(Token = "0x6000CD8")]
	[Address(RVA = "0x8F4A7C", Offset = "0x8F4A7C", VA = "0x8F4A7C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8259B8", Offset = "0x8259B8")]
	private static bool _003CComputeLoyaltyLevel_003Em__3(LoyaltyData.LoyaltyInfo x)
	{
		return default;
	}

	[Token(Token = "0x6000CD9")]
	[Address(RVA = "0x8F4AF4", Offset = "0x8F4AF4", VA = "0x8F4AF4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8259C8", Offset = "0x8259C8")]
	private static bool _003CLoad_003Em__4(KeyValuePair<string, SlotDatabase.SlotData> slot)
	{
		return default;
	}
}
