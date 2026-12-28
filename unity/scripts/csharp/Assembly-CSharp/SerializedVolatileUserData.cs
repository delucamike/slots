using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000201")]
public class SerializedVolatileUserData : SerializedParent<SerializedVolatileUserData>
{
	[Token(Token = "0x4000AF1")]
	private const long _kCreditsRoundingThreshold = 1000L;

	[Token(Token = "0x4000AF2")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x825140", Offset = "0x825140")]
	private float _levelProgress;

	[Token(Token = "0x4000AF3")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x82518C", Offset = "0x82518C")]
	private bool _levelRebalanceNeeded;

	[Token(Token = "0x4000AF4")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x8251D8", Offset = "0x8251D8")]
	private Dictionary<string, float> _collectionsProgress;

	[Token(Token = "0x4000AF5")]
	[FieldOffset(Offset = "0x38")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x825224", Offset = "0x825224")]
	[SerializeField]
	private long _normalCredits;

	[Token(Token = "0x4000AF6")]
	[FieldOffset(Offset = "0x40")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x825270", Offset = "0x825270")]
	[SerializeField]
	private long _premiumCredits;

	[Token(Token = "0x4000AF7")]
	[FieldOffset(Offset = "0x48")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x8252BC", Offset = "0x8252BC")]
	[SerializeField]
	private long _experience;

	[Token(Token = "0x4000AF8")]
	[FieldOffset(Offset = "0x50")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x825308", Offset = "0x825308")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x825308", Offset = "0x825308")]
	[SerializeField]
	private Dictionary<string, long> _slotCollections;

	[Token(Token = "0x4000AF9")]
	[FieldOffset(Offset = "0x58")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x825364", Offset = "0x825364")]
	[SerializeField]
	private long _lastActivityTimestamp;

	[Token(Token = "0x4000AFA")]
	[FieldOffset(Offset = "0x60")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x8253B0", Offset = "0x8253B0")]
	[SerializeField]
	private long _piggyBankSavings;

	[Token(Token = "0x4000AFB")]
	[FieldOffset(Offset = "0x68")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x8253FC", Offset = "0x8253FC")]
	[SerializeField]
	private List<RewardsData.RewardDefinition> _unappliedGrantedRewards;

	[Token(Token = "0x17000168")]
	public long CreditsBalance
	{
		[Token(Token = "0x6000C3D")]
		[Address(RVA = "0x9786D8", Offset = "0x9786D8", VA = "0x9786D8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C3E")]
		[Address(RVA = "0x97884C", Offset = "0x97884C", VA = "0x97884C")]
		set
		{
		}
	}

	[Token(Token = "0x17000169")]
	public long NormalCredits
	{
		[Token(Token = "0x6000C3F")]
		[Address(RVA = "0x977D3C", Offset = "0x977D3C", VA = "0x977D3C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C40")]
		[Address(RVA = "0x977DBC", Offset = "0x977DBC", VA = "0x977DBC")]
		set
		{
		}
	}

	[Token(Token = "0x1700016A")]
	public long PremiumCredits
	{
		[Token(Token = "0x6000C41")]
		[Address(RVA = "0x977E50", Offset = "0x977E50", VA = "0x977E50")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C42")]
		[Address(RVA = "0x977ED0", Offset = "0x977ED0", VA = "0x977ED0")]
		set
		{
		}
	}

	[Token(Token = "0x1700016B")]
	public long Experience
	{
		[Token(Token = "0x6000C43")]
		[Address(RVA = "0x977F64", Offset = "0x977F64", VA = "0x977F64")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C44")]
		[Address(RVA = "0x977FE4", Offset = "0x977FE4", VA = "0x977FE4")]
		set
		{
		}
	}

	[Token(Token = "0x1700016C")]
	public IEnumerable<KeyValuePair<string, long>> SlotCollections
	{
		[Token(Token = "0x6000C45")]
		[Address(RVA = "0x97BD54", Offset = "0x97BD54", VA = "0x97BD54")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700016D")]
	public long LastActivityTimestamp
	{
		[Token(Token = "0x6000C46")]
		[Address(RVA = "0x978078", Offset = "0x978078", VA = "0x978078")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C47")]
		[Address(RVA = "0x9780F8", Offset = "0x9780F8", VA = "0x9780F8")]
		set
		{
		}
	}

	[Token(Token = "0x1700016E")]
	public long CurrentPiggyBankSavings
	{
		[Token(Token = "0x6000C48")]
		[Address(RVA = "0x97818C", Offset = "0x97818C", VA = "0x97818C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000C49")]
		[Address(RVA = "0x978200", Offset = "0x978200", VA = "0x978200")]
		set
		{
		}
	}

	[Token(Token = "0x1700016F")]
	public IEnumerable<RewardsData.RewardDefinition> UnappliedGrantedRewards
	{
		[Token(Token = "0x6000C4A")]
		[Address(RVA = "0x97BD5C", Offset = "0x97BD5C", VA = "0x97BD5C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000C3A")]
	[Address(RVA = "0x97BCB0", Offset = "0x97BCB0", VA = "0x97BCB0")]
	public SerializedVolatileUserData()
	{
	}

	[Token(Token = "0x6000C3B")]
	[Address(RVA = "0x978230", Offset = "0x978230", VA = "0x978230")]
	public float GetOrAddSlotCollectionProgression(string slotId)
	{
		return default;
	}

	[Token(Token = "0x6000C3C")]
	[Address(RVA = "0x97836C", Offset = "0x97836C", VA = "0x97836C")]
	public void SetSlotCollectionProgression(string slotId, float progression)
	{
	}

	[Token(Token = "0x6000C4B")]
	[Address(RVA = "0x97BD64", Offset = "0x97BD64", VA = "0x97BD64")]
	public void AddUnappliedGrantedReward(RewardsData.RewardDefinition reward)
	{
	}

	[Token(Token = "0x6000C4C")]
	[Address(RVA = "0x97BDDC", Offset = "0x97BDDC", VA = "0x97BDDC")]
	public bool RemoveUnappliedGrantedReward(RewardsData.RewardDefinition reward)
	{
		return default;
	}

	[Token(Token = "0x6000C4D")]
	[Address(RVA = "0x97BE50", Offset = "0x97BE50", VA = "0x97BE50")]
	public void ClearUnappliedGrantedRewards()
	{
	}

	[Token(Token = "0x6000C4E")]
	[Address(RVA = "0x97BEB8", Offset = "0x97BEB8", VA = "0x97BEB8", Slot = "10")]
	protected override void OnDeprecatedSchemaLoaded()
	{
	}

	[Token(Token = "0x6000C4F")]
	[Address(RVA = "0x97C074", Offset = "0x97C074", VA = "0x97C074", Slot = "4")]
	public override int GetCurrentSchemaVersion()
	{
		return default;
	}

	[Token(Token = "0x6000C50")]
	[Address(RVA = "0x97C07C", Offset = "0x97C07C", VA = "0x97C07C", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x6000C51")]
	[Address(RVA = "0x97C364", Offset = "0x97C364", VA = "0x97C364")]
	private void ImportDataFromUserData()
	{
	}

	[Token(Token = "0x6000C52")]
	[Address(RVA = "0x97C964", Offset = "0x97C964", VA = "0x97C964")]
	private void ImportDataFromLocalData()
	{
	}

	[Token(Token = "0x6000C53")]
	[Address(RVA = "0x97C6C0", Offset = "0x97C6C0", VA = "0x97C6C0")]
	private void UpdateLevelProgress(bool fromLegacy = false)
	{
	}

	[Token(Token = "0x6000C54")]
	[Address(RVA = "0x97C9E8", Offset = "0x97C9E8", VA = "0x97C9E8", Slot = "8")]
	protected override void PostLoad()
	{
	}

	[Token(Token = "0x6000C55")]
	[Address(RVA = "0x97C9FC", Offset = "0x97C9FC", VA = "0x97C9FC", Slot = "5")]
	protected override bool PreSave()
	{
		return default;
	}
}
