using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20001FF")]
public class SerializedUserData : SerializedParent<SerializedUserData>
{
	[Token(Token = "0x4000AB9")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823EB4", Offset = "0x823EB4")]
	[SerializeField]
	private string _playerId;

	[Token(Token = "0x4000ABA")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823F00", Offset = "0x823F00")]
	[SerializeField]
	private string _kochavaDeviceId;

	[Token(Token = "0x4000ABB")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823F4C", Offset = "0x823F4C")]
	[SerializeField]
	private bool _hasSeenEmailMarketingConsent;

	[Token(Token = "0x4000ABC")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823F98", Offset = "0x823F98")]
	[SerializeField]
	private List<GDPR.Consent> _gdprConsents;

	[Token(Token = "0x4000ABD")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823FE4", Offset = "0x823FE4")]
	[SerializeField]
	private bool _transferToVolatile;

	[Token(Token = "0x4000ABE")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824030", Offset = "0x824030")]
	[SerializeField]
	private long _normalCredits;

	[Token(Token = "0x4000ABF")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x82407C", Offset = "0x82407C")]
	[SerializeField]
	private long _premiumCredits;

	[Token(Token = "0x4000AC0")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8240C8", Offset = "0x8240C8")]
	[SerializeField]
	private long _experience;

	[Token(Token = "0x4000AC1")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824114", Offset = "0x824114")]
	[SerializeField]
	private long _lastActivityTimestamp;

	[Token(Token = "0x4000AC2")]
	[FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824160", Offset = "0x824160")]
	[SerializeField]
	private long _piggyBankSavings;

	[Token(Token = "0x4000AC3")]
	[FieldOffset(Offset = "0x78")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8241AC", Offset = "0x8241AC")]
	[SerializeField]
	private Dictionary<string, long> _slotCollections;

	[Token(Token = "0x4000AC4")]
	[FieldOffset(Offset = "0x80")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8241F8", Offset = "0x8241F8")]
	[SerializeField]
	private Dictionary<string, DateTime> _friendsGiftTimeStamp;

	[Token(Token = "0x4000AC5")]
	[FieldOffset(Offset = "0x88")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824244", Offset = "0x824244")]
	[SerializeField]
	private long _ellenPoints;

	[Token(Token = "0x4000AC6")]
	[FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824290", Offset = "0x824290")]
	[SerializeField]
	private string _expiredPlayerId;

	[Token(Token = "0x4000AC7")]
	[FieldOffset(Offset = "0x98")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8242DC", Offset = "0x8242DC")]
	[SerializeField]
	private List<string> _previousUnlockedSlots;

	[Token(Token = "0x4000AC8")]
	[FieldOffset(Offset = "0xA0")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824328", Offset = "0x824328")]
	[SerializeField]
	private List<string> _previouslyUnlockedWorlds;

	[Token(Token = "0x4000AC9")]
	[FieldOffset(Offset = "0xA8")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824374", Offset = "0x824374")]
	[SerializeField]
	private long _slotSessionIndex;

	[Token(Token = "0x4000ACA")]
	[FieldOffset(Offset = "0xB0")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8243C0", Offset = "0x8243C0")]
	[SerializeField]
	private long _betSessionIndex;

	[Token(Token = "0x4000ACB")]
	[FieldOffset(Offset = "0xB8")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x82440C", Offset = "0x82440C")]
	[SerializeField]
	private long _loyaltyPoints;

	[Token(Token = "0x4000ACC")]
	[FieldOffset(Offset = "0xC0")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824458", Offset = "0x824458")]
	[SerializeField]
	private long _highestBalance;

	[Token(Token = "0x4000ACD")]
	[FieldOffset(Offset = "0xC8")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8244A4", Offset = "0x8244A4")]
	[SerializeField]
	private int _returnBonusStreak;

	[Token(Token = "0x4000ACE")]
	[FieldOffset(Offset = "0xD0")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x8244F0", Offset = "0x8244F0")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8244F0", Offset = "0x8244F0")]
	[SerializeField]
	private long _fanBonus;

	[Token(Token = "0x4000ACF")]
	[FieldOffset(Offset = "0xD8")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824560", Offset = "0x824560")]
	[SerializeField]
	private long _returnBonusTimestamp;

	[Token(Token = "0x4000AD0")]
	[FieldOffset(Offset = "0xE0")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8245AC", Offset = "0x8245AC")]
	[SerializeField]
	private long _lastDailyLoginTimestamp;

	[Token(Token = "0x4000AD1")]
	[FieldOffset(Offset = "0xE8")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8245F8", Offset = "0x8245F8")]
	[SerializeField]
	private int _dailyLoginStreak;

	[Token(Token = "0x4000AD2")]
	[FieldOffset(Offset = "0xF0")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824644", Offset = "0x824644")]
	[SerializeField]
	private long _piggyBankBreakTimeStamp;

	[Token(Token = "0x4000AD3")]
	[FieldOffset(Offset = "0xF8")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824690", Offset = "0x824690")]
	[SerializeField]
	private int _piggyBankEnterTimes;

	[Token(Token = "0x4000AD4")]
	[FieldOffset(Offset = "0xFC")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8246DC", Offset = "0x8246DC")]
	[SerializeField]
	private int _nbPiggyBankActivations;

	[Token(Token = "0x4000AD5")]
	[FieldOffset(Offset = "0x100")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824728", Offset = "0x824728")]
	[SerializeField]
	private long _trialSubscriptionEndTimeStamp;

	[Token(Token = "0x4000AD6")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824774", Offset = "0x824774")]
	private float _loyaltyProgress;

	[Token(Token = "0x4000AD7")]
	[FieldOffset(Offset = "0x10C")]
	[SerializeField]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8247C0", Offset = "0x8247C0")]
	private bool _loyaltyRebalanceNeeded;

	[Token(Token = "0x4000AD8")]
	[FieldOffset(Offset = "0x110")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x82480C", Offset = "0x82480C")]
	[SerializeField]
	private long _nextChallengeReset;

	[Token(Token = "0x4000AD9")]
	[FieldOffset(Offset = "0x118")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824858", Offset = "0x824858")]
	[SerializeField]
	private long _subscriptionEndTimeStamp;

	[Token(Token = "0x4000ADA")]
	[FieldOffset(Offset = "0x120")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8248A4", Offset = "0x8248A4")]
	[SerializeField]
	private string _subscriptionPlatform;

	[Token(Token = "0x4000ADB")]
	[FieldOffset(Offset = "0x128")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8248F0", Offset = "0x8248F0")]
	[SerializeField]
	private string _subscriptionReceipt;

	[Token(Token = "0x4000ADC")]
	[FieldOffset(Offset = "0x130")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x82493C", Offset = "0x82493C")]
	[SerializeField]
	private int _numberOfPurchases;

	[Token(Token = "0x4000ADD")]
	[FieldOffset(Offset = "0x138")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824988", Offset = "0x824988")]
	[SerializeField]
	private long _nextLoyaltyClaimTimestamp;

	[Token(Token = "0x4000ADE")]
	[FieldOffset(Offset = "0x140")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8249D4", Offset = "0x8249D4")]
	[SerializeField]
	private bool _hasSeenTutorialVideo;

	[Token(Token = "0x4000ADF")]
	[FieldOffset(Offset = "0x144")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824A20", Offset = "0x824A20")]
	[SerializeField]
	private int _adsWatched;

	[Token(Token = "0x4000AE0")]
	[FieldOffset(Offset = "0x148")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824A6C", Offset = "0x824A6C")]
	[SerializeField]
	private long _lastAdCooldownTimestamp;

	[Token(Token = "0x4000AE1")]
	[FieldOffset(Offset = "0x150")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824AB8", Offset = "0x824AB8")]
	[SerializeField]
	private bool _isFTUEIntroSequenceCompleted;

	[Token(Token = "0x4000AE2")]
	[FieldOffset(Offset = "0x158")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824B04", Offset = "0x824B04")]
	[SerializeField]
	private string _KeyFTUESceneSelection;

	[Token(Token = "0x4000AE3")]
	[FieldOffset(Offset = "0x160")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824B50", Offset = "0x824B50")]
	[SerializeField]
	private bool _hasPlayedPooperPicker;

	[Token(Token = "0x4000AE4")]
	[FieldOffset(Offset = "0x168")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824B9C", Offset = "0x824B9C")]
	[SerializeField]
	private Dictionary<FreebiePackData, int> _usersFreebiePacks;

	[Token(Token = "0x4000AE5")]
	[FieldOffset(Offset = "0x170")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x824BE8", Offset = "0x824BE8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x824BE8", Offset = "0x824BE8")]
	private Action m_OnLastFreebieSpinUsed;

	[Token(Token = "0x4000AE6")]
	[FieldOffset(Offset = "0x178")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824C24", Offset = "0x824C24")]
	[SerializeField]
	private Dictionary<string, string> _slotSaveData;

	[Token(Token = "0x4000AE7")]
	[FieldOffset(Offset = "0x180")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824C70", Offset = "0x824C70")]
	[SerializeField]
	private List<FriendGift> _giftMessages;

	[Token(Token = "0x4000AE8")]
	[FieldOffset(Offset = "0x188")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824CBC", Offset = "0x824CBC")]
	[SerializeField]
	private List<FriendGift> _usedMessages;

	[Token(Token = "0x4000AE9")]
	[FieldOffset(Offset = "0x190")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824D08", Offset = "0x824D08")]
	[SerializeField]
	private string _lastRatingVersion;

	[Token(Token = "0x4000AEA")]
	[FieldOffset(Offset = "0x198")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824D54", Offset = "0x824D54")]
	[SerializeField]
	private string _lastRatingRewardVersion;

	[Token(Token = "0x4000AEB")]
	[FieldOffset(Offset = "0x1A0")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824DA0", Offset = "0x824DA0")]
	[SerializeField]
	private bool _firstFacebookLogin;

	[Token(Token = "0x4000AEC")]
	[FieldOffset(Offset = "0x1A1")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824DEC", Offset = "0x824DEC")]
	[SerializeField]
	private bool _firstFacebookLikeOurPage;

	[Token(Token = "0x4000AED")]
	[FieldOffset(Offset = "0x1A8")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x824E38", Offset = "0x824E38")]
	[SerializeField]
	private DateTime _nextInterstitialAdReset;

	[Token(Token = "0x1700012E")]
	public string KochavaDeviceId
	{
		[Token(Token = "0x6000BAA")]
		[Address(RVA = "0x977AC4", Offset = "0x977AC4", VA = "0x977AC4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000BAB")]
		[Address(RVA = "0x977ACC", Offset = "0x977ACC", VA = "0x977ACC")]
		set
		{
		}
	}

	[Token(Token = "0x1700012F")]
	public bool HasSeenEmailMarketingConsent
	{
		[Token(Token = "0x6000BAC")]
		[Address(RVA = "0x977ADC", Offset = "0x977ADC", VA = "0x977ADC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BAD")]
		[Address(RVA = "0x977AE4", Offset = "0x977AE4", VA = "0x977AE4")]
		set
		{
		}
	}

	[Token(Token = "0x17000130")]
	public List<GDPR.Consent> GDPRConsents
	{
		[Token(Token = "0x6000BAE")]
		[Address(RVA = "0x977AF8", Offset = "0x977AF8", VA = "0x977AF8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000131")]
	public bool TransferToVolatile
	{
		[Token(Token = "0x6000BB1")]
		[Address(RVA = "0x977CAC", Offset = "0x977CAC", VA = "0x977CAC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BB2")]
		[Address(RVA = "0x977CB4", Offset = "0x977CB4", VA = "0x977CB4")]
		set
		{
		}
	}

	[Token(Token = "0x17000132")]
	public long NormalCredits
	{
		[Token(Token = "0x6000BB3")]
		[Address(RVA = "0x977CDC", Offset = "0x977CDC", VA = "0x977CDC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BB4")]
		[Address(RVA = "0x977D44", Offset = "0x977D44", VA = "0x977D44")]
		set
		{
		}
	}

	[Token(Token = "0x17000133")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x824EBC", Offset = "0x824EBC")]
	public long LegacyNormalCredits
	{
		[Token(Token = "0x6000BB5")]
		[Address(RVA = "0x977DD8", Offset = "0x977DD8", VA = "0x977DD8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BB6")]
		[Address(RVA = "0x977DE0", Offset = "0x977DE0", VA = "0x977DE0")]
		set
		{
		}
	}

	[Token(Token = "0x17000134")]
	public long PremiumCredits
	{
		[Token(Token = "0x6000BB7")]
		[Address(RVA = "0x977DF0", Offset = "0x977DF0", VA = "0x977DF0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BB8")]
		[Address(RVA = "0x977E58", Offset = "0x977E58", VA = "0x977E58")]
		set
		{
		}
	}

	[Token(Token = "0x17000135")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x824EF4", Offset = "0x824EF4")]
	public long LegacyPremiumCredits
	{
		[Token(Token = "0x6000BB9")]
		[Address(RVA = "0x977EEC", Offset = "0x977EEC", VA = "0x977EEC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BBA")]
		[Address(RVA = "0x977EF4", Offset = "0x977EF4", VA = "0x977EF4")]
		set
		{
		}
	}

	[Token(Token = "0x17000136")]
	public long Experience
	{
		[Token(Token = "0x6000BBB")]
		[Address(RVA = "0x977F04", Offset = "0x977F04", VA = "0x977F04")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BBC")]
		[Address(RVA = "0x977F6C", Offset = "0x977F6C", VA = "0x977F6C")]
		set
		{
		}
	}

	[Token(Token = "0x17000137")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x824F2C", Offset = "0x824F2C")]
	public long LegacyExperience
	{
		[Token(Token = "0x6000BBD")]
		[Address(RVA = "0x978000", Offset = "0x978000", VA = "0x978000")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BBE")]
		[Address(RVA = "0x978008", Offset = "0x978008", VA = "0x978008")]
		set
		{
		}
	}

	[Token(Token = "0x17000138")]
	public long LastActivityTimestamp
	{
		[Token(Token = "0x6000BBF")]
		[Address(RVA = "0x978018", Offset = "0x978018", VA = "0x978018")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BC0")]
		[Address(RVA = "0x978080", Offset = "0x978080", VA = "0x978080")]
		set
		{
		}
	}

	[Token(Token = "0x17000139")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x824F64", Offset = "0x824F64")]
	public long LegacyLastActivityTimestamp
	{
		[Token(Token = "0x6000BC1")]
		[Address(RVA = "0x978114", Offset = "0x978114", VA = "0x978114")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BC2")]
		[Address(RVA = "0x97811C", Offset = "0x97811C", VA = "0x97811C")]
		set
		{
		}
	}

	[Token(Token = "0x1700013A")]
	public long CurrentPiggyBankSavings
	{
		[Token(Token = "0x6000BC3")]
		[Address(RVA = "0x97812C", Offset = "0x97812C", VA = "0x97812C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BC4")]
		[Address(RVA = "0x978194", Offset = "0x978194", VA = "0x978194")]
		set
		{
		}
	}

	[Token(Token = "0x1700013B")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x824F9C", Offset = "0x824F9C")]
	public long LegacyCurrentPiggyBankSavings
	{
		[Token(Token = "0x6000BC5")]
		[Address(RVA = "0x978210", Offset = "0x978210", VA = "0x978210")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BC6")]
		[Address(RVA = "0x978218", Offset = "0x978218", VA = "0x978218")]
		set
		{
		}
	}

	[Token(Token = "0x1700013C")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x824FD4", Offset = "0x824FD4")]
	public IEnumerable<KeyValuePair<string, long>> LegacySlotCollections
	{
		[Token(Token = "0x6000BC7")]
		[Address(RVA = "0x978228", Offset = "0x978228", VA = "0x978228")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700013D")]
	public long CreditsBalance
	{
		[Token(Token = "0x6000BCD")]
		[Address(RVA = "0x978678", Offset = "0x978678", VA = "0x978678")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BCE")]
		[Address(RVA = "0x9787E4", Offset = "0x9787E4", VA = "0x9787E4")]
		set
		{
		}
	}

	[Token(Token = "0x1700013E")]
	public long EllenPoints
	{
		[Token(Token = "0x6000BCF")]
		[Address(RVA = "0x9789EC", Offset = "0x9789EC", VA = "0x9789EC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BD0")]
		[Address(RVA = "0x9789F4", Offset = "0x9789F4", VA = "0x9789F4")]
		set
		{
		}
	}

	[Token(Token = "0x1700013F")]
	public string ExpiredPlayerId
	{
		[Token(Token = "0x6000BD1")]
		[Address(RVA = "0x978A10", Offset = "0x978A10", VA = "0x978A10")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000BD2")]
		[Address(RVA = "0x978A18", Offset = "0x978A18", VA = "0x978A18")]
		set
		{
		}
	}

	[Token(Token = "0x17000140")]
	public IEnumerable<string> PreviousUnlockedSlots
	{
		[Token(Token = "0x6000BD3")]
		[Address(RVA = "0x978AB0", Offset = "0x978AB0", VA = "0x978AB0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000141")]
	public IEnumerable<string> PreviousUnlockedWorlds
	{
		[Token(Token = "0x6000BD6")]
		[Address(RVA = "0x978BEC", Offset = "0x978BEC", VA = "0x978BEC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000142")]
	public long SlotSessionIndex
	{
		[Token(Token = "0x6000BD8")]
		[Address(RVA = "0x978C98", Offset = "0x978C98", VA = "0x978C98")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BD9")]
		[Address(RVA = "0x978CA0", Offset = "0x978CA0", VA = "0x978CA0")]
		set
		{
		}
	}

	[Token(Token = "0x17000143")]
	public long BetSessionIndex
	{
		[Token(Token = "0x6000BDA")]
		[Address(RVA = "0x978CBC", Offset = "0x978CBC", VA = "0x978CBC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BDB")]
		[Address(RVA = "0x978CC4", Offset = "0x978CC4", VA = "0x978CC4")]
		set
		{
		}
	}

	[Token(Token = "0x17000144")]
	public long LoyaltyPoints
	{
		[Token(Token = "0x6000BDC")]
		[Address(RVA = "0x978CE0", Offset = "0x978CE0", VA = "0x978CE0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BDD")]
		[Address(RVA = "0x978CE8", Offset = "0x978CE8", VA = "0x978CE8")]
		set
		{
		}
	}

	[Token(Token = "0x17000145")]
	public long HighestBalance
	{
		[Token(Token = "0x6000BDE")]
		[Address(RVA = "0x978D04", Offset = "0x978D04", VA = "0x978D04")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BDF")]
		[Address(RVA = "0x978D0C", Offset = "0x978D0C", VA = "0x978D0C")]
		set
		{
		}
	}

	[Token(Token = "0x17000146")]
	public int ReturnBonusStreak
	{
		[Token(Token = "0x6000BE0")]
		[Address(RVA = "0x978D28", Offset = "0x978D28", VA = "0x978D28")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BE1")]
		[Address(RVA = "0x978D30", Offset = "0x978D30", VA = "0x978D30")]
		set
		{
		}
	}

	[Token(Token = "0x17000147")]
	public long ReturnBonusTimestamp
	{
		[Token(Token = "0x6000BE2")]
		[Address(RVA = "0x978D4C", Offset = "0x978D4C", VA = "0x978D4C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BE3")]
		[Address(RVA = "0x978D54", Offset = "0x978D54", VA = "0x978D54")]
		set
		{
		}
	}

	[Token(Token = "0x17000148")]
	public long LastDailyLoginTimestamp
	{
		[Token(Token = "0x6000BE4")]
		[Address(RVA = "0x978D70", Offset = "0x978D70", VA = "0x978D70")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BE5")]
		[Address(RVA = "0x978D78", Offset = "0x978D78", VA = "0x978D78")]
		set
		{
		}
	}

	[Token(Token = "0x17000149")]
	public int DailyLoginStreak
	{
		[Token(Token = "0x6000BE6")]
		[Address(RVA = "0x978D94", Offset = "0x978D94", VA = "0x978D94")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BE7")]
		[Address(RVA = "0x978D9C", Offset = "0x978D9C", VA = "0x978D9C")]
		set
		{
		}
	}

	[Token(Token = "0x1700014A")]
	public long PiggyBankBreakTimeStamp
	{
		[Token(Token = "0x6000BE8")]
		[Address(RVA = "0x978DB8", Offset = "0x978DB8", VA = "0x978DB8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BE9")]
		[Address(RVA = "0x978DC0", Offset = "0x978DC0", VA = "0x978DC0")]
		set
		{
		}
	}

	[Token(Token = "0x1700014B")]
	public int PiggyBankEnterTimes
	{
		[Token(Token = "0x6000BEA")]
		[Address(RVA = "0x978DDC", Offset = "0x978DDC", VA = "0x978DDC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BEB")]
		[Address(RVA = "0x978DE4", Offset = "0x978DE4", VA = "0x978DE4")]
		set
		{
		}
	}

	[Token(Token = "0x1700014C")]
	public int NbPiggyBankActivations
	{
		[Token(Token = "0x6000BEC")]
		[Address(RVA = "0x978E00", Offset = "0x978E00", VA = "0x978E00")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BED")]
		[Address(RVA = "0x978E08", Offset = "0x978E08", VA = "0x978E08")]
		set
		{
		}
	}

	[Token(Token = "0x1700014D")]
	public DateTime TrialSubscriptionEndTime
	{
		[Token(Token = "0x6000BEE")]
		[Address(RVA = "0x978E24", Offset = "0x978E24", VA = "0x978E24")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BEF")]
		[Address(RVA = "0x978E94", Offset = "0x978E94", VA = "0x978E94")]
		set
		{
		}
	}

	[Token(Token = "0x1700014E")]
	public bool IsTrialSubscriptionActivated
	{
		[Token(Token = "0x6000BF2")]
		[Address(RVA = "0x97906C", Offset = "0x97906C", VA = "0x97906C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700014F")]
	public long NextChallengeReset
	{
		[Token(Token = "0x6000BF3")]
		[Address(RVA = "0x9791AC", Offset = "0x9791AC", VA = "0x9791AC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BF4")]
		[Address(RVA = "0x9791B4", Offset = "0x9791B4", VA = "0x9791B4")]
		set
		{
		}
	}

	[Token(Token = "0x17000150")]
	public DateTime SubscriptionEndTime
	{
		[Token(Token = "0x6000BF5")]
		[Address(RVA = "0x9791D0", Offset = "0x9791D0", VA = "0x9791D0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BF6")]
		[Address(RVA = "0x979240", Offset = "0x979240", VA = "0x979240")]
		set
		{
		}
	}

	[Token(Token = "0x17000151")]
	public string SubscriptionPlatform
	{
		[Token(Token = "0x6000BF7")]
		[Address(RVA = "0x9792D0", Offset = "0x9792D0", VA = "0x9792D0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000BF8")]
		[Address(RVA = "0x9792D8", Offset = "0x9792D8", VA = "0x9792D8")]
		set
		{
		}
	}

	[Token(Token = "0x17000152")]
	public string SubscriptionReceipt
	{
		[Token(Token = "0x6000BF9")]
		[Address(RVA = "0x979370", Offset = "0x979370", VA = "0x979370")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000BFA")]
		[Address(RVA = "0x979378", Offset = "0x979378", VA = "0x979378")]
		set
		{
		}
	}

	[Token(Token = "0x17000153")]
	public int NumberOfPurchases
	{
		[Token(Token = "0x6000BFB")]
		[Address(RVA = "0x979410", Offset = "0x979410", VA = "0x979410")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000BFC")]
		[Address(RVA = "0x979418", Offset = "0x979418", VA = "0x979418")]
		set
		{
		}
	}

	[Token(Token = "0x17000154")]
	public bool IsTrialSubscribed
	{
		[Token(Token = "0x6000BFD")]
		[Address(RVA = "0x979434", Offset = "0x979434", VA = "0x979434")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000155")]
	public bool IsTrialSubscriptionConsumed
	{
		[Token(Token = "0x6000BFE")]
		[Address(RVA = "0x97946C", Offset = "0x97946C", VA = "0x97946C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000156")]
	public bool IsSubscribed
	{
		[Token(Token = "0x6000BFF")]
		[Address(RVA = "0x9795BC", Offset = "0x9795BC", VA = "0x9795BC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000157")]
	public long NextLoyaltyClaimTimestamp
	{
		[Token(Token = "0x6000C00")]
		[Address(RVA = "0x9796CC", Offset = "0x9796CC", VA = "0x9796CC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C01")]
		[Address(RVA = "0x9796D4", Offset = "0x9796D4", VA = "0x9796D4")]
		set
		{
		}
	}

	[Token(Token = "0x17000158")]
	public bool HasSeenTutorialVideo
	{
		[Token(Token = "0x6000C02")]
		[Address(RVA = "0x9796F0", Offset = "0x9796F0", VA = "0x9796F0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C03")]
		[Address(RVA = "0x9796F8", Offset = "0x9796F8", VA = "0x9796F8")]
		set
		{
		}
	}

	[Token(Token = "0x17000159")]
	public int AdsWatched
	{
		[Token(Token = "0x6000C04")]
		[Address(RVA = "0x979720", Offset = "0x979720", VA = "0x979720")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C05")]
		[Address(RVA = "0x979728", Offset = "0x979728", VA = "0x979728")]
		set
		{
		}
	}

	[Token(Token = "0x1700015A")]
	public long LastAdCooldownTimestamp
	{
		[Token(Token = "0x6000C06")]
		[Address(RVA = "0x979744", Offset = "0x979744", VA = "0x979744")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C07")]
		[Address(RVA = "0x97974C", Offset = "0x97974C", VA = "0x97974C")]
		set
		{
		}
	}

	[Token(Token = "0x1700015B")]
	public bool IsFTUEIntroSequenceCompleted
	{
		[Token(Token = "0x6000C08")]
		[Address(RVA = "0x979768", Offset = "0x979768", VA = "0x979768")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C09")]
		[Address(RVA = "0x979770", Offset = "0x979770", VA = "0x979770")]
		set
		{
		}
	}

	[Token(Token = "0x1700015C")]
	public string KeyFTUESceneSelection
	{
		[Token(Token = "0x6000C0A")]
		[Address(RVA = "0x979798", Offset = "0x979798", VA = "0x979798")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000C0B")]
		[Address(RVA = "0x9797A0", Offset = "0x9797A0", VA = "0x9797A0")]
		set
		{
		}
	}

	[Token(Token = "0x1700015D")]
	public bool HasPlayedPooperPicker
	{
		[Token(Token = "0x6000C0C")]
		[Address(RVA = "0x979834", Offset = "0x979834", VA = "0x979834")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C0D")]
		[Address(RVA = "0x97983C", Offset = "0x97983C", VA = "0x97983C")]
		set
		{
		}
	}

	[Token(Token = "0x1700015E")]
	public IEnumerable<FriendGift> GiftMessages
	{
		[Token(Token = "0x6000C17")]
		[Address(RVA = "0x97A6E0", Offset = "0x97A6E0", VA = "0x97A6E0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700015F")]
	public bool RatedApp
	{
		[Token(Token = "0x6000C1D")]
		[Address(RVA = "0x97A9F0", Offset = "0x97A9F0", VA = "0x97A9F0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000160")]
	public bool RatingRewardGiven
	{
		[Token(Token = "0x6000C1E")]
		[Address(RVA = "0x97AAA0", Offset = "0x97AAA0", VA = "0x97AAA0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000161")]
	public string LastRatingVersion
	{
		[Token(Token = "0x6000C1F")]
		[Address(RVA = "0x97AA98", Offset = "0x97AA98", VA = "0x97AA98")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000C20")]
		[Address(RVA = "0x97AB50", Offset = "0x97AB50", VA = "0x97AB50")]
		set
		{
		}
	}

	[Token(Token = "0x17000162")]
	public string LastRatingRewardVersion
	{
		[Token(Token = "0x6000C21")]
		[Address(RVA = "0x97AB48", Offset = "0x97AB48", VA = "0x97AB48")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000C22")]
		[Address(RVA = "0x97ABE8", Offset = "0x97ABE8", VA = "0x97ABE8")]
		set
		{
		}
	}

	[Token(Token = "0x17000163")]
	public bool FirstFacebookLogin
	{
		[Token(Token = "0x6000C23")]
		[Address(RVA = "0x97AC80", Offset = "0x97AC80", VA = "0x97AC80")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C24")]
		[Address(RVA = "0x97AC88", Offset = "0x97AC88", VA = "0x97AC88")]
		set
		{
		}
	}

	[Token(Token = "0x17000164")]
	public bool FirstFacebookLikeOurPage
	{
		[Token(Token = "0x6000C25")]
		[Address(RVA = "0x97ACB0", Offset = "0x97ACB0", VA = "0x97ACB0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C26")]
		[Address(RVA = "0x97ACB8", Offset = "0x97ACB8", VA = "0x97ACB8")]
		set
		{
		}
	}

	[Token(Token = "0x17000165")]
	public DateTime NextInterstitialAdReset
	{
		[Token(Token = "0x6000C27")]
		[Address(RVA = "0x97ACE0", Offset = "0x97ACE0", VA = "0x97ACE0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C28")]
		[Address(RVA = "0x97ACEC", Offset = "0x97ACEC", VA = "0x97ACEC")]
		set
		{
		}
	}

	[Token(Token = "0x14000066")]
	public event Action OnLastFreebieSpinUsed
	{
		[Token(Token = "0x6000C0E")]
		[Address(RVA = "0x979864", Offset = "0x979864", VA = "0x979864")]
		add
		{
		}
		[Token(Token = "0x6000C0F")]
		[Address(RVA = "0x979950", Offset = "0x979950", VA = "0x979950")]
		remove
		{
		}
	}

	[Token(Token = "0x6000BA9")]
	[Address(RVA = "0x977840", Offset = "0x977840", VA = "0x977840")]
	public SerializedUserData()
	{
	}

	[Token(Token = "0x6000BAF")]
	[Address(RVA = "0x977B00", Offset = "0x977B00", VA = "0x977B00")]
	public GDPR.Consent GetGDPRConsent(string consentId)
	{
		return null;
	}

	[Token(Token = "0x6000BB0")]
	[Address(RVA = "0x977BD4", Offset = "0x977BD4", VA = "0x977BD4")]
	public GDPR.Consent AddOrUpdateGDPRConsent(string consentId, bool accepted, bool isCloudDirty = true)
	{
		return null;
	}

	[Token(Token = "0x6000BC8")]
	[Address(RVA = "0x96BB30", Offset = "0x96BB30", VA = "0x96BB30")]
	public float GetSlotCollectionProgression(string slotId)
	{
		return default;
	}

	[Token(Token = "0x6000BC9")]
	[Address(RVA = "0x9782F4", Offset = "0x9782F4", VA = "0x9782F4")]
	public void SetSlotCollectionProgression(string slotId, float progression)
	{
	}

	[Token(Token = "0x6000BCA")]
	[Address(RVA = "0x978470", Offset = "0x978470", VA = "0x978470")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x824E84", Offset = "0x824E84")]
	public void SetLegacySlotCollectionXP(string slotId, long xp)
	{
	}

	[Token(Token = "0x6000BCB")]
	[Address(RVA = "0x978574", Offset = "0x978574", VA = "0x978574")]
	public bool TryGetFriendGiftTimeStamp(string id, out DateTime timestamp)
	{
		return default;
	}

	[Token(Token = "0x6000BCC")]
	[Address(RVA = "0x9785E8", Offset = "0x9785E8", VA = "0x9785E8")]
	public void SetFriendGiftTimeStamp(string id, DateTime timestamp)
	{
	}

	[Token(Token = "0x6000BD4")]
	[Address(RVA = "0x978AB8", Offset = "0x978AB8", VA = "0x978AB8")]
	public void AddPreviouslyUnlockedSlot(string id)
	{
	}

	[Token(Token = "0x6000BD5")]
	[Address(RVA = "0x978B5C", Offset = "0x978B5C", VA = "0x978B5C")]
	public void ClearPreviouslyUnlockedSlots()
	{
	}

	[Token(Token = "0x6000BD7")]
	[Address(RVA = "0x978BF4", Offset = "0x978BF4", VA = "0x978BF4")]
	public void AddPreviouslyUnlockedWorld(string id)
	{
	}

	[Token(Token = "0x6000BF0")]
	[Address(RVA = "0x978F24", Offset = "0x978F24", VA = "0x978F24")]
	public void ActivateTrialSubscription()
	{
	}

	[Token(Token = "0x6000BF1")]
	[Address(RVA = "0x97907C", Offset = "0x97907C", VA = "0x97907C")]
	public void ConsumeTrialSubscription()
	{
	}

	[Token(Token = "0x6000C10")]
	[Address(RVA = "0x979A3C", Offset = "0x979A3C", VA = "0x979A3C")]
	public int GetRemainingFreebieCountForCurrentScene(FreebiesPackData.FreebieType freebieType)
	{
		return default;
	}

	[Token(Token = "0x6000C11")]
	[Address(RVA = "0x979F08", Offset = "0x979F08", VA = "0x979F08")]
	public int GetFreebieRemainingSpinsCount(string freebieTicketId)
	{
		return default;
	}

	[Token(Token = "0x6000C12")]
	[Address(RVA = "0x979B08", Offset = "0x979B08", VA = "0x979B08")]
	public string GetUsersOldestTicketIdOfTypeForSlot(FreebiesPackData.FreebieType freebieType, string location)
	{
		return null;
	}

	[Token(Token = "0x6000C13")]
	[Address(RVA = "0x97A0A0", Offset = "0x97A0A0", VA = "0x97A0A0")]
	public void AddFreebiePacksToUser(string freebiePackId, int numberOfTickets)
	{
	}

	[Token(Token = "0x6000C14")]
	[Address(RVA = "0x97A3CC", Offset = "0x97A3CC", VA = "0x97A3CC")]
	public void UseSpinOnFreebieTicket(string freebieTicketId, int numberOfSpins)
	{
	}

	[Token(Token = "0x6000C15")]
	[Address(RVA = "0x97A5EC", Offset = "0x97A5EC", VA = "0x97A5EC")]
	public bool TryGetSlotSaveData(string objectId, out string jsonData)
	{
		return default;
	}

	[Token(Token = "0x6000C16")]
	[Address(RVA = "0x97A660", Offset = "0x97A660", VA = "0x97A660")]
	public void SetSlotSaveData(string objectId, string jsonData)
	{
	}

	[Token(Token = "0x6000C18")]
	[Address(RVA = "0x97A6E8", Offset = "0x97A6E8", VA = "0x97A6E8")]
	public void ClearGiftMessages()
	{
	}

	[Token(Token = "0x6000C19")]
	[Address(RVA = "0x97A778", Offset = "0x97A778", VA = "0x97A778")]
	public void AddGiftMessage(FriendGift gift)
	{
	}

	[Token(Token = "0x6000C1A")]
	[Address(RVA = "0x97A81C", Offset = "0x97A81C", VA = "0x97A81C")]
	public int GetGiftMessagesCount()
	{
		return default;
	}

	[Token(Token = "0x6000C1B")]
	[Address(RVA = "0x97A878", Offset = "0x97A878", VA = "0x97A878")]
	public FriendGift FindUsedMessage(FriendGift message)
	{
		return null;
	}

	[Token(Token = "0x6000C1C")]
	[Address(RVA = "0x97A94C", Offset = "0x97A94C", VA = "0x97A94C")]
	public void AddUsedMessage(FriendGift message)
	{
	}

	[Token(Token = "0x6000C29")]
	[Address(RVA = "0x97AD94", Offset = "0x97AD94", VA = "0x97AD94", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x6000C2A")]
	[Address(RVA = "0x97B1EC", Offset = "0x97B1EC", VA = "0x97B1EC", Slot = "4")]
	public override int GetCurrentSchemaVersion()
	{
		return default;
	}

	[Token(Token = "0x6000C2B")]
	[Address(RVA = "0x97B1F4", Offset = "0x97B1F4", VA = "0x97B1F4", Slot = "10")]
	protected override void OnDeprecatedSchemaLoaded()
	{
	}

	[Token(Token = "0x6000C2C")]
	[Address(RVA = "0x97B3A0", Offset = "0x97B3A0", VA = "0x97B3A0", Slot = "8")]
	protected override void PostLoad()
	{
	}

	[Token(Token = "0x6000C2D")]
	[Address(RVA = "0x97B5A8", Offset = "0x97B5A8", VA = "0x97B5A8", Slot = "5")]
	protected override bool PreSave()
	{
		return default;
	}
}
