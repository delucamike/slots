using System;
using System.Collections.Generic;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000084")]
public class SlotDatabase : BaseDatabase, ISerializationCallbackReceiver
{
	[Token(Token = "0x2000085")]
	public enum UnlockType
	{
		[Token(Token = "0x4000339")]
		Invalid,
		[Token(Token = "0x400033A")]
		LevelReq,
		[Token(Token = "0x400033B")]
		LoyaltyLevel,
		[Token(Token = "0x400033C")]
		HighRoller,
		[Token(Token = "0x400033D")]
		LoyaltyPoints,
		[Token(Token = "0x400033E")]
		EllenPoints
	}

	[Serializable]
	[Token(Token = "0x2000086")]
	public struct UnlockCondition
	{
		[Token(Token = "0x400033F")]
		[FieldOffset(Offset = "0x0")]
		public UnlockType Key;

		[Token(Token = "0x4000340")]
		[FieldOffset(Offset = "0x4")]
		public int Value;

		[Token(Token = "0x600047D")]
		[Address(RVA = "0x188E58C", Offset = "0x188E58C", VA = "0x188E58C")]
		public UnlockCondition(UnlockType key, int value)
		{
		}
	}

	[Token(Token = "0x2000087")]
	public enum UnlockSlotButtonPlatform
	{
		[Token(Token = "0x4000342")]
		All,
		[Token(Token = "0x4000343")]
		iOS,
		[Token(Token = "0x4000344")]
		Android,
		[Token(Token = "0x4000345")]
		Amazon,
		[Token(Token = "0x4000346")]
		Facebook
	}

	[Serializable]
	[Token(Token = "0x2000088")]
	public class ShowUnlockButtonCondition
	{
		[Token(Token = "0x4000347")]
		[FieldOffset(Offset = "0x10")]
		public int LoyaltyLevel;

		[Token(Token = "0x4000348")]
		[FieldOffset(Offset = "0x14")]
		public UnlockSlotButtonPlatform Platform;

		[Token(Token = "0x600047E")]
		[Address(RVA = "0x188E4EC", Offset = "0x188E4EC", VA = "0x188E4EC")]
		public ShowUnlockButtonCondition()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000089")]
	public class SlotData
	{
		[Token(Token = "0x4000349")]
		[FieldOffset(Offset = "0x10")]
		public string SlotId;

		[Token(Token = "0x400034A")]
		[FieldOffset(Offset = "0x18")]
		public string SlotLocId;

		[Token(Token = "0x400034B")]
		[FieldOffset(Offset = "0x20")]
		public string WorldId;

