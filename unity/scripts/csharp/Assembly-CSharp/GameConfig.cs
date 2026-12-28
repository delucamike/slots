using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000B3")]
public class GameConfig : ScriptableObject
{
	[Serializable]
	[Token(Token = "0x20000B4")]
	public class WebQualitySetting
	{
		[Token(Token = "0x40003D6")]
		[FieldOffset(Offset = "0x10")]
		public string BrowserName;

		[Token(Token = "0x40003D7")]
		[FieldOffset(Offset = "0x18")]
		public int QualityLevel;

		[Token(Token = "0x60004FE")]
		[Address(RVA = "0x18F9EC4", Offset = "0x18F9EC4", VA = "0x18F9EC4")]
		public WebQualitySetting()
		{
		}
	}

	[Token(Token = "0x20000B5")]
	public enum LevelLockedFeature
	{
		[Token(Token = "0x40003D9")]
		Ads,
		[Token(Token = "0x40003DA")]
		Subscription,
		[Token(Token = "0x40003DB")]
		Scratchers,
		[Token(Token = "0x40003DC")]
		SpecialEvents,
		[Token(Token = "0x40003DD")]
		DailyChallenges,
		[Token(Token = "0x40003DE")]
		Collections,
		[Token(Token = "0x40003DF")]
		Charms,
		[Token(Token = "0x40003E0")]
		ForceSubscriptionTrial,
		[Token(Token = "0x40003E1")]
		LoyaltyWorld,
		[Token(Token = "0x40003E2")]
		EllenPointsPacks,
		[Token(Token = "0x40003E3")]
		Count
	}

	[Token(Token = "0x20000B6")]
	public enum FeatureUnlockType
	{
		[Token(Token = "0x40003E5")]
		LevelReq,
		[Token(Token = "0x40003E6")]
		LoyaltyTier,
		[Token(Token = "0x40003E7")]
		LoyaltyPoints
	}

