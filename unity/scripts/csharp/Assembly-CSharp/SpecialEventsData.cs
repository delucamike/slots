using System;
using System.Collections.Generic;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000F6")]
public class SpecialEventsData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x20000F7")]
	public class SpecialEventDefinitionDictionaryValue : SerializedDictionary.Data<string, SpecialEventDefinition>
	{
		[Serializable]
		[Token(Token = "0x20000F8")]
		public new class Dictionary : Dictionary<SpecialEventDefinitionDictionaryValue>
		{
			[Token(Token = "0x6000569")]
			[Address(RVA = "0xA91918", Offset = "0xA91918", VA = "0xA91918")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x6000568")]
		[Address(RVA = "0xA91EB0", Offset = "0xA91EB0", VA = "0xA91EB0")]
		public SpecialEventDefinitionDictionaryValue()
		{
		}
	}

	[Token(Token = "0x20000F9")]
	public enum State
	{
		[Token(Token = "0x40004B0")]
		None,
		[Token(Token = "0x40004B1")]
		Activated,
		[Token(Token = "0x40004B2")]
		Triggered
	}

	[Token(Token = "0x20000FA")]
	public enum DisplayLocation
	{
		[Token(Token = "0x40004B4")]
		DynamicHUD_PartyXp,
		[Token(Token = "0x40004B5")]
		DynamicHUD_IAP,
		[Token(Token = "0x40004B6")]
		DynamicHUD_SlotsPreview,
		[Token(Token = "0x40004B7")]
		HUD_LevelBar,
		[Token(Token = "0x40004B8")]
		HUD_Loyalty,
		[Token(Token = "0x40004B9")]
		HUD_ReturnBonus,
		[Token(Token = "0x40004BA")]
		HUD_Shop,
		[Token(Token = "0x40004BB")]
		Slots_Frenzy,
		[Token(Token = "0x40004BC")]
		DynamicHUD_Milestone,
		[Token(Token = "0x40004BD")]
		DynamicHUD_Tournament,
		[Token(Token = "0x40004BE")]
		DynamicHUD_ChallengeEvent,
		[Token(Token = "0x40004BF")]
		DynamicHUD_IAP_Limited,
		[Token(Token = "0x40004C0")]
		DynamicHUD_IAP_GRWT,
		[Token(Token = "0x40004C1")]
		HUD_ShopFree,
		[Token(Token = "0x40004C2")]
		HUD_BetSelector
	}

	[Serializable]
	[Token(Token = "0x20000FB")]
	public class SpecialEventDefinition
	{
		[Token(Token = "0x40004C3")]
		[FieldOffset(Offset = "0x10")]
		public string EventID;

		[Token(Token = "0x40004C4")]
		[FieldOffset(Offset = "0x18")]
		public List<DisplayLocation> DisplayLocations;

		[Token(Token = "0x40004C5")]
		[FieldOffset(Offset = "0x20")]
		public string PopupInfo;

		[Token(Token = "0x40004C6")]
		[FieldOffset(Offset = "0x28")]
		[SerializeField]
		private int _startTimeMinutes;

		[Token(Token = "0x40004C7")]
		[FieldOffset(Offset = "0x2C")]
		[SerializeField]
		private int _endTimeMinutes;

		[Token(Token = "0x40004C8")]
		[FieldOffset(Offset = "0x30")]
		public int DurationSeconds;

		[Token(Token = "0x40004C9")]
		[FieldOffset(Offset = "0x38")]
		public List<string> EventTriggerIds;

		[Token(Token = "0x40004CA")]
		[FieldOffset(Offset = "0x40")]
		public List<string> EventEffectIds;

		[Token(Token = "0x40004CB")]
		[FieldOffset(Offset = "0x48")]
		public Dictionary<string, string> CustomData;

		[Token(Token = "0x40004CC")]
		[FieldOffset(Offset = "0x50")]
		public string RewardId;

		[Token(Token = "0x40004CD")]
		[FieldOffset(Offset = "0x58")]
		public bool IsRepeatable;

		[Token(Token = "0x40004CE")]
		[FieldOffset(Offset = "0x59")]
		public bool IsDurationStackable;

		[Token(Token = "0x40004CF")]
		[FieldOffset(Offset = "0x5C")]
		public int CooldownSeconds;

		[Token(Token = "0x40004D0")]
		[FieldOffset(Offset = "0x60")]
		public int MaxUses;

		[Token(Token = "0x40004D1")]
		[FieldOffset(Offset = "0x64")]
		public bool IsOnlineOnly;

		[Token(Token = "0x40004D2")]
		[FieldOffset(Offset = "0x65")]
		public bool IsRewardInstant;

		[Token(Token = "0x40004D3")]
		[FieldOffset(Offset = "0x66")]
		public bool IsExclusive;

		[Token(Token = "0x40004D4")]
		[FieldOffset(Offset = "0x67")]
		[HideInInspector]
		public bool GrantReward;

		[Token(Token = "0x40004D5")]
		[FieldOffset(Offset = "0x68")]
		[SerializeField]
		[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x81DC28", Offset = "0x81DC28")]
		private bool _isUTC;

		[Token(Token = "0x40004D6")]
		[FieldOffset(Offset = "0x70")]
		private DateTime _startTime;

		[Token(Token = "0x40004D7")]
		[FieldOffset(Offset = "0x80")]
		private DateTime _endTime;

		[Token(Token = "0x1700008D")]
		public int StartTimeMinutes
		{
			[Token(Token = "0x600056C")]
			[Address(RVA = "0xA919A0", Offset = "0xA919A0", VA = "0xA919A0")]
			get
			{
				return default;
			}
			[Token(Token = "0x600056D")]
			[Address(RVA = "0xA8DD98", Offset = "0xA8DD98", VA = "0xA8DD98")]
			set
			{
			}
		}

		[Token(Token = "0x1700008E")]
		public int EndTimeMinutes
		{
			[Token(Token = "0x600056E")]
			[Address(RVA = "0xA8CCC0", Offset = "0xA8CCC0", VA = "0xA8CCC0")]
			get
			{
				return default;
			}
			[Token(Token = "0x600056F")]
			[Address(RVA = "0xA8DDAC", Offset = "0xA8DDAC", VA = "0xA8DDAC")]
			set
			{
			}
		}

		[Token(Token = "0x1700008F")]
		public bool IsUTC
		{
			[Token(Token = "0x6000570")]
			[Address(RVA = "0xA919B0", Offset = "0xA919B0", VA = "0xA919B0")]
			get
			{
				return default;
			}
			[Token(Token = "0x6000571")]
			[Address(RVA = "0xA8DDC0", Offset = "0xA8DDC0", VA = "0xA8DDC0")]
			set
			{
			}
		}

		[Token(Token = "0x17000090")]
		public DateTime StartTime
		{
			[Token(Token = "0x6000573")]
			[Address(RVA = "0xA8749C", Offset = "0xA8749C", VA = "0xA8749C")]
			get
			{
				return default;
			}
			[Token(Token = "0x6000574")]
			[Address(RVA = "0xA8E7D4", Offset = "0xA8E7D4", VA = "0xA8E7D4")]
			set
			{
			}
		}

		[Token(Token = "0x17000091")]
		public DateTime EndTime
		{
			[Token(Token = "0x6000576")]
			[Address(RVA = "0xA87490", Offset = "0xA87490", VA = "0xA87490")]
			get
			{
				return default;
			}
			[Token(Token = "0x6000577")]
			[Address(RVA = "0xA8E7DC", Offset = "0xA8E7DC", VA = "0xA8E7DC")]
			set
			{
			}
		}

		[Token(Token = "0x600056A")]
		[Address(RVA = "0xA919A8", Offset = "0xA919A8", VA = "0xA919A8")]
		public SpecialEventDefinition()
		{
		}

		[Token(Token = "0x600056B")]
		[Address(RVA = "0xA8BF5C", Offset = "0xA8BF5C", VA = "0xA8BF5C")]
		public SpecialEventDefinition(SpecialEventDefinition eventDef)
		{
		}

		[Token(Token = "0x6000572")]
		[Address(RVA = "0xA8C1D0", Offset = "0xA8C1D0", VA = "0xA8C1D0")]
		public void CalculateStartTime()
		{
		}

		[Token(Token = "0x6000575")]
		[Address(RVA = "0xA8D000", Offset = "0xA8D000", VA = "0xA8D000")]
		public void CalculateEndTime()
		{
		}

		[Token(Token = "0x6000578")]
		[Address(RVA = "0xA919B8", Offset = "0xA919B8", VA = "0xA919B8")]
		public void OnBeforeSerialize()
		{
		}

		[Token(Token = "0x6000579")]
		[Address(RVA = "0xA919BC", Offset = "0xA919BC", VA = "0xA919BC")]
		public List<SoftReference> GetAllSoftReferences()
		{
			return null;
		}
	}

	[Token(Token = "0x40004AB")]
	public const int kMinutesPerEventSection = 10080;

	[Token(Token = "0x40004AC")]
	[FieldOffset(Offset = "0x18")]
	[ReadOnly]
	[SerializeField]
	private SpecialEventDefinitionDictionaryValue.Dictionary _eventDefinitions;

	[Token(Token = "0x40004AD")]
	[FieldOffset(Offset = "0x20")]
	[ReadOnly]
	[SerializeField]
	private List<string> _potentialEvents;

	[Token(Token = "0x40004AE")]
	[FieldOffset(Offset = "0x28")]
	private List<string> _potentialTrackedEvents;

	[Token(Token = "0x1700008C")]
	public SpecialEventDefinitionDictionaryValue.Dictionary EventDefinitions
	{
		[Token(Token = "0x6000565")]
		[Address(RVA = "0xA87B14", Offset = "0xA87B14", VA = "0xA87B14")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000563")]
	[Address(RVA = "0xA9186C", Offset = "0xA9186C", VA = "0xA9186C")]
	public SpecialEventsData()
	{
	}

	[Token(Token = "0x6000564")]
	[Address(RVA = "0xA91968", Offset = "0xA91968", VA = "0xA91968")]
	public static DateTime MinutesToDateTime(int minutes, DateTimeKind kind = DateTimeKind.Unspecified)
	{
		return default;
	}

	[Token(Token = "0x6000566")]
	[Address(RVA = "0xA8BD6C", Offset = "0xA8BD6C", VA = "0xA8BD6C")]
	public List<string> GetPotentialEventIDs(int currentMinutes)
	{
		return null;
	}

	[Token(Token = "0x6000567")]
	[Address(RVA = "0xA8BCD0", Offset = "0xA8BCD0", VA = "0xA8BCD0")]
	public SpecialEventDefinition GetEventDefinition(string eventID)
	{
		return null;
	}
}