		[Token(Token = "0x400034C")]
		[FieldOffset(Offset = "0x28")]
		[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x81CE1C", Offset = "0x81CE1C")]
		public SoftReference Icon;

		[Token(Token = "0x400034D")]
		[FieldOffset(Offset = "0x30")]
		[SerializeField]
		public List<UnlockCondition> UnlockConditions;

		[Token(Token = "0x400034E")]
		[FieldOffset(Offset = "0x38")]
		[SerializeField]
		public List<ShowUnlockButtonCondition> ShowUnlockButtonConditions;

		[Token(Token = "0x400034F")]
		[FieldOffset(Offset = "0x40")]
		public int WorldNumber;

		[Token(Token = "0x4000350")]
		[FieldOffset(Offset = "0x44")]
		public int SlotNumber;

		[Token(Token = "0x4000351")]
		[FieldOffset(Offset = "0x48")]
		[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x81CEA0", Offset = "0x81CEA0")]
		public SoftReference SlotScene;

		[Token(Token = "0x4000352")]
		[FieldOffset(Offset = "0x50")]
		public DynamicRTPInfos DynamicRTPInfos;

		[Token(Token = "0x4000353")]
		[FieldOffset(Offset = "0x58")]
		[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x81CF04", Offset = "0x81CF04")]
		public SoftReference Paytables;

		[Token(Token = "0x4000354")]
		[FieldOffset(Offset = "0x60")]
		public CollectionsDatabase Collections;

		[Token(Token = "0x4000355")]
		[FieldOffset(Offset = "0x68")]
		public SoundBank Audio;

		[Token(Token = "0x4000356")]
		[FieldOffset(Offset = "0x70")]
		public int QualifyingBetThresholdIndex;

		[Token(Token = "0x4000357")]
		[FieldOffset(Offset = "0x74")]
		public bool HasFreeSpin;

		[Token(Token = "0x4000358")]
		[FieldOffset(Offset = "0x75")]
		public bool HasBonus;

		[Token(Token = "0x4000359")]
		[FieldOffset(Offset = "0x76")]
		public bool HasUnlockButton;

		[Token(Token = "0x400035A")]
		[FieldOffset(Offset = "0x78")]
		public SymbolsTrackerData TrackerData;

		[Token(Token = "0x400035B")]
		[FieldOffset(Offset = "0x80")]
		public SoftPanelInfos MandatoryAssets;

		[Token(Token = "0x400035C")]
		[FieldOffset(Offset = "0x88")]
		public SoftPanelInfos OptionalAssets;

		[Token(Token = "0x600047F")]
		[Address(RVA = "0x188E4F4", Offset = "0x188E4F4", VA = "0x188E4F4")]
		public SlotData()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200008A")]
	public class WorldData
	{
		[Token(Token = "0x400035D")]
		[FieldOffset(Offset = "0x10")]
		public string WorldId;

		[Token(Token = "0x400035E")]
		[FieldOffset(Offset = "0x18")]
		public string WorldLocId;

		[Token(Token = "0x400035F")]
		[FieldOffset(Offset = "0x20")]
		public int WorldNumber;

		[Token(Token = "0x4000360")]
		[FieldOffset(Offset = "0x28")]
		public List<string> SlotIds;

		[Token(Token = "0x4000361")]
		[FieldOffset(Offset = "0x30")]
		public string NextWorldId;

		[Token(Token = "0x4000362")]
		[FieldOffset(Offset = "0x38")]
		[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x81CF68", Offset = "0x81CF68")]
		public SoftReference WorldScene;

		[Token(Token = "0x4000363")]
		[FieldOffset(Offset = "0x40")]
		public SoundBank Audio;

		[Token(Token = "0x4000364")]
		[FieldOffset(Offset = "0x48")]
		public SoftPanelInfos MandatoryAssets;

		[Token(Token = "0x4000365")]
		[FieldOffset(Offset = "0x50")]
		public SoftPanelInfos OptionalAssets;

		[Token(Token = "0x6000480")]
		[Address(RVA = "0x188E594", Offset = "0x188E594", VA = "0x188E594")]
		public WorldData()
		{
		}
	}

	[Token(Token = "0x4000332")]
	[FieldOffset(Offset = "0x18")]
	public Dictionary<string, WorldData> WorldDatas;

	[Token(Token = "0x4000333")]
	[FieldOffset(Offset = "0x20")]
	public Dictionary<string, SlotData> SlotDatas;

	[Token(Token = "0x4000334")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private List<WorldData> _serializedWorldDatas;

	[Token(Token = "0x4000335")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private List<SlotData> _serializedSlotDatas;

	[Token(Token = "0x4000336")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81CDDC", Offset = "0x81CDDC")]
	private static Predicate<UnlockCondition> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4000337")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81CDEC", Offset = "0x81CDEC")]
	private static Predicate<ShowUnlockButtonCondition> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x6000465")]
	[Address(RVA = "0x188C8DC", Offset = "0x188C8DC", VA = "0x188C8DC")]
	public SlotDatabase()
	{
	}

	[Token(Token = "0x6000466")]
	[Address(RVA = "0x188C8E4", Offset = "0x188C8E4", VA = "0x188C8E4")]
	public bool IsSceneWorld(string sceneID)
	{
		return default;
	}

	[Token(Token = "0x6000467")]
	[Address(RVA = "0x188C968", Offset = "0x188C968", VA = "0x188C968")]
	public bool IsSceneSlot(string sceneID)
	{
		return default;
	}

	[Token(Token = "0x6000468")]
	[Address(RVA = "0x188C9EC", Offset = "0x188C9EC", VA = "0x188C9EC")]
	public bool HasCollectionsForScene(string sceneID)
	{
		return default;
	}

	[Token(Token = "0x6000469")]
	[Address(RVA = "0x188CB68", Offset = "0x188CB68", VA = "0x188CB68")]
	public bool IsSlotInWorld(string slotID, string worldID)
	{
		return default;
	}

	[Token(Token = "0x600046A")]
	[Address(RVA = "0x188CD18", Offset = "0x188CD18", VA = "0x188CD18")]
	public bool IsSlotUnlocked(string slotId)
	{
		return default;
	}

	[Token(Token = "0x600046B")]
	[Address(RVA = "0x188D04C", Offset = "0x188D04C", VA = "0x188D04C")]
	public List<SoftReference> GetAllOptionalAssetsReferences()
	{
		return null;
	}

	[Token(Token = "0x600046C")]
	[Address(RVA = "0x188D338", Offset = "0x188D338", VA = "0x188D338", Slot = "5")]
	public void OnAfterDeserialize()
	{
	}

	[Token(Token = "0x600046D")]
	[Address(RVA = "0x188D6F8", Offset = "0x188D6F8", VA = "0x188D6F8")]
	public WorldData GetNextWorld(WorldData currentWorld)
	{
		return null;
	}

	[Token(Token = "0x600046E")]
	[Address(RVA = "0x188977C", Offset = "0x188977C", VA = "0x188977C")]
	public bool IsSlotInvalid(string slotId)
	{
		return default;
	}

	[Token(Token = "0x600046F")]
	[Address(RVA = "0x188D8D4", Offset = "0x188D8D4", VA = "0x188D8D4")]
	public bool IsEllenTubeWorldUnlocked()
	{
		return default;
	}

	[Token(Token = "0x6000470")]
	[Address(RVA = "0x188D948", Offset = "0x188D948", VA = "0x188D948")]
	public bool DoesPlayerHaveEnoughEllenPointsToUnlockSlot(string slotId)
	{
		return default;
	}

	[Token(Token = "0x6000471")]
	[Address(RVA = "0x188DB14", Offset = "0x188DB14", VA = "0x188DB14")]
	public bool IsLoyaltyUnlockedSlot(string slotId)
	{
		return default;
	}

	[Token(Token = "0x6000472")]
	[Address(RVA = "0x188DBC4", Offset = "0x188DBC4", VA = "0x188DBC4")]
	public bool IsLoyaltyUnlockedSlot(SlotData slotData)
	{
		return default;
	}

	[Token(Token = "0x6000473")]
	[Address(RVA = "0x188CFA8", Offset = "0x188CFA8", VA = "0x188CFA8")]
	public List<UnlockCondition> GetSlotUnlockConditions(string slotId)
	{
		return null;
	}

	[Token(Token = "0x6000474")]
	[Address(RVA = "0x188DCF0", Offset = "0x188DCF0", VA = "0x188DCF0")]
	public bool ShouldShowUnlockButton(string slotId)
	{
		return default;
	}

	[Token(Token = "0x6000475")]
	[Address(RVA = "0x188DF14", Offset = "0x188DF14", VA = "0x188DF14")]
	public SoftReference GetSlotIconReference(string slotId)
	{
		return null;
	}

	[Token(Token = "0x6000476")]
	[Address(RVA = "0x18873CC", Offset = "0x18873CC", VA = "0x18873CC")]
	public int GetSlotUnlockValue(string slotId, UnlockType unlockType)
	{
		return default;
	}

	[Token(Token = "0x6000477")]
	[Address(RVA = "0x188DFCC", Offset = "0x188DFCC", VA = "0x188DFCC")]
	public bool ContainsUnlockCondition(string slotId, UnlockType unlockType)
	{
		return default;
	}

	[Token(Token = "0x6000478")]
	[Address(RVA = "0x188E100", Offset = "0x188E100", VA = "0x188E100")]
	public string GetWorldIdFromSlot(string slotId)
	{
		return null;
	}

	[Token(Token = "0x6000479")]
	[Address(RVA = "0x188E1E0", Offset = "0x188E1E0", VA = "0x188E1E0")]
	public string GetLastUnlockedSlotInWorld(string worldId)
	{
		return null;
	}

	[Token(Token = "0x600047A")]
	[Address(RVA = "0x188E498", Offset = "0x188E498", VA = "0x188E498", Slot = "4")]
	public void OnBeforeSerialize()
	{
	}

	[Token(Token = "0x600047B")]
	[Address(RVA = "0x188E49C", Offset = "0x188E49C", VA = "0x188E49C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81CDFC", Offset = "0x81CDFC")]
	private static bool _003CShouldShowUnlockButton_003Em__0(UnlockCondition c)
	{
		return default;
	}

	[Token(Token = "0x600047C")]
	[Address(RVA = "0x188E4A8", Offset = "0x188E4A8", VA = "0x188E4A8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81CE0C", Offset = "0x81CE0C")]
	private static bool _003CShouldShowUnlockButton_003Em__1(ShowUnlockButtonCondition c)
	{
		return default;
	}
}