	[Serializable]
	[Token(Token = "0x20000B7")]
	public class FeaturesDefinitionDictionaryValue : SerializedDictionary.Data<string, FeatureDefinition>
	{
		[Serializable]
		[Token(Token = "0x20000B8")]
		public new class Dictionary : Dictionary<FeaturesDefinitionDictionaryValue>
		{
			[Token(Token = "0x6000500")]
			[Address(RVA = "0x18F9E74", Offset = "0x18F9E74", VA = "0x18F9E74")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x60004FF")]
		[Address(RVA = "0x18F9E24", Offset = "0x18F9E24", VA = "0x18F9E24")]
		public FeaturesDefinitionDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000B9")]
	public class FeatureDefinition
	{
		[Token(Token = "0x40003E8")]
		[FieldOffset(Offset = "0x10")]
		public bool UnlockedFeature;

		[Token(Token = "0x40003E9")]
		[FieldOffset(Offset = "0x14")]
		public int UnlockLevel;

		[Token(Token = "0x40003EA")]
		[FieldOffset(Offset = "0x18")]
		public int UnlockLoyaltyTier;

		[Token(Token = "0x40003EB")]
		[FieldOffset(Offset = "0x1C")]
		public int UnlockLoyaltyPoints;

		[Token(Token = "0x6000501")]
		[Address(RVA = "0x18F9E1C", Offset = "0x18F9E1C", VA = "0x18F9E1C")]
		public FeatureDefinition()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000BA")]
	public class FeatureUnlock : FeaturesDefinitionDictionaryValue.Dictionary
	{
		[Token(Token = "0x6000502")]
		[Address(RVA = "0x18F9914", Offset = "0x18F9914", VA = "0x18F9914")]
		public FeatureUnlock()
		{
		}
	}

	[Token(Token = "0x40003A3")]
	[FieldOffset(Offset = "0x0")]
	public static string sXpGainModifierField;

	[Token(Token = "0x40003A4")]
	[FieldOffset(Offset = "0x8")]
	public static string sCollectionXPFactorField;

	[Token(Token = "0x40003A5")]
	[FieldOffset(Offset = "0x10")]
	public static string sFeatureUnlockField;

	[Token(Token = "0x40003A6")]
	[FieldOffset(Offset = "0x18")]
	public static string sPiggyCycleValueModifier;

	[Token(Token = "0x40003A7")]
	[FieldOffset(Offset = "0x18")]
	public float BetXpFactor;

	[Token(Token = "0x40003A8")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _defaultBalanceID;

	[Token(Token = "0x40003A9")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private int _newDayStartHour;

	[Token(Token = "0x40003AA")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private SlotsUnlockConfig _slotsUnlockConfig;

	[Token(Token = "0x40003AB")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float _returnRate;

	[Token(Token = "0x40003AC")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private double _delayBetweenInterstitialAdsInHours;

	[Token(Token = "0x40003AD")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float _subscriptionLoyaltyIAPMultiplier;

	[Token(Token = "0x40003AE")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private int _piggyBankCoolDownSeconds;

	[Token(Token = "0x40003AF")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private int _nbMaxPiggyBankFreeActivations;

	[Token(Token = "0x40003B0")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	private int _maxPiggyBankTimeDuration;

	[Token(Token = "0x40003B1")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private int _rateAppPopupLevel;

	[Token(Token = "0x40003B2")]
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	private int _deeplinksMinimumLevel;

	[Token(Token = "0x40003B3")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x81D27C", Offset = "0x81D27C")]
	private int _delayNewEventsUpdate;

	[Token(Token = "0x40003B4")]
	[FieldOffset(Offset = "0x64")]
	[SerializeField]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x81D2C8", Offset = "0x81D2C8")]
	private int _delayStartUpEventUpdate;

	[Token(Token = "0x40003B5")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private string _coinsGiftID;

	[Token(Token = "0x40003B6")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private string _firstLoginGiftID;

	[Token(Token = "0x40003B7")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private string _firstFBLikeGiftID;

	[Token(Token = "0x40003B8")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private string _giftMsgSubject;

	[Token(Token = "0x40003B9")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private long _initialPiggySavings;

	[Token(Token = "0x40003BA")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private long _ratingCreditsReward;

	[Token(Token = "0x40003BB")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private long _minThresholdToBreakPiggyBank;

	[Token(Token = "0x40003BC")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private float _slotMachineIdleDelay;

	[Token(Token = "0x40003BD")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private string _rateAppVersion;

	[Token(Token = "0x40003BE")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private int _maxDataDownloadSizeMB;

	[Token(Token = "0x40003BF")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private string _videoAdsEventId;

	[Token(Token = "0x40003C0")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private int _numberOfBots;

	[Token(Token = "0x40003C1")]
	[FieldOffset(Offset = "0xC4")]
	[SerializeField]
	private float _limitedQuantityRequestDelay;

	[Token(Token = "0x40003C2")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private WebQualitySetting[] _qualitySettings;

	[Token(Token = "0x40003C3")]
	[FieldOffset(Offset = "0xD0")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x81D3F4", Offset = "0x81D3F4")]
	[SerializeField]
	private int _returnBonusCooldown;

	[Token(Token = "0x40003C4")]
	[FieldOffset(Offset = "0xD4")]
	[SerializeField]
	private int _returnBonusMaxStreak;

	[Token(Token = "0x40003C5")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private string _returnBonusMaxStreakReward;

	[Token(Token = "0x40003C6")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private long _friendReturnBonusFactor;

	[Token(Token = "0x40003C7")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private List<float> _dailyLoginRatios;

	[Token(Token = "0x40003C8")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private int _returnBonusCloseDelay;

	[Token(Token = "0x40003C9")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x81D490", Offset = "0x81D490")]
	private string _dailyLoginResetTime;

	[Token(Token = "0x40003CA")]
	[FieldOffset(Offset = "0x100")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x81D4DC", Offset = "0x81D4DC")]
	[SerializeField]
	private int _tournamentRefreshRateInSeconds;

	[Token(Token = "0x40003CB")]
	[FieldOffset(Offset = "0x104")]
	[SerializeField]
	private int _tournamentScoreRatio;

	[Token(Token = "0x40003CC")]
	[FieldOffset(Offset = "0x108")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x81D538", Offset = "0x81D538")]
	[SerializeField]
	private long _ellenPointsMaxAmount;

	[Token(Token = "0x40003CD")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private float _infoToasterIdleTime;

	[Token(Token = "0x40003CE")]
	[FieldOffset(Offset = "0x114")]
	[SerializeField]
	private float _completeChallengeToasterIdleTime;

	[Token(Token = "0x40003CF")]
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	private float _partialChallengeToasterIdleTime;

	[Token(Token = "0x40003D0")]
	[FieldOffset(Offset = "0x120")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x81D5B4", Offset = "0x81D5B4")]
	[SerializeField]
	private double _collectionXpFactor;

	[Token(Token = "0x40003D1")]
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	private double _xpGainModifier;

	[Token(Token = "0x40003D2")]
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	private double _piggyCycleValueModifier;

	[Token(Token = "0x40003D3")]
	[FieldOffset(Offset = "0x138")]
	private List<string> _enumsToStringFeature;

	[Token(Token = "0x40003D4")]
	[FieldOffset(Offset = "0x140")]
	[SerializeField]
	private FeatureUnlock _unlockLevels;

	[Token(Token = "0x40003D5")]
	[FieldOffset(Offset = "0x20")]
	private static GameConfig _instance;

	[Token(Token = "0x17000059")]
	public string DefaultBalanceID
	{
		[Token(Token = "0x60004CF")]
		[Address(RVA = "0x18EF95C", Offset = "0x18EF95C", VA = "0x18EF95C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700005A")]
	public int NewDayStartHour
	{
		[Token(Token = "0x60004D0")]
		[Address(RVA = "0x18F9918", Offset = "0x18F9918", VA = "0x18F9918")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700005B")]
	public SlotsUnlockConfig SlotsUnlockData
	{
		[Token(Token = "0x60004D1")]
		[Address(RVA = "0x18F9920", Offset = "0x18F9920", VA = "0x18F9920")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700005C")]
	public float ReturnRate
	{
		[Token(Token = "0x60004D2")]
		[Address(RVA = "0x18F9928", Offset = "0x18F9928", VA = "0x18F9928")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700005D")]
	public double DelayBetweenInterstitialAdsInHours
	{
		[Token(Token = "0x60004D3")]
		[Address(RVA = "0x18F9930", Offset = "0x18F9930", VA = "0x18F9930")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700005E")]
	public float SubscriptionLoyaltyIAPMultiplier
	{
		[Token(Token = "0x60004D4")]
		[Address(RVA = "0x18F9938", Offset = "0x18F9938", VA = "0x18F9938")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700005F")]
	public int PiggyBankCoolDownSeconds
	{
		[Token(Token = "0x60004D5")]
		[Address(RVA = "0x18F9940", Offset = "0x18F9940", VA = "0x18F9940")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000060")]
	public int NbMaxPiggyBankFreeActivations
	{
		[Token(Token = "0x60004D6")]
		[Address(RVA = "0x18F9948", Offset = "0x18F9948", VA = "0x18F9948")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000061")]
	public int MaxPiggyBankTimeDuration
	{
		[Token(Token = "0x60004D7")]
		[Address(RVA = "0x18F9950", Offset = "0x18F9950", VA = "0x18F9950")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000062")]
	public int RateAppPopupLevel
	{
		[Token(Token = "0x60004D8")]
		[Address(RVA = "0x18F9958", Offset = "0x18F9958", VA = "0x18F9958")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000063")]
	public int DeeplinksMinimumLevel
	{
		[Token(Token = "0x60004D9")]
		[Address(RVA = "0x18F9960", Offset = "0x18F9960", VA = "0x18F9960")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000064")]
	public int DelayNewEventsUpdate
	{
		[Token(Token = "0x60004DA")]
		[Address(RVA = "0x18F9968", Offset = "0x18F9968", VA = "0x18F9968")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000065")]
	public int DelayStartUpEventUpdate
	{
		[Token(Token = "0x60004DB")]
		[Address(RVA = "0x18F8664", Offset = "0x18F8664", VA = "0x18F8664")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000066")]
	public string CoinsGiftID
	{
		[Token(Token = "0x60004DC")]
		[Address(RVA = "0x18E7ADC", Offset = "0x18E7ADC", VA = "0x18E7ADC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000067")]
	public string FirstLoginGiftID
	{
		[Token(Token = "0x60004DD")]
		[Address(RVA = "0x18F9970", Offset = "0x18F9970", VA = "0x18F9970")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000068")]
	public string FirstFbLikeGiftID
	{
		[Token(Token = "0x60004DE")]
		[Address(RVA = "0x18F9978", Offset = "0x18F9978", VA = "0x18F9978")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000069")]
	public string GiftMessageSubject
	{
		[Token(Token = "0x60004DF")]
		[Address(RVA = "0x18E7AE4", Offset = "0x18E7AE4", VA = "0x18E7AE4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700006A")]
	public long InitialPiggySavings
	{
		[Token(Token = "0x60004E0")]
		[Address(RVA = "0x18F9980", Offset = "0x18F9980", VA = "0x18F9980")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700006B")]
	public long RatingCreditsReward
	{
		[Token(Token = "0x60004E1")]
		[Address(RVA = "0x18F9988", Offset = "0x18F9988", VA = "0x18F9988")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700006C")]
	public long MinThresholdToBreakPiggyBank
	{
		[Token(Token = "0x60004E2")]
		[Address(RVA = "0x18F9990", Offset = "0x18F9990", VA = "0x18F9990")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700006D")]
	public float SlotMachineIdleDelay
	{
		[Token(Token = "0x60004E3")]
		[Address(RVA = "0x18F9998", Offset = "0x18F9998", VA = "0x18F9998")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700006E")]
	public string RateAppVersion
	{
		[Token(Token = "0x60004E4")]
		[Address(RVA = "0x18F99A0", Offset = "0x18F99A0", VA = "0x18F99A0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700006F")]
	public int MaxDataDownloadSizeMB
	{
		[Token(Token = "0x60004E5")]
		[Address(RVA = "0x18F99A8", Offset = "0x18F99A8", VA = "0x18F99A8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000070")]
	public string VideoAdsEventId
	{
		[Token(Token = "0x60004E6")]
		[Address(RVA = "0x18F99B0", Offset = "0x18F99B0", VA = "0x18F99B0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000071")]
	public int NumberOfBots
	{
		[Token(Token = "0x60004E7")]
		[Address(RVA = "0x18F99B8", Offset = "0x18F99B8", VA = "0x18F99B8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000072")]
	public float LimitedQuantityRequestDelay
	{
		[Token(Token = "0x60004E8")]
		[Address(RVA = "0x18F99C0", Offset = "0x18F99C0", VA = "0x18F99C0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000073")]
	public WebQualitySetting[] QualitySettings
	{
		[Token(Token = "0x60004E9")]
		[Address(RVA = "0x18F99C8", Offset = "0x18F99C8", VA = "0x18F99C8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000074")]
	public int ReturnBonusCooldown
	{
		[Token(Token = "0x60004EA")]
		[Address(RVA = "0x18F99D0", Offset = "0x18F99D0", VA = "0x18F99D0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000075")]
	public int ReturnBonusMaxStreak
	{
		[Token(Token = "0x60004EB")]
		[Address(RVA = "0x18F99D8", Offset = "0x18F99D8", VA = "0x18F99D8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000076")]
	public string ReturnBonusMaxStreakReward
	{
		[Token(Token = "0x60004EC")]
		[Address(RVA = "0x18F99E0", Offset = "0x18F99E0", VA = "0x18F99E0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000077")]
	public long FriendReturnBonusFactor
	{
		[Token(Token = "0x60004ED")]
		[Address(RVA = "0x18F99E8", Offset = "0x18F99E8", VA = "0x18F99E8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000078")]
	public List<float> DailyLoginRatios
	{
		[Token(Token = "0x60004EE")]
		[Address(RVA = "0x18F99F0", Offset = "0x18F99F0", VA = "0x18F99F0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000079")]
	public int ReturnBonusCloseDelay
	{
		[Token(Token = "0x60004EF")]
		[Address(RVA = "0x18F99F8", Offset = "0x18F99F8", VA = "0x18F99F8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700007A")]
	public string DailyLoginResetTime
	{
		[Token(Token = "0x60004F0")]
		[Address(RVA = "0x18F9A00", Offset = "0x18F9A00", VA = "0x18F9A00")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700007B")]
	public int TournamentRefreshRateInSeconds
	{
		[Token(Token = "0x60004F1")]
		[Address(RVA = "0x18F9A08", Offset = "0x18F9A08", VA = "0x18F9A08")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700007C")]
	public int TournamentScoreRatio
	{
		[Token(Token = "0x60004F2")]
		[Address(RVA = "0x18F9A10", Offset = "0x18F9A10", VA = "0x18F9A10")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700007D")]
	public long EllenPointsMaxAmount
	{
		[Token(Token = "0x60004F3")]
		[Address(RVA = "0x18F9A18", Offset = "0x18F9A18", VA = "0x18F9A18")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700007E")]
	public float InfoToasterIdleTime
	{
		[Token(Token = "0x60004F4")]
		[Address(RVA = "0x18F9A20", Offset = "0x18F9A20", VA = "0x18F9A20")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700007F")]
	public float CompleteChallengeToasterIdleTime
	{
		[Token(Token = "0x60004F5")]
		[Address(RVA = "0x18F9A28", Offset = "0x18F9A28", VA = "0x18F9A28")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000080")]
	public float PartialChallengeToasterIdleTime
	{
		[Token(Token = "0x60004F6")]
		[Address(RVA = "0x18F9A30", Offset = "0x18F9A30", VA = "0x18F9A30")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000081")]
	public FeatureUnlock UnlockLevel
	{
		[Token(Token = "0x60004F8")]
		[Address(RVA = "0x18F9B00", Offset = "0x18F9B00", VA = "0x18F9B00")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000082")]
	public static GameConfig Instance
	{
		[Token(Token = "0x60004FA")]
		[Address(RVA = "0x18E7A74", Offset = "0x18E7A74", VA = "0x18E7A74")]
		get
		{
			return null;
		}
		[Token(Token = "0x60004FB")]
		[Address(RVA = "0x18F9C0C", Offset = "0x18F9C0C", VA = "0x18F9C0C")]
		set
		{
		}
	}

	[Token(Token = "0x60004CE")]
	[Address(RVA = "0x18F9814", Offset = "0x18F9814", VA = "0x18F9814")]
	public GameConfig()
	{
	}

	[Token(Token = "0x60004F7")]
	[Address(RVA = "0x18F9A38", Offset = "0x18F9A38", VA = "0x18F9A38")]
	public string GetLevelLockedFeatureString(LevelLockedFeature feature)
	{
		return null;
	}

	[Token(Token = "0x60004F9")]
	[Address(RVA = "0x18F9B08", Offset = "0x18F9B08", VA = "0x18F9B08")]
	public FeatureDefinition GetUnlockCondtions(LevelLockedFeature levelLockedFeature)
	{
		return null;
	}

	[Token(Token = "0x60004FC")]
	[Address(RVA = "0x18F9C78", Offset = "0x18F9C78", VA = "0x18F9C78")]
	public void OnEnable()
	{
	}
}
