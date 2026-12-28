using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20001F1")]
public class SerializedLocalData : SerializedParent<SerializedLocalData>
{
	[Token(Token = "0x20001F2")]
	public struct FriendDisplayInfo
	{
		[Token(Token = "0x4000A96")]
		[FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8234DC", Offset = "0x8234DC")]
		[SerializeField]
		private string _displayName;

		[Token(Token = "0x4000A97")]
		[FieldOffset(Offset = "0x8")]
		[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823528", Offset = "0x823528")]
		[SerializeField]
		private string _socialID;

		[Token(Token = "0x17000114")]
		public string DisplayName
		{
			[Token(Token = "0x6000B40")]
			[Address(RVA = "0x970694", Offset = "0x970694", VA = "0x970694")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000B41")]
			[Address(RVA = "0x970754", Offset = "0x970754", VA = "0x970754")]
			set
			{
			}
		}

		[Token(Token = "0x17000115")]
		public string SocialID
		{
			[Token(Token = "0x6000B42")]
			[Address(RVA = "0x97075C", Offset = "0x97075C", VA = "0x97075C")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000B43")]
			[Address(RVA = "0x97081C", Offset = "0x97081C", VA = "0x97081C")]
			set
			{
			}
		}
	}

	[Serializable]
	[Token(Token = "0x20001F3")]
	public class FeatureVisibility
	{
		[Token(Token = "0x4000A98")]
		[FieldOffset(Offset = "0x10")]
		[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823574", Offset = "0x823574")]
		[SerializeField]
		private string _featureId;

		[Token(Token = "0x4000A99")]
		[FieldOffset(Offset = "0x18")]
		[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8235C0", Offset = "0x8235C0")]
		[SerializeField]
		private bool _hasBeenSeen;

		[Token(Token = "0x17000116")]
		public string FeatureId
		{
			[Token(Token = "0x6000B45")]
			[Address(RVA = "0x970490", Offset = "0x970490", VA = "0x970490")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000B46")]
			[Address(RVA = "0x970498", Offset = "0x970498", VA = "0x970498")]
			set
			{
			}
		}

		[Token(Token = "0x17000117")]
		public bool HasBeenSeen
		{
			[Token(Token = "0x6000B47")]
			[Address(RVA = "0x970550", Offset = "0x970550", VA = "0x970550")]
			get
			{
				return default;
			}
			[Token(Token = "0x6000B48")]
			[Address(RVA = "0x970558", Offset = "0x970558", VA = "0x970558")]
			set
			{
			}
		}

		[Token(Token = "0x6000B44")]
		[Address(RVA = "0x970184", Offset = "0x970184", VA = "0x970184")]
		public FeatureVisibility(string id)
		{
		}
	}

	[Token(Token = "0x4000A80")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x822D90", Offset = "0x822D90")]
	[SerializeField]
	private string _playerName;

	[Token(Token = "0x4000A81")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x822DDC", Offset = "0x822DDC")]
	[SerializeField]
	private bool _musicStatus;

	[Token(Token = "0x4000A82")]
	[FieldOffset(Offset = "0x31")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x822E28", Offset = "0x822E28")]
	[SerializeField]
	private bool _sfxStatus;

	[Token(Token = "0x4000A83")]
	[FieldOffset(Offset = "0x34")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x822E74", Offset = "0x822E74")]
	[SerializeField]
	private int _qualityLevel;

	[Token(Token = "0x4000A84")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x822EC0", Offset = "0x822EC0")]
	[SerializeField]
	private bool _firstReturnBonusCollect;

	[Token(Token = "0x4000A85")]
	[FieldOffset(Offset = "0x39")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x822F0C", Offset = "0x822F0C")]
	[SerializeField]
	private bool _isFacebookConnected;

	[Token(Token = "0x4000A86")]
	[FieldOffset(Offset = "0x3A")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x822F58", Offset = "0x822F58")]
	[SerializeField]
	private bool _notificationsEnabled;

	[Token(Token = "0x4000A87")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x822FA4", Offset = "0x822FA4")]
	[SerializeField]
	private Dictionary<string, string> _slotSaveData;

	[Token(Token = "0x4000A88")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x822FF0", Offset = "0x822FF0")]
	[SerializeField]
	private Dictionary<int, List<string>> _friendsProgressionInformation;

	[Token(Token = "0x4000A89")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x82303C", Offset = "0x82303C")]
	[SerializeField]
	private Dictionary<string, FriendDisplayInfo> _friendsDisplayInformation;

	[Token(Token = "0x4000A8A")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823088", Offset = "0x823088")]
	[SerializeField]
	private Dictionary<string, int> _collectionMultipliersCount;

	[Token(Token = "0x4000A8B")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x8230D4", Offset = "0x8230D4")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8230D4", Offset = "0x8230D4")]
	[SerializeField]
	private Dictionary<string, int> _previousSlotCollectionLevel;

	[Token(Token = "0x4000A8C")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823130", Offset = "0x823130")]
	[SerializeField]
	private string _lastSeenMilestoneCycle;

	[Token(Token = "0x4000A8D")]
	[FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x82317C", Offset = "0x82317C")]
	[SerializeField]
	private string _lastSeenMilestoneGroup;

	[Token(Token = "0x4000A8E")]
	[FieldOffset(Offset = "0x78")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8231C8", Offset = "0x8231C8")]
	[SerializeField]
	private string _lastSlotPlayed;

	[Token(Token = "0x4000A8F")]
	[FieldOffset(Offset = "0x80")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823214", Offset = "0x823214")]
	[SerializeField]
	private bool _hasSeenAdPopup;

	[Token(Token = "0x4000A90")]
	[FieldOffset(Offset = "0x88")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823260", Offset = "0x823260")]
	[SerializeField]
	private Dictionary<NewFeaturesConfiguration.Category, List<FeatureVisibility>> _newFeatures;

	[Token(Token = "0x4000A91")]
	[FieldOffset(Offset = "0x90")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8232AC", Offset = "0x8232AC")]
	[SerializeField]
	private string _lastPlayedVersion;

	[Token(Token = "0x4000A92")]
	[FieldOffset(Offset = "0x98")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x8232F8", Offset = "0x8232F8")]
	[SerializeField]
	private List<RewardsData.RewardDefinition> _unappliedGrantedRewards;

	[Token(Token = "0x4000A93")]
	[FieldOffset(Offset = "0xA0")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823344", Offset = "0x823344")]
	[SerializeField]
	private bool _transferToVolatile;

	[Token(Token = "0x4000A94")]
	[FieldOffset(Offset = "0xA1")]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x823390", Offset = "0x823390")]
	[SerializeField]
	private bool _transferToSettings;

	[Token(Token = "0x4000A95")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8233DC", Offset = "0x8233DC")]
	private static Predicate<NewFeaturesConfiguration.VersionNewFeatures> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x17000104")]
	public string PlayerName
	{
		[Token(Token = "0x6000B02")]
		[Address(RVA = "0x96DC18", Offset = "0x96DC18", VA = "0x96DC18")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000B03")]
		[Address(RVA = "0x96DC20", Offset = "0x96DC20", VA = "0x96DC20")]
		set
		{
		}
	}

	[Token(Token = "0x17000105")]
	public bool MusicStatus
	{
		[Token(Token = "0x6000B04")]
		[Address(RVA = "0x96DCB8", Offset = "0x96DCB8", VA = "0x96DCB8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B05")]
		[Address(RVA = "0x96DCC0", Offset = "0x96DCC0", VA = "0x96DCC0")]
		set
		{
		}
	}

	[Token(Token = "0x17000106")]
	public bool SfxStatus
	{
		[Token(Token = "0x6000B06")]
		[Address(RVA = "0x96DCE8", Offset = "0x96DCE8", VA = "0x96DCE8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B07")]
		[Address(RVA = "0x96DCF0", Offset = "0x96DCF0", VA = "0x96DCF0")]
		set
		{
		}
	}

	[Token(Token = "0x17000107")]
	public int QualityLevel
	{
		[Token(Token = "0x6000B08")]
		[Address(RVA = "0x96DD18", Offset = "0x96DD18", VA = "0x96DD18")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B09")]
		[Address(RVA = "0x96DD20", Offset = "0x96DD20", VA = "0x96DD20")]
		set
		{
		}
	}

	[Token(Token = "0x17000108")]
	public bool FirstReturnBonusCollect
	{
		[Token(Token = "0x6000B0A")]
		[Address(RVA = "0x96DD3C", Offset = "0x96DD3C", VA = "0x96DD3C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B0B")]
		[Address(RVA = "0x96DD44", Offset = "0x96DD44", VA = "0x96DD44")]
		set
		{
		}
	}

	[Token(Token = "0x17000109")]
	public bool IsFacebookConnected
	{
		[Token(Token = "0x6000B0C")]
		[Address(RVA = "0x96DD6C", Offset = "0x96DD6C", VA = "0x96DD6C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B0D")]
		[Address(RVA = "0x96DD74", Offset = "0x96DD74", VA = "0x96DD74")]
		set
		{
		}
	}

	[Token(Token = "0x1700010A")]
	public bool NotificationsEnabled
	{
		[Token(Token = "0x6000B0E")]
		[Address(RVA = "0x96DD9C", Offset = "0x96DD9C", VA = "0x96DD9C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B0F")]
		[Address(RVA = "0x96DDA4", Offset = "0x96DDA4", VA = "0x96DDA4")]
		set
		{
		}
	}

	[Token(Token = "0x1700010B")]
	public IEnumerable<KeyValuePair<string, FriendDisplayInfo>> FriendsDisplayInformations
	{
		[Token(Token = "0x6000B1E")]
		[Address(RVA = "0x96E804", Offset = "0x96E804", VA = "0x96E804")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700010C")]
	public string LastSeenMilestoneCycle
	{
		[Token(Token = "0x6000B21")]
		[Address(RVA = "0x96E9B4", Offset = "0x96E9B4", VA = "0x96E9B4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000B22")]
		[Address(RVA = "0x96E9BC", Offset = "0x96E9BC", VA = "0x96E9BC")]
		set
		{
		}
	}

	[Token(Token = "0x1700010D")]
	public string LastSeenMilestoneGroup
	{
		[Token(Token = "0x6000B23")]
		[Address(RVA = "0x96EA54", Offset = "0x96EA54", VA = "0x96EA54")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000B24")]
		[Address(RVA = "0x96EA5C", Offset = "0x96EA5C", VA = "0x96EA5C")]
		set
		{
		}
	}

	[Token(Token = "0x1700010E")]
	public string LastSlotPlayed
	{
		[Token(Token = "0x6000B25")]
		[Address(RVA = "0x96EAF4", Offset = "0x96EAF4", VA = "0x96EAF4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000B26")]
		[Address(RVA = "0x96EAFC", Offset = "0x96EAFC", VA = "0x96EAFC")]
		set
		{
		}
	}

	[Token(Token = "0x1700010F")]
	public bool HasSeenAdPopup
	{
		[Token(Token = "0x6000B27")]
		[Address(RVA = "0x96EB94", Offset = "0x96EB94", VA = "0x96EB94")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B28")]
		[Address(RVA = "0x96EB9C", Offset = "0x96EB9C", VA = "0x96EB9C")]
		set
		{
		}
	}

	[Token(Token = "0x17000110")]
	public string LastPlayedVersion
	{
		[Token(Token = "0x6000B2C")]
		[Address(RVA = "0x96ED5C", Offset = "0x96ED5C", VA = "0x96ED5C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000B2D")]
		[Address(RVA = "0x96ED64", Offset = "0x96ED64", VA = "0x96ED64")]
		set
		{
		}
	}

	[Token(Token = "0x17000111")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x8234A4", Offset = "0x8234A4")]
	public IEnumerable<RewardsData.RewardDefinition> UnappliedGrantedRewards
	{
		[Token(Token = "0x6000B2E")]
		[Address(RVA = "0x96EDFC", Offset = "0x96EDFC", VA = "0x96EDFC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000112")]
	public bool TransferToVolatile
	{
		[Token(Token = "0x6000B32")]
		[Address(RVA = "0x96EF58", Offset = "0x96EF58", VA = "0x96EF58")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B33")]
		[Address(RVA = "0x96EF60", Offset = "0x96EF60", VA = "0x96EF60")]
		set
		{
		}
	}

	[Token(Token = "0x17000113")]
	public bool TransferToSettings
	{
		[Token(Token = "0x6000B34")]
		[Address(RVA = "0x96EF88", Offset = "0x96EF88", VA = "0x96EF88")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B35")]
		[Address(RVA = "0x96EF90", Offset = "0x96EF90", VA = "0x96EF90")]
		set
		{
		}
	}

	[Token(Token = "0x6000B01")]
	[Address(RVA = "0x96D9AC", Offset = "0x96D9AC", VA = "0x96D9AC")]
	public SerializedLocalData()
	{
	}

	[Token(Token = "0x6000B10")]
	[Address(RVA = "0x96DDCC", Offset = "0x96DDCC", VA = "0x96DDCC")]
	public bool TryGetSlotSaveData(string objectId, out string jsonData)
	{
		return default;
	}

	[Token(Token = "0x6000B11")]
	[Address(RVA = "0x96DE40", Offset = "0x96DE40", VA = "0x96DE40")]
	public void SetSlotSaveData(string objectId, string jsonData)
	{
	}

	[Token(Token = "0x6000B12")]
	[Address(RVA = "0x96DEC0", Offset = "0x96DEC0", VA = "0x96DEC0")]
	public bool HasFriendProgression(int level)
	{
		return default;
	}

	[Token(Token = "0x6000B13")]
	[Address(RVA = "0x96DF68", Offset = "0x96DF68", VA = "0x96DF68")]
	public List<string> GetFriendProgressionsCopy(int level)
	{
		return null;
	}

	[Token(Token = "0x6000B14")]
	[Address(RVA = "0x96E00C", Offset = "0x96E00C", VA = "0x96E00C")]
	public int GetFriendProgressionCount(int level)
	{
		return default;
	}

	[Token(Token = "0x6000B15")]
	[Address(RVA = "0x96E098", Offset = "0x96E098", VA = "0x96E098")]
	public void AddFriendProgressions(int level, List<string> progressions)
	{
	}

	[Token(Token = "0x6000B16")]
	[Address(RVA = "0x96E1DC", Offset = "0x96E1DC", VA = "0x96E1DC")]
	public void RemoveFriendProgressions(int level, int index, int count)
	{
	}

	[Token(Token = "0x6000B17")]
	[Address(RVA = "0x96E320", Offset = "0x96E320", VA = "0x96E320")]
	public void ClearFriendsProgression()
	{
	}

	[Token(Token = "0x6000B18")]
	[Address(RVA = "0x96E388", Offset = "0x96E388", VA = "0x96E388")]
	public void AddFriendProgression(string friendId, int level)
	{
	}

	[Token(Token = "0x6000B19")]
	[Address(RVA = "0x96E4C4", Offset = "0x96E4C4", VA = "0x96E4C4")]
	public int GetFriendLevel(string playerId)
	{
		return default;
	}

	[Token(Token = "0x6000B1A")]
	[Address(RVA = "0x96E5C0", Offset = "0x96E5C0", VA = "0x96E5C0")]
	public FriendDisplayInfo GetFriendDisplayInformation(string id)
	{
		return default;
	}

	[Token(Token = "0x6000B1B")]
	[Address(RVA = "0x96E664", Offset = "0x96E664", VA = "0x96E664")]
	public void SetFriendDisplayInformation(string id, FriendDisplayInfo displayInfo)
	{
	}

	[Token(Token = "0x6000B1C")]
	[Address(RVA = "0x96E744", Offset = "0x96E744", VA = "0x96E744")]
	public bool HasFriendDisplayInformation(string id)
	{
		return default;
	}

	[Token(Token = "0x6000B1D")]
	[Address(RVA = "0x96E7B0", Offset = "0x96E7B0", VA = "0x96E7B0")]
	public int FriendsDisplayInformationCount()
	{
		return default;
	}

	[Token(Token = "0x6000B1F")]
	[Address(RVA = "0x96E80C", Offset = "0x96E80C", VA = "0x96E80C")]
	public int GetCollectionMultipliersCount(string slotId)
	{
		return default;
	}

	[Token(Token = "0x6000B20")]
	[Address(RVA = "0x96E8B4", Offset = "0x96E8B4", VA = "0x96E8B4")]
	public void SetCollectionMultipliersCount(string slotId, int count)
	{
	}

	[Token(Token = "0x6000B29")]
	[Address(RVA = "0x96EBC4", Offset = "0x96EBC4", VA = "0x96EBC4")]
	public bool HasNewFeatureCategory(NewFeaturesConfiguration.Category category)
	{
		return default;
	}

	[Token(Token = "0x6000B2A")]
	[Address(RVA = "0x96EC30", Offset = "0x96EC30", VA = "0x96EC30")]
	public List<FeatureVisibility> GetNewFeatureList(NewFeaturesConfiguration.Category category)
	{
		return null;
	}

	[Token(Token = "0x6000B2B")]
	[Address(RVA = "0x96EC9C", Offset = "0x96EC9C", VA = "0x96EC9C")]
	public void ClearNewFeatureIfEmpty(NewFeaturesConfiguration.Category category)
	{
	}

	[Token(Token = "0x6000B2F")]
	[Address(RVA = "0x96EE04", Offset = "0x96EE04", VA = "0x96EE04")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x8233EC", Offset = "0x8233EC")]
	public void AddUnappliedGrantedReward(RewardsData.RewardDefinition reward)
	{
	}

	[Token(Token = "0x6000B30")]
	[Address(RVA = "0x96EE7C", Offset = "0x96EE7C", VA = "0x96EE7C")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x823424", Offset = "0x823424")]
	public bool RemoveUnappliedGrantedReward(RewardsData.RewardDefinition reward)
	{
		return default;
	}

	[Token(Token = "0x6000B31")]
	[Address(RVA = "0x96EEF0", Offset = "0x96EEF0", VA = "0x96EEF0")]
	[AttributeAttribute(Name = "ObsoleteAttribute", RVA = "0x82345C", Offset = "0x82345C")]
	public void ClearUnappliedGrantedRewards()
	{
	}

	[Token(Token = "0x6000B36")]
	[Address(RVA = "0x96EFB8", Offset = "0x96EFB8", VA = "0x96EFB8", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x6000B37")]
	[Address(RVA = "0x96F154", Offset = "0x96F154", VA = "0x96F154", Slot = "8")]
	protected override void PostLoad()
	{
	}

	[Token(Token = "0x6000B38")]
	[Address(RVA = "0x96FAFC", Offset = "0x96FAFC", VA = "0x96FAFC", Slot = "4")]
	public override int GetCurrentSchemaVersion()
	{
		return default;
	}

	[Token(Token = "0x6000B39")]
	[Address(RVA = "0x96FB04", Offset = "0x96FB04", VA = "0x96FB04", Slot = "10")]
	protected override void OnDeprecatedSchemaLoaded()
	{
	}

	[Token(Token = "0x6000B3A")]
	[Address(RVA = "0x96FBB8", Offset = "0x96FBB8", VA = "0x96FBB8", Slot = "5")]
	protected override bool PreSave()
	{
		return default;
	}

	[Token(Token = "0x6000B3B")]
	[Address(RVA = "0x96FBFC", Offset = "0x96FBFC", VA = "0x96FBFC")]
	public string FetchPlayerFirstName()
	{
		return null;
	}

	[Token(Token = "0x6000B3C")]
	[Address(RVA = "0x96FD08", Offset = "0x96FD08", VA = "0x96FD08")]
	public string GetLastPlayedWorld()
	{
		return null;
	}

	[Token(Token = "0x6000B3D")]
	[Address(RVA = "0x96F864", Offset = "0x96F864", VA = "0x96F864")]
	private void CheckForNewFeatures()
	{
	}

	[Token(Token = "0x6000B3E")]
	[Address(RVA = "0x96FE2C", Offset = "0x96FE2C", VA = "0x96FE2C")]
	private void CheckNewFeaturesForVersion(NewFeaturesConfiguration.VersionNewFeatures versionConfig)
	{
	}

	[Token(Token = "0x6000B3F")]
	[Address(RVA = "0x970214", Offset = "0x970214", VA = "0x970214")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x823494", Offset = "0x823494")]
	private static bool _003CCheckForNewFeatures_003Em__0(NewFeaturesConfiguration.VersionNewFeatures n)
	{
		return default;
	}
}
